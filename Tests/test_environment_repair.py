"""Check repair suggestions emitted before the GPU smoke test."""
import importlib.metadata
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / 'LightX2V.Windows/Backend'))
import environment_probe


class EnvironmentRepairTests(unittest.TestCase):
    def test_old_dependency_and_missing_triton_offer_manifest_package_names(self):
        def version(name):
            if name == 'triton-windows':
                raise importlib.metadata.PackageNotFoundError(name)
            return '1.0' if name == 'transformers' else '99.0'

        torch = SimpleNamespace(__version__='2.11.0+cu128',
                                cuda=SimpleNamespace(get_device_name=lambda index: 'fixture GPU'))
        events = []
        def emit(kind, **fields):
            events.append((kind, fields))

        with patch.object(sys, 'version_info', (3, 12)), patch.object(sys, 'platform', 'win32'), \
                patch('importlib.metadata.version', side_effect=version), \
                patch('importlib.util.find_spec', return_value=None), \
                patch.dict(sys.modules, {'torch': torch}), \
                patch('runtime_profile.detect_backend', return_value='cuda'):
            with self.assertRaisesRegex(RuntimeError, 'transformers>=5.20.2, triton-windows'):
                environment_probe.probe({'protocol': 1}, emit)

        self.assertEqual(events[0][0], 'repairable')
        self.assertEqual(events[0][1]['missing'], ['transformers', 'triton-windows'])
