# Third-party components

This application uses the following projects. Their licenses apply to their respective components; model weights and software licenses are separate. The repository currently provides no separate license grant for the App's original code.

| Component | Source / fixed version | License information |
| --- | --- | --- |
| LightX2V inference source | [ModelTC/LightX2V](https://github.com/ModelTC/LightX2V), commit `acc30da4434bdbf6f3fc825a6ad68d53382d7c70` | Apache-2.0; [retained license](third_party/licenses/LightX2V-Apache-2.0.txt); additional component licenses remain inside the bundled source |
| CPython development headers and import library | [Python 3.12.10 for Windows x64](https://www.nuget.org/packages/python/3.12.10), package SHA-256 `0eb85c2dfccccf1b17352de4c397f69194035b7d37149eacc16f1147d93de3b8`, used for Triton launcher compilation | PSF license included in `cpython-3.12.10-sdk.zip` |
| llama.cpp | [ggml-org/llama.cpp](https://github.com/ggml-org/llama.cpp), official Windows Vulkan release `b11564` | MIT; retained at `LightX2V.Windows/Resources/LICENSE-llama.cpp.txt` and copied into the runtime |
| LLVM OpenMP runtime | Included by the pinned llama.cpp release | The release's `LICENSE-LLVM-OpenMP` is copied alongside its binaries |
| .NET / WPF | Microsoft .NET 10, self-contained Windows x64 publish | SDK `LICENSE.txt` and `ThirdPartyNotices.txt` are retained in the portable package |
| Python and inference dependencies | Downloaded into the user's workspace using the committed AMD / CUDA manifests | Licenses distributed in the official Python archive and wheel metadata remain with the installed environment |

The [source provenance](third_party/source-provenance.json) records the official and bundled archive hashes and the paths removed during packaging. Every retained file comes directly from the official archive.

Qwen-Image-2.1-Turbo, PE-T2I and PE-I2I weights are downloaded separately from their model repositories. Consult the model cards and their licenses before use or redistribution; this repository does not include their weights. GPU driver assistants are downloaded from the vendors when requested; this repository does not redistribute the driver installers.
