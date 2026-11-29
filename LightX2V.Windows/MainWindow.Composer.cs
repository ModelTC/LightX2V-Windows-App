using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace LightX2V.Windows;

public partial class MainWindow
{
    bool composing;
    ModelPicker? modelPicker;
    void InitializeComposer()
    {
        Composer.AllowDrop=true;
        Composer.PreviewDragOver+=(_,e)=>{e.Effects=ViewModel.CanAddImages&&e.Data.GetDataPresent(DataFormats.FileDrop)?DragDropEffects.Copy:DragDropEffects.None;e.Handled=true;};
        Composer.PreviewDrop+=async(_,e)=>{e.Handled=true;if(e.Data.GetData(DataFormats.FileDrop) is string[] paths)await ViewModel.AddImagePathsAsync(paths);};
        CommandManager.AddPreviewCanExecuteHandler(Composer,(_,e)=>
        {
            if(e.Command!=ApplicationCommands.Paste||!PromptEditor.IsKeyboardFocusWithin)return;
            try
            {
                if(!ContainsImage(Clipboard.GetDataObject()))return;
                e.CanExecute=ViewModel.CanAddImages;e.Handled=true;
            }
            catch(System.Runtime.InteropServices.ExternalException) { /* Clipboard temporarily unavailable. */ }
        });
        CommandManager.AddPreviewExecutedHandler(Composer,async(_,e)=>
        {
            if(e.Command!=ApplicationCommands.Paste||!PromptEditor.IsKeyboardFocusWithin)return;
            try
            {
                var data=Clipboard.GetDataObject();
                if(data==null||!ContainsImage(data))return;
                e.Handled=true;
                if(!ViewModel.CanAddImages)return;
                if(data.GetData(DataFormats.FileDrop) is string[] paths)await ViewModel.AddImagePathsAsync(paths);
                else if(data.GetData("PNG") is MemoryStream png)
                {
                    if(png.Length>InputImagePolicy.MaximumFileBytes)throw new InvalidDataException(ViewModel.T["image_too_large"]);
                    png.Position=0;
                    var decoder=new PngBitmapDecoder(png,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnDemand);
                    await PasteBitmapAsync(decoder.Frames[0]);
                }
                else if(data.GetData(DataFormats.Bitmap) is BitmapSource image)await PasteBitmapAsync(image);
            }
            catch(Exception error){ViewModel.ReportImportError(error.Message);}
        });
        TextCompositionManager.AddPreviewTextInputStartHandler(PromptEditor,(_,_)=>composing=true);
        TextCompositionManager.AddPreviewTextInputHandler(PromptEditor,(_,_)=>composing=false);
        PromptEditor.PreviewKeyUp+=(_,e)=>{if(e.Key==Key.Escape)composing=false;};
        PromptEditor.LostKeyboardFocus+=(_,_)=>composing=false;
        PromptEditor.PreviewKeyDown+=(_,e)=>
        {
            if(e.Key!=Key.Return||Keyboard.Modifiers.HasFlag(ModifierKeys.Shift))return;
            // IME composition uses ImeProcessed; its candidate-confirming Enter must not submit.
            if(composing||e.ImeProcessedKey==Key.Return)return;
            e.Handled=true;if(!e.IsRepeat&&ViewModel.SubmitCommand.CanExecute(null))ViewModel.SubmitCommand.Execute(null);
        };
    }
    static bool ContainsImage(IDataObject? data)=>data!=null&&(data.GetDataPresent(DataFormats.FileDrop)||data.GetDataPresent("PNG")||data.GetDataPresent(DataFormats.Bitmap));
    async Task PasteBitmapAsync(BitmapSource image)
    {
        if(!ViewModel.CanAddImages)return;
        string? path=null;
        try
        {
            if((long)image.PixelWidth*image.PixelHeight>InputImagePolicy.MaximumPixels)throw new InvalidDataException(ViewModel.T["image_too_large"]);
            var folder=Path.Combine(ViewModel.Settings.Workspace,"tmp");Directory.CreateDirectory(folder);path=Path.Combine(folder,"clipboard-"+Guid.NewGuid().ToString("N")+".png");
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));using(var stream=File.Create(path))encoder.Save(stream);
            await ViewModel.AddImagePathsAsync([path]);
        }
        catch(Exception error){ViewModel.ReportImportError(error.Message);}
        finally{if(path!=null)try{File.Delete(path);}catch(IOException error){System.Diagnostics.Trace.WriteLine(error);}}
    }
    Point? imageDragOrigin;
    Image? imageDragSource;
    void ImageDragStart(object sender,MouseButtonEventArgs e)
    {
        imageDragOrigin=e.GetPosition(this);imageDragSource=sender as Image;
    }
    void ImageDragMove(object sender,MouseEventArgs e)
    {
        if(e.LeftButton!=MouseButtonState.Pressed){imageDragOrigin=null;imageDragSource=null;return;}
        if(sender is not Image image||image!=imageDragSource||imageDragOrigin is not {} origin)return;
        var position=e.GetPosition(this);
        if(Math.Abs(position.X-origin.X)<SystemParameters.MinimumHorizontalDragDistance&&Math.Abs(position.Y-origin.Y)<SystemParameters.MinimumVerticalDragDistance)return;
        var path=image.DataContext switch{InputImage reference=>reference.Path,Generation generation when generation.Completed=>generation.Request.Output,_=>null};
        imageDragOrigin=null;imageDragSource=null;
        if(path!=null&&File.Exists(path))DragDrop.DoDragDrop(image,new DataObject(DataFormats.FileDrop,new[]{path}),DragDropEffects.Copy);
    }
    void ChooseModel(object sender,RoutedEventArgs e)
    {
        if (sender is not Button button || !ViewModel.CanSelectModel) return;
        (modelPicker ??= new ModelPicker(this, button, ViewModel)).Toggle();
    }
}
