# LightX2V <img src="docs/assets/AppIcon.png" alt="" width="36" height="36" align="absmiddle">

[简体中文](README.zh-CN.md)

A native Windows app for local image generation and editing with [Qwen-Image-2.1-Turbo](https://huggingface.co/Qwen/Qwen-Image-2.1-Turbo). It uses [LightX2V](https://github.com/ModelTC/LightX2V) for inference and [llama.cpp](https://github.com/ggml-org/llama.cpp) for optional prompt enhancement. CUDA and ROCm have been exercised on the RTX 4070 Laptop GPU and Radeon 8060S.

## Download

| Channel | Windows 11 · x64 | Commit | Date (UTC+8) |
| --- | --- | --- | --- |
| Latest | [Download Latest APP](https://github.com/ModelTC/LightX2V-Windows-App/releases/download/latest/LightX2V-Setup.exe) | [`9a9e1ef`](https://github.com/ModelTC/LightX2V-Windows-App/commit/9a9e1eff8d9592568fcde184c2748dd42680d3f2) | 2026-11-30 17:29 |
| Stable | [⬇️ Download Stable APP](https://github.com/ModelTC/LightX2V-Windows-App/releases/download/stable/LightX2V-Setup.exe) · **⭐ Recommended** | [`e5eb270`](https://github.com/ModelTC/LightX2V-Windows-App/commit/e5eb2709627533c03a20d404fd3bb48419736194) | 2026-11-29 15:03 |

**Downloading with Microsoft Edge.** If Edge says that `LightX2V-Setup.exe` “isn’t commonly downloaded,” first confirm you downloaded it from [this repository’s releases](https://github.com/ModelTC/LightX2V-Windows-App/releases). In the Edge downloads list, hover over the file, click **…** next to its name, and select **Keep**. If Edge asks again, expand **Show more** and click **Keep anyway**.

The app bundles LightX2V source, llama.cpp, and .NET. Model weights and a compatible Python environment are prepared separately in the app.

Each channel keeps one app package. Updating Stable replaces its previous package. Ordinary builds update Latest.

[Promote Latest to Stable](https://github.com/ModelTC/LightX2V-Windows-App/actions/workflows/promote-stable.yml)

**First launch on Windows:** Run `LightX2V-Setup.exe`, install the app, then open LightX2V and choose a workspace. The package is unsigned. If Windows flags it, verify its origin and SHA-256 on the release page for your download channel ([Stable](https://github.com/ModelTC/LightX2V-Windows-App/releases/tag/stable) or [Latest](https://github.com/ModelTC/LightX2V-Windows-App/releases/tag/latest)). See [Getting started](docs/getting-started.md) for setup.

### Supported models

- [Qwen-Image-2.1-Turbo](https://huggingface.co/Qwen/Qwen-Image-2.1-Turbo)
- [Qwen-Image-2.1-Turbo-INT8](https://huggingface.co/lightx2v/Qwen-Image-2.1-Turbo-INT8)
- [Qwen-Image-2.1-PE-T2I-GGUF-Q8_0](https://huggingface.co/lightx2v/Qwen-Image-2.1-PE-T2I-GGUF-Q8_0)
- [Qwen-Image-2.1-PE-I2I-GGUF-Q8_0](https://huggingface.co/lightx2v/Qwen-Image-2.1-PE-I2I-GGUF-Q8_0)

## Build from source

On Windows x64, install .NET SDK 10.0.403, Python 3.12, and Visual Studio C++ x64 Build Tools with a Windows SDK, then run:

```powershell
git clone https://github.com/ModelTC/LightX2V-Windows-App.git
cd LightX2V-Windows-App
.\build.ps1 -Destination .\dist\LightX2V
.\dist\LightX2V-Setup.exe
```
