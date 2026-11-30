using System.Globalization;
using System.Text.Json;

namespace LightX2V.Windows;

public sealed record InterfaceLanguage(string Code, string Name)
{
    public override string ToString() => Name;
}

public sealed class L10n : Observable
{
    public static readonly IReadOnlyList<InterfaceLanguage> Options =
    [
        new("zh", "简体中文"), new("en", "English"), new("fr", "Français"),
        new("ja", "日本語"), new("ko", "한국어"), new("de", "Deutsch"),
        new("ru", "Русский"), new("es", "Español"), new("pt", "Português")
    ];

    public static L10n Current { get; } = new();
    public string Language { get; private set; } = "zh";
    public CultureInfo Culture => CultureInfo.GetCultureInfo(Language == "zh" ? "zh-Hans" : Language);
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, IReadOnlyDictionary<string, string>> Catalogs = new();
    string previousLanguage = "zh";

    public static string Normalize(string? language)
    {
        var code = language?.Split('-')[0].ToLowerInvariant();
        return Options.FirstOrDefault(option => option.Code == code)?.Code ?? "zh";
    }

    public void Use(string language)
    {
        previousLanguage = Language;
        Language = Normalize(language);
        Changed("Item[]");
        Changed(nameof(Language));
        Changed(nameof(Culture));
    }

    static IReadOnlyDictionary<string, string> Catalog(string language)
    {
        if (language == "en") return English;
        return Catalogs.GetOrAdd(language, static language =>
        {
            if (language == "zh")
            {
                var combined = new Dictionary<string, string>(UpdateStrings.Chinese);
                foreach (var source in new IReadOnlyDictionary<string, string>[] { SetupStrings.Chinese, DriverStrings.Chinese, Chinese })
                    foreach (var entry in source) combined[entry.Key] = entry.Value;
                return combined;
            }
            using var stream = typeof(L10n).Assembly.GetManifestResourceStream($"LightX2V.Localization.{language}.json")
                    ?? throw new InvalidOperationException($"Missing interface language: {language}");
            return JsonSerializer.Deserialize<Dictionary<string, string>>(stream)!;
        });
    }

    public string Relocalize(string message)
    {
        var key = Catalog(previousLanguage).FirstOrDefault(pair => pair.Value == message).Key;
        return this[key ?? message];
    }

