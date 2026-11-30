using System.Collections.ObjectModel;

namespace LightX2V.Windows;

public interface IEnvironmentCatalog
{
    Task<EnvironmentSearchResult> Search(AppSettings settings,IProgress<SetupProgress> progress,CancellationToken token);
    Task<EnvironmentCandidate> Probe(string path,string workspace,CancellationToken token,string backend="auto");
    Task<string> Install(string workspace,bool mirror,IProgress<SetupProgress> progress,CancellationToken token,string backend="amd_rocm");
    async Task<EnvironmentCandidate> Repair(EnvironmentCandidate target,string workspace,bool mirror,IProgress<SetupProgress> progress,CancellationToken token,string backend)
    {
        var current=await Probe(target.Path,workspace,token,backend);
        if(current.CanRepair&&current.Backend==backend)
        {
            await SetupInstaller.InstallMissing(current,workspace,mirror,progress,token);
            current=await ProbeInstalled(target.Path,workspace,token,backend);
        }
        return current;
    }
    Task<EnvironmentCandidate> ProbeInstalled(string python,string workspace,CancellationToken token,string backend="auto")=>Probe(python,workspace,token,backend);
}
public sealed class NativeEnvironmentCatalog : IEnvironmentCatalog
{
    public Task<EnvironmentSearchResult> Search(AppSettings settings,IProgress<SetupProgress> progress,CancellationToken token)=>SetupDiscovery.Search(settings,progress,token);
    public Task<EnvironmentCandidate> Probe(string path,string workspace,CancellationToken token,string backend="auto")=>SetupDiscovery.Probe(path,workspace,token,backend);
    public Task<EnvironmentCandidate> ProbeInstalled(string path,string workspace,CancellationToken token,string backend="auto")=>SetupDiscovery.Probe(path,workspace,token,backend,180);
    public Task<string> Install(string workspace,bool mirror,IProgress<SetupProgress> progress,CancellationToken token,string backend="amd_rocm")
    {
        return SetupInstaller.Install(workspace,mirror,[],progress,token,backend);
    }
}
public sealed class EnvironmentSelectionModel : Observable,IDisposable
{
    readonly IEnvironmentCatalog catalog;readonly AppSettings settings;CancellationTokenSource? cancel;Task? operation;
    bool busy,installing,mirror,disposed,searched;string stage="",detail="",error="";double percent;
    public L10n T {get;}
    readonly bool? supportOverride;
    public DriverSetupModel Driver {get;}
    HardwareInfo hardware=>Driver.Hardware;
    public bool ManagedSupported=>supportOverride??hardware.Supports(Backend);
    public string Backend=>Driver.Backend;
    public string BackendLabel=>hardware.Backend.Length==0&&!Driver.Pending?T["Graphics card not identified yet"]:Backends.Label(Backend);

