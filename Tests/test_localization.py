"""Check every shipping UI catalog against the existing Windows keys."""
import json
from pathlib import Path
import re
import unittest
from xml.etree import ElementTree

ROOT = Path(__file__).resolve().parents[1]
APP = ROOT / 'LightX2V.Windows'
LANGUAGES = {'fr', 'ja', 'ko', 'de', 'ru', 'es', 'pt'}


class LocalizationTests(unittest.TestCase):
    def test_catalog_coverage_and_format_arguments(self):
        sources = [APP / 'L10n.cs', *APP.glob('*Strings.cs')]
        keys = {json.loads(key) for source in sources for key in
                re.findall(r'\[("(?:[^"\\]|\\.)*")\]\s*=', source.read_text(encoding='utf-8'))}
        paths = list((APP / 'Localization').glob('*.json'))
        self.assertEqual({path.stem for path in paths}, LANGUAGES)
        for path in paths:
            catalog = json.loads(path.read_text(encoding='utf-8'))
            self.assertFalse(keys - catalog.keys(), (path, keys - catalog.keys()))
            for key, value in catalog.items():
                with self.subTest(language=path.stem, key=key):
                    self.assertTrue(value.strip())
                    self.assertEqual(sorted(re.findall(r'\{\d+[^}]*\}', value)),
                                     sorted(re.findall(r'\{\d+[^}]*\}', key)))

    def test_installer_labels(self):
        source = (ROOT / 'Installer/Setup.cs').read_text(encoding='utf-8')
        keys = set(re.findall(r'Label\("[^"]+",\s*"([^"]+)"\)', source))
        languages = ElementTree.parse(ROOT / 'Installer/Languages.xml').getroot()
        self.assertEqual({locale.attrib['code'] for locale in languages}, LANGUAGES)
        for locale in languages:
            self.assertEqual({entry.attrib['key'] for entry in locale}, keys)
            self.assertTrue(all(entry.text.strip() for entry in locale))