    public string this[string key] => Catalog(Language).GetValueOrDefault(key, English.GetValueOrDefault(key, key));
    static readonly Dictionary<string, string> Chinese = new()
    {
        ["LightX2V APP is already running."] = "LightX2V 已在运行。",
        ["Run {0}"] = "第 {0} 次", ["{0}m {1}s"] = "{0} 分 {1} 秒",
        ["Graphics software is installed"]="显卡软件已安装",
        ["Searching known model locations"]="正在查找常用模型位置",
        ["Searching local disks for models"]="正在搜索本地磁盘中的模型",
        ["Usable models found"]="找到可用模型",
        ["Incomplete model candidate"]="发现不完整的模型",
        ["Some locations could not be searched"]="部分位置无法访问",
        ["Search finished with inaccessible locations"]="搜索已结束，部分位置无法访问",
        ["Only incomplete models found"]="搜索完成，仅找到不完整的模型",
        ["Search complete; no usable models found"]="搜索完成，未找到可用模型",
        ["Model download command. Save anywhere; automatic downloads are saved in the workspace models folder."]="模型下载命令。可保存到任意位置，若点击自动下载，则会统一保存到工作目录下的 models 文件夹中。",
        ["Open Hugging Face"]="打开 Hugging Face",["Open ModelScope"]="打开 ModelScope",
        ["Run log"]="运行日志",
        ["Latest 90 KB · Full logs are saved in each task folder"]="最近 90 KB · 每轮完整日志保存在各自任务目录",
        ["Import existing settings"]="导入已有配置",["Imported paths are a preview. Save and continue to apply them."]="导入的路径仅供预览，保存并继续后生效。",["Save and continue"]="保存并继续",
        ["Uninstall could not finish. Your remaining files were preserved."]="卸载未能完成，尚未删除的文件已保留。",
        ["Uninstall could not start."]="无法开始卸载。",
        ["Removed {0} files and folders. {1} selected targets remain."]="已删除 {0} 个文件和文件夹，仍有 {1} 个所选目标待处理。",
        ["Uninstall report is at {0}"]="卸载记录保存在 {0}",
        ["Close any program using these files and resolve any access issues. Retry now?"]="请关闭正在使用这些文件的程序并处理访问权限问题。现在重试吗？",
        ["Show included application files"]="查看包含的应用文件",
        ["Only listed application files are removed. Other files in this folder are kept."]="只删除清单内的应用文件，此文件夹中的其他文件会保留。",
        ["The current image is unfinished. Quitting stops inference and releases model memory. Completed images are preserved."]="当前图片尚未生成完成。退出会停止推理并释放模型内存，已完成的图片会保留。",
        ["Stop generation and quit?"]="停止生成并退出？",
        ["View task files"]="查看任务文件",
        ["Retry with these settings"]="复用这些设置重试",
        ["Open full log"]="打开完整日志",
        ["The selected files will be permanently deleted after LightX2V closes."]="LightX2V 关闭后，将永久删除所选文件。",
        ["Choose what to remove first."]="请先选择要删除的内容。",
        ["Delete selected items…"]="删除所选项目…",
        ["Includes configured external folders."]="包含已配置的外部文件夹。",
        ["Remove app and settings"]="删除应用和设置",
        ["Remove workspace data"]="删除工作区数据",
        ["Remove model weights"]="删除模型权重",
        ["Select the files to delete. Unchecked items will be kept."]="请选择要删除的文件，未勾选的项目将保留。",
        ["Choose what to remove"]="选择要删除的内容",
        ["Uninstall"]="卸载",
        ["Uninstall model weights"]="卸载模型权重",
        ["Uninstall workspace records"]="卸载工作目录记录",
        ["Uninstall app and configuration"]="卸载 APP 本体及配置",
        ["Image generation and prompt enhancement model weights."]="生图模型与 Prompt 增强模型的权重。",
        ["Generated images, history, caches and logs."]="生成图片、历史记录、缓存与日志。",
        ["The app, preferences, workspace location records and its shortcuts."]="APP 本体、偏好设置、工作目录位置记录及应用快捷方式。",
        ["Also remove managed Python environments and inference source"]="同时卸载托管 Python 环境和推理源码",
        ["Review selected files"]="查看所选文件",
        ["Uninstall and quit"]="卸载并退出",
        ["Delete and restart"]="删除并重启",
        ["You can add up to {0} images."]="最多可添加 {0} 张图片。",
        ["Automatic"]="自动",
        ["Standard"]="标准",
        ["Welcome to LightX2V"]="欢迎使用 LightX2V",
        ["Settings, history, images, logs and caches are stored here."]="设置、历史、图片、日志和缓存保存在这里。",
        ["3 settings · Change the language anytime"]="3 项设置 · 可随时切换语言",
        ["Saved settings could not be read. Your original file was preserved."]="暂时无法读取已保存的设置，原文件已保留。",
        ["Settings were restored from the last valid backup."]="已从最近一次有效备份恢复设置。",
        ["Creation history was recovered from saved task records."]="已从保存的任务记录恢复创作历史。",
        ["Some saved task records could not be read; their files were preserved."]="部分任务记录暂时无法读取，相关文件已保留。",
        ["This workspace was created by a newer version. Update LightX2V before saving changes."]="此工作区由更新版本创建，请先更新 LightX2V 再保存修改。",
        ["Legacy workspace settings could not be read. Please configure your workspace again."]="暂时无法读取旧工作区设置，请重新配置工作区。",
        ["Unable to save settings"]="无法保存设置",
        ["Unable to stop generation"]="无法停止生成",
        ["Check and repair"]="检查并修复",
        ["Verify model files and download missing or damaged files."]="校验模型文件，并补齐缺失或损坏的文件。",
        ["Text-to-image prompt enhancement"]="文生图提示词增强",
        ["Reference-image prompt enhancement"]="参考图提示词增强",
        ["Searching · {0} compatible environments available. You can choose one now."]="正在搜索，已有 {0} 个可用环境，可以直接选择。",
        ["Environment search time limit reached"]="本轮环境搜索已完成，可选择已找到的环境，或手动选择后重新检查。",
        ["Stop searching"]="停止搜索",
        ["Finish the graphics software step in setup, then check again."]="请在首次设置中完成显卡软件准备，再重新检查。",
        ["Finish setting up this computer before creating an image."]="请先完成本机环境设置，再开始生图。",
        ["Wait for setup to finish preparing this computer."]="正在准备本机环境，完成后即可开始生图。",
        ["Prepare the base image model in the right sidebar."]="请先在右侧栏准备基础图像模型。",
        ["Wait for the base model download to finish."]="请等待基础模型下载完成。",
        ["Wait for the reference images to finish importing."]="请等待参考图片导入完成。",
        ["Download reference-image prompt enhancement, or use the base model to continue."]="请下载参考图提示词增强模型，或使用基础模型继续生图。",
        ["Download text-to-image prompt enhancement, or use the base model to continue."]="请下载文生图提示词增强模型，或使用基础模型继续生图。",
        ["Prompt enhancement is unavailable. Use the base model to continue."]="提示词增强暂不可用，可使用基础模型继续生图。",
        ["Choose a supported image size and aspect ratio."]="请选择支持的图片尺寸和比例。",
        ["Describe the image you want to create."]="请输入你想生成的画面。",
        ["Shorten the prompt to 20,000 characters or fewer."]="请将提示词缩短至 20,000 个字符以内。",
        ["Download enhancement model"]="下载增强模型",
        ["Use the base model"]="使用基础模型",
        ["Creation history could not be opened. Check workspace permissions or choose another workspace in Settings."]="暂时无法打开创作历史，请检查工作区权限，或在设置中选择其他工作区。",
        ["Selecting a download source…"]="正在自动选择下载线路…",
        ["Estimating remaining time…"]="正在估算剩余时间…",
        ["Less than a minute remaining"]="预计还需不到 1 分钟",
        ["About {0} min remaining"]="预计还需约 {0} 分钟",
        ["About {0} h {1} min remaining"]="预计还需约 {0} 小时 {1} 分钟",
        ["Downloading from {0}"]="正在从 {0} 下载",
        ["Switching download source to {0}…"]="正在切换到 {0} 继续下载…",
        ["Download enhancement models when needed. Turn enhancement off to create with the base model."]="按需下载提示词增强模型。关闭增强即可使用基础模型生图。",
        ["Automatic setup downloads about 1.8 GB. Existing downloads are verified and reused."]="自动配置需下载约 1.8 GB；已有安装包会先校验，再复用。",
        ["Automatic setup currently supports Radeon 8060S. Choose a compatible existing environment for other devices."]="当前自动配置支持 Radeon 8060S。其他设备可选择检查通过的已有环境。",
        ["Choose Python executable"]="选择 Python 程序",
        ["Waiting for log output…"]="暂无日志输出，生成过程中将自动更新…",
        ["No saved log output"]="暂无保存的日志",
        ["Unable to read log"]="无法读取日志",
        ["Unable to open Explorer"]="无法打开资源管理器",
        ["Output folder is missing"]="输出目录不存在",
        ["Copy link"]="复制链接",
        ["Link copied"]="链接已复制，可粘贴到浏览器打开",
        ["Requested browser to open model page"]="已请求浏览器打开模型页面；如未出现窗口，可复制链接打开。",
        ["Unable to open model page"]="无法打开模型页面",
        ["Launch location restricts desktop integration"]="请从桌面快捷方式或普通安装目录重新打开 LightX2V；当前启动位置限制了网页和文件夹访问。",
        ["First-time setup"]="首次使用设置",
        ["Choose workspace"]="选择工作目录",
        ["Prepare environment"]="准备运行环境",
        ["Prepare models"]="准备模型",
        ["Generate the first image"]="生成第一张图片",
        ["Environment"]="运行环境",
        ["Models"]="模型",
        ["First image"]="首次出图",
        ["Choose where to keep environments, models and creations"]="选择环境、模型和创作的保存目录",
        ["Existing environments and models can be reused. New files stay in this workspace."]="可以复用已有环境和模型，新安装的文件会保存在此工作目录中。",
        ["Use a compatible local environment, or install the validated AMD environment in the workspace."]="可使用检查通过的本机环境，或在工作目录中自动安装已验证的 AMD 运行环境。",
        ["Use selected environment"]="使用选中的本机环境",
        ["Install automatically in workspace"]="在工作目录中自动安装",
        ["Use Tsinghua mirror for Python packages"]="使用清华镜像下载 Python 依赖",
        ["Find existing models or download missing files"]="查找已有模型，下载缺少的文件",
        ["Find existing models"]="查找已有模型",
        ["Also prepare prompt enhancement models"]="同时准备提示词增强模型",
        ["Your local environment is ready"]="本机运行环境已准备好",
        ["Generate a 512 image to verify the complete workflow. The image will appear in your creation history."]="生成一张 512 图片，验证完整流程。图片会保存在创作记录中。",
        ["View setup log"]="查看准备日志",
        ["Back"]="上一步",
        ["Continue"]="继续",
        ["Download required models"]="下载所需模型",
        ["Enter workspace"]="进入工作区",
        ["Setup assistant"]="配置向导",
        ["No compatible environment found; use the setup assistant"]="没有找到可用环境，请使用配置向导自动安装",
        ["Setup cancelled; progress is saved"]="准备已停止，已完成的下载会保留，可继续重试。",
        ["Setup cancelled"]="准备已停止",
        ["Setup failed"]="准备失败，可查看日志后重试",
        ["Choose a compatible environment"]="请选择检查通过的环境，或使用自动安装",
        ["Finding Python environments"]="正在查找本机 Python 环境",
        ["Checking Python environments"]="正在检查以下 Python 环境的依赖和 GPU",
        ["Checked {0} · {1} available"]="已检查 {0} 个环境，{1} 个可用",
        ["Searching local environments"]="正在查找并检查本机环境",
        ["Choose an environment or install automatically"]="选择可用环境，或自动安装新环境",
        ["Preparing LightX2V source"]="正在准备 LightX2V 运行文件",
        ["Environment ready"]="运行环境检查通过",
        ["Searching local models"]="正在查找已有模型",
        ["Model discovery complete"]="模型查找完成",
        ["Generating the first image"]="正在生成第一张图片",
        ["First image ready"]="首张图片已生成",
        ["Downloading required models"]="正在下载必需模型",
        ["Downloading environment"]="正在下载运行环境",
        ["Reusing verified downloads"]="正在复用校验通过的下载缓存",
        ["Checking downloads"]="正在校验下载文件",
        ["Preparing Python"]="正在准备 Python",
        ["Installing dependencies"]="正在安装运行依赖",

        ["Download source"]="下载源",["Download all models"]="下载全部模型",["Stop downloads"]="停止下载",["Download guide"]="下载指南",["Download"]="下载",["Stop"]="停止",["Prompt enhancement"]="Prompt 增强",["Model files ready"]="模型文件已就绪",["Missing model files"]="模型文件不完整",["Preparing download"]="准备下载…",["Checking model files"]="正在校验模型文件…",["Download failed"]="下载失败",["Download cancelled"]="下载已停止",["All models ready"]="全部模型已就绪",["Configure Python first"]="请先在设置中选择原生 Windows Python 环境",["Model download help"]="自动下载会获取并校验完整模型。也可使用对应的官方工具运行下方命令手动下载。",["Copy command"]="复制命令",["Open model page"]="打开模型页面",["Show reasoning"]="显示思考过程",["Copy enhanced prompt"]="复制增强提示词",["Thinking"]="正在思考",["Writing enhanced prompt"]="正在编写增强提示词",["Enhanced"]="已增强",["Enhancement incomplete"]="增强未完成",["enhancement"]="正在增强提示词",
        ["Add reference images"]="添加参考图片",["Remove image"]="移除图片",["Up to 3 reference images"]="最多添加 3 张参考图片",["Choose an aspect ratio"]="请选择画面比例",["missing_image"]="找不到所选图片",["image_too_large"]="图片需小于 100 MB、4000 万像素",["unsupported_image"]="请选择 PNG、JPEG、WebP、BMP 或 TIFF 图片",["invalid_image"]="无法读取此图片，请检查文件是否有效",
        ["General settings"]="通用设置",["Settings summary"]="共 3 项配置，语言可随时切换。",["Configured"]="已配置",["Not configured"]="未配置",["PyTorch environment"]="PyTorch 环境",["LightX2V workspace"]="LightX2V 工作目录",["Advanced configuration"]="高级配置",["Search local environment"]="搜索本机环境",["Check passed"]="检查通过",["Not checked"]="未检查",["No native environment found"]="未找到可用的原生 Windows 环境，请选择 Python 环境",["Workspace help"]="创作记录、参考图片和生成结果会保存在此目录中。",["Python help"]="选择原生 Windows python.exe，或填写包含 python.exe 的环境目录。",
        ["8-step generation"]="8 步生成",
        ["New creation"] = "新建创作",
        ["Recent creations"] = "最近创作",
        ["Workspace"] = "工作空间",
        ["Image generation"] = "图像生成",
        ["Inspiration starts here"] = "灵感从这里开始",
        ["Your generated images will appear here"] = "生成的图像会出现在这里",
        ["Local inference"] = "本地推理",
        ["Settings"] = "设置",
        ["Bring your imagination into view."] = "让想象，在此成像。",
        ["Describe your inspiration and let your PC create it."] = "用文字描绘灵感，交给你的电脑来实现。",
        ["Runs locally"] = "本地运行",
        ["A little wonder"] = "一点奇想",
        ["A frame of light"] = "一帧光影",
        ["A touch of nature"] = "一处自然",
        ["Describe the image you want to create…"] = "描述你想生成的画面…",
        ["Generate image"] = "生成图像",
        ["Stop generation"] = "停止生成",
        ["Stopping"] = "正在停止…",
        ["Model preparation"] = "模型准备",
        ["Generation settings"] = "生成参数",
        ["Generated"]="已生成",
        ["Image size"] = "画面尺寸",
        ["Aspect ratio"] = "画面比例",
        ["Adaptive"] = "自适应",
        ["Output size"] = "输出尺寸",
        ["Seed"] = "随机种子",
        ["Random"] = "随机",
        ["Fixed 8-step sampling"] = "固定 8 步采样",
        ["Ready"] = "已就绪",
        ["Not connected"] = "尚未连接",
        ["Checking environment"] = "正在检查环境…",
        ["View log"] = "查看日志",
        ["Hide log"] = "收起日志",
        ["Copy image"] = "复制图像",
        ["Export image"] = "导出图像",
        ["Show in Explorer"] = "在资源管理器中显示",
        ["Reuse settings"] = "复用参数",
        ["Ready to create"] = "可以开始创作",
        ["Use as reference"] = "图生图",
        ["Add this image as a reference to the current prompt"] = "将此图片添加为参考图，继续编辑",
        ["Remove from history"] = "移出历史（保留文件）",
        ["Connect environment"] = "连接环境",
        ["Choose"] = "选择",
        ["Save"] = "保存",
        ["Cancel"] = "取消",
        ["Language"] = "语言",
        ["App workspace"] = "创作工作区",
        ["Python environment"] = "Python 环境",
        ["LightX2V source"] = "LightX2V 源码",
        ["Model directory"] = "模型目录",
        ["Settings description"] = "连接本机的原生 Windows 推理环境。创作记录、输入参数和图像会保存在工作区中。",
        ["Native Windows · AMD ROCm"] = "原生 Windows · AMD ROCm",
        ["All images are generated locally"] = "所有图像均在本机生成",
        ["Return to active generation"] = "返回正在生成的图像",
        ["running"] = "生成中",
        ["completed"] = "已完成",
        ["failed"] = "生成失败",
        ["cancelled"] = "已取消",
        ["interrupted"] = "已中断",
        ["loading"] = "正在加载模型",
        ["encoding"] = "正在编码提示词",
        ["sampling"] = "正在生成图像",
        ["decoding"] = "正在解码图像",
        ["Interrupted message"] = "上次退出前生成未完成，可复制原提示词重新生成。",
        ["Generation failed"] = "生成失败，请查看日志了解原因。",
        ["Environment connected"] = "环境已连接",
        ["Environment check failed"] = "环境检查失败",
        ["Copied"] = "已复制",
        ["Exported"] = "已导出",
        ["Preparing"] = "准备中",
        ["Only one generation at a time"] = "请等待当前生成完成",
        ["Enter a valid seed"] = "请输入 0–4294967295 之间的整数种子",
        ["Choose model"] = "选择模型",
        ["Show settings panel"] = "显示参数面板",
        ["Close"] = "关闭",
        ["Minimize"] = "最小化",
        ["Maximize"] = "最大化",
        ["Restore"] = "还原",
        ["Model variants"] = "模型版本",
        ["2K memory"] = "2K 图像需要更多可用内存",
        ["Exit while running"] = "正在生成图像。退出将停止本次任务。",
        ["Generation cancelled"] = "本次生成已停止，可复制上方提示词重新生成。"
    };
    static readonly Dictionary<string, string> English = new() { ["Workspace help"]="Creation history, reference images and generated images are saved in this workspace.", ["Python help"]="Choose a native Windows python.exe or the environment directory containing it.", ["Exit while running"]="An image is being generated. Quitting will stop this task.", ["Launch location restricts desktop integration"]="This launch location restricts opening websites and folders. Close this copy and reopen LightX2V from its desktop shortcut or a normal installation folder.", ["Requested browser to open model page"]="The model page was sent to your browser. If no window appears, copy the link into your browser.", ["Link copied"]="Link copied. Paste it into your browser to open the page.", ["enhancement"]="Enhancing prompt",["Model download help"]="Automatic download retrieves and verifies all model files. For a manual download, run this command with the corresponding official CLI.",["Configure Python first"]="Choose a native Windows Python environment in Settings first.", ["missing_image"]="The selected image is missing.",["image_too_large"]="Choose an image under 100 MB and 40 million pixels.",["unsupported_image"]="Choose a PNG, JPEG, WebP, BMP or TIFF image.",["invalid_image"]="Unable to read this image.",["Up to 3 reference images"]="Add up to 3 reference images.",["Settings summary"]="3 settings. You can switch language at any time.", ["Generated"]="Generated", ["running"] = "Generating", ["completed"] = "Completed", ["failed"] = "Failed", ["cancelled"] = "Cancelled", ["interrupted"] = "Interrupted", ["loading"] = "Loading model", ["encoding"] = "Encoding prompt", ["sampling"] = "Generating image", ["decoding"] = "Decoding image", ["Interrupted message"] = "The app exited before generation finished. Copy the earlier prompt to try again.", ["Generation failed"] = "Generation failed. Open the log for details.", ["2K memory"] = "2K images need more available memory", ["Enter a valid seed"] = "Enter an integer seed between 0 and 4294967295.", ["Settings description"] = "Connect a native Windows inference environment. Creation history, parameters and images are stored in the workspace.", ["Generation cancelled"] = "Generation stopped. Copy the earlier prompt to try again." };
}