    public ObservableCollection<EnvironmentCandidate> Candidates {get;}=[];
    public EnvironmentCandidate? Selected {get;private set;}
    public Action<EnvironmentCandidate>? Chosen;
    public bool Busy {get=>busy||Driver.Busy;private set{Set(ref busy,value);Changed(nameof(CanInstall));Changed(nameof(CanRepair));Changed(nameof(Summary));}}
    public bool Installing {get=>installing;private set=>Set(ref installing,value);}
    public bool CanRepair=>!Busy;
    public bool CanInstall=>ManagedSupported&&!Busy&&Driver.CanContinue;
    public bool Mirror {get=>mirror;set{if(Set(ref mirror,value)){Changed(nameof(OfficialSource));Changed(nameof(MirrorSource));}}}
    public bool OfficialSource {get=>!Mirror;set{if(value)Mirror=false;}}
    public bool MirrorSource {get=>Mirror;set{if(value)Mirror=true;}}
    public string Stage=>T[stage];
    public string Detail {get=>detail;private set=>Set(ref detail,value);}
    public string Error {get=>T[error];private set=>Set(ref error,value);}
    public double Percent {get=>percent;private set=>Set(ref percent,value);}
    bool searching;
    EnvironmentCandidate? earlyChoice;
    public bool CanSelect=>!disposed&&!Driver.Busy&&(!busy||searching&&cancel?.IsCancellationRequested==false);
    public bool Searched=>searched;
    public string Summary=>searching?string.Format(T["Checked {0} · {1} available"],Candidates.Count,Candidates.Count(c=>c.Ready&&c.Backend==Backend)):Busy?T[Installing?"Preparing your environment":"Searching local environments"]:!searched?T["Search your computer for a compatible environment"]:string.Format(T["Found {0} compatible environments"],Candidates.Count(c=>c.Ready&&c.Backend==Backend));
    public string Requirements=>"Python "+SetupManifest.Read(Backend).Python.Version+" · "+string.Join(" · ",new[]{"torch","transformers","diffusers","safetensors"}.Select(name=>SetupManifest.Read(Backend).Packages.Single(p=>p.Name==name)).Select(p=>p.Name+" "+p.Version));
    public string ManagedDescription=>"Python "+SetupManifest.Read(Backend).Python.Version+" · "+Backends.Label(Backend);
    public ParameterCommand RepairCommand {get;}
    public ParameterCommand SelectCommand {get;}
    public EnvironmentSelectionModel(AppSettings settings,L10n language,bool? managedSupported=null,IEnvironmentCatalog? catalog=null,DriverSetupModel? driver=null)
    {
        this.settings=settings.Clone();T=language;this.catalog=catalog??new NativeEnvironmentCatalog();supportOverride=managedSupported;Driver=driver??new DriverSetupModel(Backends.Resolve("auto",HardwareInfo.Refresh()),()=>this.settings.Workspace,language);Driver.PropertyChanged+=DriverChanged;Mirror=T.Language=="zh";
        this.settings.Backend=Driver.Backend;
        RepairCommand=new(async value=>
        {
            if(value is not EnvironmentCandidate candidate||!candidate.CanRepair||candidate.Backend!=Backend||!Candidates.Contains(candidate))return;
            await Start(true,async(token,progress)=>
            {
                var checkedEnvironment=await this.catalog.Repair(candidate,settings.Workspace,Mirror,progress,token,Backend);
                token.ThrowIfCancellationRequested();
                Upsert(checkedEnvironment);
                if(!checkedEnvironment.Ready)throw new InvalidOperationException(checkedEnvironment.Detail);
                stage="Environment ready";Changed(nameof(Stage));Percent=100;
            });
        });
        SelectCommand=new(value=>
        {
            if(!CanSelect||value is not EnvironmentCandidate candidate||!candidate.Ready||candidate.Backend!=Backend||!Candidates.Contains(candidate))return;
            if(searching)
            {
                earlyChoice=candidate;
                cancel!.Cancel();
                Changed(nameof(CanSelect));
                return;
            }
            Selected=candidate;
            Chosen?.Invoke(candidate);
        });
        T.PropertyChanged+=LanguageChanged;
    }
    void DriverChanged(object? sender,System.ComponentModel.PropertyChangedEventArgs e){Changed(nameof(Busy));Changed(nameof(CanInstall));Changed(nameof(CanRepair));Changed(nameof(ManagedSupported));Changed(nameof(Summary));}
    void LanguageChanged(object? sender,System.ComponentModel.PropertyChangedEventArgs e){Changed(nameof(Error));Changed(nameof(Summary));Changed(nameof(Stage));}
    void Upsert(EnvironmentCandidate value)
    {
        var old=Candidates.FirstOrDefault(x=>x.Path.Equals(value.Path,StringComparison.OrdinalIgnoreCase));if(old!=null)Candidates.Remove(old);
        Candidates.Add(value);if(value.Ready&&value.Backend==Backend)Driver.ConfirmComputeReady();searched=true;Changed(nameof(Searched));Changed(nameof(Summary));
    }
    Task Start(bool install,Func<CancellationToken,IProgress<SetupProgress>,Task> action)
    {
        if(Busy||disposed)return Task.CompletedTask;
        Installing=install;Busy=true;Error="";Detail="";Percent=0;stage=install?"Preparing your environment":"Searching local environments";Changed(nameof(Stage));
        var source=new CancellationTokenSource();cancel=source;
        var progress=new Progress<SetupProgress>(p=>{if(disposed||cancel!=source||source.IsCancellationRequested)return;if(searching&&p.Candidate is {} candidate)Upsert(candidate);stage=p.Stage;Changed(nameof(Stage));Detail=DownloadDisplay.Detail(T,p);Percent=p.Percent;});
        return operation=Run(action,source,progress);
    }
    async Task Run(Func<CancellationToken,IProgress<SetupProgress>,Task> action,CancellationTokenSource source,IProgress<SetupProgress> progress)
    {
        try{settings.ValidateWorkspace();await action(source.Token,progress);}
        catch(OperationCanceledException) when(source.IsCancellationRequested){if(earlyChoice==null)Error=T["Setup cancelled; progress is saved"];}
        catch(Exception e){Error=e.Message;}
        finally
        {
            var choice=earlyChoice;
            earlyChoice=null;searching=false;cancel=null;source.Dispose();Busy=false;Installing=false;Changed(nameof(Summary));
            if(choice!=null&&!disposed){Selected=choice;Chosen?.Invoke(choice);}
        }
    }
    public Task SearchAsync()=>Start(false,async(token,progress)=>
    {
        searching=true;Candidates.Clear();Changed(nameof(Summary));
        var found=await catalog.Search(settings,progress,token);token.ThrowIfCancellationRequested();Candidates.Clear();foreach(var item in found.Candidates.OrderByDescending(e=>e.Ready))Upsert(item);searched=true;Changed(nameof(Searched));Changed(nameof(Summary));
    });
    public Task CheckPythonAsync(string path)=>Start(false,async(token,_)=>{var candidate=await catalog.Probe(path,settings.Workspace,token,Backend);token.ThrowIfCancellationRequested();Upsert(candidate);});
    public Task InstallAsync()
    {
        if(!ManagedSupported){Error=T[Backends.Unsupported];return Task.CompletedTask;}
        return Start(true,async(token,progress)=>{if(!await Driver.EnsureReadyAsync(token))throw new InvalidOperationException(T["Complete the graphics software step first, then continue."]);var path=await catalog.Install(settings.Workspace,Mirror,progress,token,Backend);var candidate=await catalog.ProbeInstalled(path,settings.Workspace,token,Backend);token.ThrowIfCancellationRequested();Upsert(candidate);if(!candidate.Ready||candidate.Backend!=Backend)throw new InvalidOperationException(candidate.Detail);settings.Python=candidate.Path;Selected=candidate;Changed(nameof(Selected));stage="Environment ready";Changed(nameof(Stage));Percent=100;});
    }
    public async Task CancelAsync(){cancel?.Cancel();await Driver.CancelAsync();if(operation!=null)await operation;}
    public void Dispose(){Driver.PropertyChanged-=DriverChanged;Driver.Dispose();disposed=true;cancel?.Cancel();T.PropertyChanged-=LanguageChanged;}
}
