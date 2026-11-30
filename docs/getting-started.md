# Getting started <img src="assets/AppIcon.png" alt="" width="36" height="36" align="absmiddle">

Choose your interface language during first-time setup or in General settings. English, Simplified Chinese, French, German, Japanese, Korean, Portuguese, Russian and Spanish are available. The choice is saved independently of the workspace.

## Prepare the app

Download and run `LightX2V-Setup.exe`. Choose **Install now**, then **Open LightX2V**. The first-run assistant lets you choose the workspace for your models, environment and outputs.

This is an unsigned build. The release page provides the package SHA-256 for checking download integrity. If Windows blocks the app, first confirm that it came from this project's Releases page. You do not need to disable Windows protection or change system security settings.

## Complete first-time setup

Choose your language and workspace, then select a Windows Python executable or choose **Search local environments** to find or prepare a compatible PyTorch environment. If environment installation reports that the path is too long, choose a shorter workspace path such as `C:\LightX2V` and retry. Select **Save** to verify the environment and open the workspace. Download models from the right sidebar when you need them.

For later changes, **General settings** uses three compact cards: language, workspace and PyTorch environment. Environment search and preview preparation do not switch your active workspace until you save. Environment search and installation open in a separate dialog. WSL and a system CUDA Toolkit are not required; the portable package includes .NET.

## Create your first image

Select **Standard** or **INT8** in the Qwen model picker. The sidebar shows the generation weights required for your selection. Both variants support generation and reference-image editing. The optional PE-T2I and PE-I2I models enhance prompts.

Enter a scene description, choose a size and aspect ratio, and generate. Use the plus button to add reference images. The existing Prompt enhancement switch controls enhancement. For laptops, connect power and close applications using substantial GPU or system memory.

Starting with v0.3.7, the app automatically chooses model residency, offloading, or streaming from currently available resources. No manual performance mode is needed. Machines with sufficient capacity keep the ordinary inference path; constrained devices may spend more time reading from the CPU and SSD, including on first load.

512 output requires less image working memory than 1K or 2K, but does not shrink model weights. Choosing 512 alone does not establish that a model-loading memory failure is resolved. Check the task's resource plan and logs to distinguish loading, image computation, enhancement, and runtime failures.

CUDA acceptance on the RTX 4070 Laptop has been confirmed. The detailed v0.3.8 measurements cover four text-to-image runs on the 8 GB VRAM / 32 GB RAM configuration. See [RTX hardware results](rtx-4070-laptop-results.md) and [Automatic resource planning](automatic-resources.md).

## Data and upgrades

Creations and parameters are saved under the workspace's `outputs` folder; `workspace.json` indexes the history. Preferences are normally stored at `%LOCALAPPDATA%\LightX2V\configuration\preferences.json`. To upgrade from a build with **Application updates**, open General settings and check for updates. After you confirm, the app verifies the new package, closes and installs it, then reopens. To upgrade manually, close the old app, run the new channel installer, and choose a location where the installer can create a new `LightX2V` folder. Open the installed app and continue using your existing workspace. Complete models and downloaded installation packages can be reused.

Stopped downloads can be retried. Model status buttons recheck local completeness; downloads verify file hashes. If enhancement files are missing, use the appropriate model card to download them or turn off prompt enhancement. The send button tooltip explains missing requirements.

Damaged preferences and history indexes are preserved alongside their originals with a `.corrupt-*` suffix. The app can restore valid `.bak` settings or rebuild history from saved task records. An unsupported newer workspace format is preserved and requires a compatible app version.

For generation failures, inspect the task logs. Starting with v0.3.7, tasks also save `resource-plan.json`, stage telemetry, and host-memory samples. For GPU detection problems, inspect `setup/hardware-detection.json` in the workspace. Review usernames, local paths, prompts, and reference images before sharing diagnostic data.

v0.3.8 reuses v0.3.7 models, Python environments, and workspaces without clearing directories. It fixes Windows weight-reading paths and improves crash diagnostics; see [Windows checkpoint I/O](windows-checkpoint-io.md).

Starting with v0.3.9, select a sent prompt and use Ctrl+C or the context menu to copy it. The image-as-reference button below a generated result appends that image to the draft. Enter editing instructions and generate; existing draft text and parameters are not restored from the old task. A configured workspace is interactive on launch. Necessary environment checks run on submission, support cancellation, and preserve the draft on failure.

## Input and maintenance

Enter sends, Shift+Enter inserts a newline, and Ctrl+Enter remains available. An IME candidate confirmation does not submit. Add up to eight references using the file picker, drag and drop, clipboard image paste, or a generated image. Imports use a shared 100 MB / 40 megapixel policy; a failed batch preserves the previous draft.

Each creation remembers its size, aspect ratio and enhancement preference. Reusing a task selects its original creation and prepares the input without submitting it. Generation uses a new random seed.

General settings includes **Uninstall** with model weights, workspace records, and app/configuration groups. Managed Python environments are kept by default. Select **Also remove managed Python environments** to delete them. To reuse a kept environment after reinstalling, select the previous workspace in first-time setup and let the app verify its Python environment. Review the exact paths before confirming. External resources are unchecked by default; overlapping retained resources and directory links are rejected. Application removal follows the packaged file manifest and keeps other files placed in the application folder. A packaged application is needed to launch its maintenance helper. A failed maintenance job leaves a diagnostic under `%LOCALAPPDATA%\LightX2V-maintenance`. A dedicated desktop shortcut to the selected application is included in the uninstall preview.

With no saved configuration, the welcome window opens. Existing users return to their configured workspace.

The package keeps runtime files in `app` and documentation/licenses in `docs`. Keep both beside the public launcher. Models and workspaces are separate. Inference uses the verified bundled LightX2V source pinned by commit; an external checkout is never silently used for generation or overwritten.
