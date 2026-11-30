# Maintenance requirements

- Run relevant behavioral and interaction checks locally (including the Windows AMD host), then commit and push each verified batch. Use isolated workspaces; preserve existing user data and security settings.
- GitHub CI must compile, verify the complete package and pinned payloads, and publish Latest. Do not run behavioral tests, install their dependencies, or add test switches to GitHub builds. Keep local regression suites maintained.
- Wait for the build and Latest publication corresponding to the pushed commit. Report the exact source commit, direct download and build results; never present an older package as the result of current changes.
- Latest and Stable each retain one current package at a fixed download URL. Stable is a manual promotion of verified Latest bytes, without rebuilding or changing Latest. Do not promote before AMD and RTX acceptance is complete.
- Keep README content to downloads, build status and source build instructions. Public release text is English.
- Use localization resources consistently. Language preference is independent of the workspace; changing language preserves drafts, references and tasks.
- App-authored log file text is English. Preserve user input, model output and third-party logs in their original form.
- The Standard and INT8 Qwen model variants follow the Mac App model selector and preparation flow. Do not upgrade inference pins as part of UI work.

- First-run settings share the three compact language, workspace and Python environment cards with general settings. Save verifies the environment and opens the workspace. Models are downloaded on demand.

- Inference source is fixed to official LightX2V commit (`acc30da4434bdbf6f3fc825a6ad68d53382d7c70`) with unused directories and assets removed during packaging. Retain the original contents of bundled engine files. Both backend profiles must share this source; never resolve a moving branch at build or runtime.
- No current preferences means first-time setup. Do not infer configuration from a developer directory or load workspace history before explicit workspace confirmation. Do not silently import legacy preferences or expose legacy import in the first-run wizard.
- The public installer is LightX2V-Setup.exe. Its embedded update ZIP has only LightX2V.exe, app and docs at its top level. Keep layout ownership centralized and maintain both legacy package verification and manifest-only uninstall.
