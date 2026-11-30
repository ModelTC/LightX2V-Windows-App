"""Verify the committed, pinned first-run payload before publishing.

Pins are deliberately not resolved against the latest package versions at build time.
The source archive contains a trimmed copy of the recorded official LightX2V revision.
"""
import hashlib
import json
from pathlib import Path
import zipfile

root = Path(__file__).resolve().parent / 'LightX2V.Windows/Resources/Setup'
manifest = json.loads((root / 'manifest.json').read_text(encoding='utf-8'))
if manifest['schema'] != 1 or manifest['profile'] != 'native-amd-gfx1151-v2':
    raise ValueError('Unknown native setup profile')
packages = manifest['packages']
if len({p['name'] for p in packages}) != len(packages):
    raise ValueError('Duplicate package names')
lock = [p for p in (root / 'requirements-windows.lock').read_text(encoding='utf-8').splitlines() if p and not p.startswith('#')]
if lock != [p['name'] + '==' + p['version'] for p in packages]:
    raise ValueError('Manifest and requirements lock differ')
for item in [manifest['python'], *packages]:
    if len(item['sha256']) != 64 or item['size'] <= 0 or not item['url'].startswith('https://'):
        raise ValueError('Invalid pinned artifact: ' + item['file'])
    if Path(item['file']).name != item['file']:
        raise ValueError('Invalid package name')
source = manifest['source']
if source['revision'] != 'acc30da4434bdbf6f3fc825a6ad68d53382d7c70':
    raise ValueError('Expected the fixed LightX2V source commit')
provenance = json.loads((root.parents[2] / 'third_party/source-provenance.json').read_text(encoding='utf-8'))
for key in ('revision', 'sha256', 'upstreamArchiveSha256'):
    if provenance[key] != source[key]:
        raise ValueError('Source provenance differs: ' + key)
if (root / source['archive']).resolve() != (root.parents[2] / provenance['archive']).resolve():
    raise ValueError('Source archive differs from the provenance path')
archive = root / source['archive']
if hashlib.sha256(archive.read_bytes()).hexdigest() != manifest['source']['sha256']:
    raise ValueError('Bundled native source checksum mismatch')
with zipfile.ZipFile(archive) as source:
    for entry in source.infolist():
        if entry.filename.startswith(('/', '\\')) or '..' in Path(entry.filename).parts:
            raise ValueError('Unsafe source path')
    if 'lightx2v/infer.py' not in source.namelist() or source.testzip():
        raise ValueError('Invalid native source archive')
print(f'First-run payload verified: {len(packages)} pinned packages; source {manifest["source"]["revision"]}')

sdk = root / 'cpython-3.12.10-sdk.zip'
if hashlib.sha256(sdk.read_bytes()).hexdigest() != '7fba2c909a8505f04cfa1a204b2ec901d948f9032a120968592039c1d7c9c487':
    raise ValueError('Bundled CPython compiler SDK checksum mismatch')

# The CUDA runtime is separate; normal builds validate committed pins, never resolve latest.
cuda = json.loads((root/'manifest-cuda.json').read_text(encoding='utf-8'))
if cuda['profile'] != 'native-nvidia-cu128-v2' or cuda['python'] != manifest['python'] or cuda['source'] != manifest['source']:
    raise ValueError('CUDA profile must share the bundled Python and verified source')
if any(p['name'].startswith(('rocm', 'amd-torch-device-')) for p in cuda['packages']): raise ValueError('ROCm packages in CUDA profile')
if len({p['name'] for p in cuda['packages']}) != len(cuda['packages']): raise ValueError('Duplicate CUDA packages')
if (root/'requirements-cuda.lock').read_text(encoding='utf-8').splitlines() != [p['name']+'=='+p['version'] for p in cuda['packages']]: raise ValueError('CUDA lock differs')
for p in cuda['packages']:
    if len(p['sha256'])!=64 or p['size']<=0 or not p['url'].startswith('https://'): raise ValueError('Invalid CUDA artifact')
print('CUDA payload verified:',len(cuda['packages']),'pinned packages')

assistants = json.loads((root.parent/'driver-assistants.json').read_text(encoding='utf-8'))
if {a['backend'] for a in assistants} != {'amd_rocm','cuda'}: raise ValueError('Missing official graphics assistant')
for a in assistants:
    artifact=a['download']
    if len(artifact['sha256'])!=64 or artifact['size']<=0 or not artifact['url'].startswith('https://') or Path(artifact['file']).name!=artifact['file']:raise ValueError('Invalid official installer pin')
print('Official graphics assistant pins verified: AMD / NVIDIA')
