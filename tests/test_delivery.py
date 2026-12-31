import re
import struct
import unittest
from pathlib import Path
from xml.etree import ElementTree

from check import ROOT, feature, module, version, check, validate


class DeliveryTests(unittest.TestCase):
    def test_inventory_and_translations(self):
        check()
        core = ROOT / "src" / (module + ".Core")
        keys = validate((core / "Words.tsv").read_text("utf8"))
        source = (core / "Feature.cs").read_text("utf8")
        calls = set(re.findall(r'(?:text(?:\.Format\(|\[)|Feedback\()"([a-z][a-z0-9_.]*)"', source))
        calls.discard("btn.")
        self.assertTrue(calls <= keys, calls - keys)
        if feature == "Homestead":
            for action in ("harvest", "pet", "water", "repair"):
                for suffix in ("none", "all"):
                    self.assertIn("btn." + action + "_" + suffix, keys)

    def test_guides_include_both_languages_and_shortcut(self):
        for filename in ("README.md", "README.zh-CN.md"):
            text = (ROOT / filename).read_text("utf8")
            for token in ("## English", "## 简体中文", "install.cmd", "uninstall.cmd", "media/cover.png",
                          "F7" if feature == "Homestead" else "F8", "Windows", "Esc"):
                self.assertIn(token, text)

    def test_public_guides_and_full_size_images(self):
        repo = "https://github.com/transbot/Melvor2Aurora-" + feature
        shots = {(p.relative_to(ROOT)).as_posix() for p in (ROOT / "media/screenshots").glob("*.png")}
        self.assertEqual(len(shots), 8)
        for guide in ("README.md", "README.zh-CN.md"):
            text = (ROOT / guide).read_text("utf8")
            for item in ("v"+version, "]("+repo+")", "]("+repo+"/releases/latest)", "Screenshots", "游戏截图"):
                self.assertIn(item, text, guide)
            links = re.findall(r"\[!\[[^\]\n]+\]\((media/screenshots/[^)]+\.png)\)\]\(\1\)", text)
            self.assertCountEqual(links, shots, guide)
        for name in shots:
            data = (ROOT / name).read_bytes()
            self.assertEqual(data[:8], b"\x89PNG\r\n\x1a\n")
            self.assertEqual(struct.unpack(">II", data[16:24]), (1280, 800))

    def test_consistent_cover(self):
        data = (ROOT / "media/cover.png").read_bytes()
        self.assertTrue(data.startswith(b"\x89PNG\r\n\x1a\n"))
        self.assertEqual(struct.unpack(">II", data[16:24]), (1600, 900))

    def test_single_package(self):
        build = (ROOT / "build.ps1").read_text("utf-8-sig")
        self.assertEqual(build.count("New-AuroraPackage @spec"), 1)
        for step in ("check.py", "unittest", "Logic.csproj", "-win64.zip", "Cover = $true"):
            self.assertIn(step, build)
        spec = ElementTree.parse(ROOT / "src" / (module + ".Core") / (module + ".Core.csproj"))
        self.assertEqual(spec.findtext("PropertyGroup/AssemblyName"), module + ".Core")
        for ref in spec.findall("ItemGroup/Reference"):
            self.assertEqual(ref.findtext("Private").lower(), "false")

    def test_read_only_checks(self):
        yml = (ROOT / ".github/workflows/verify.yml").read_text("utf8")
        self.assertRegex(yml, r"contents:\s*read")
        self.assertNotRegex(yml, r"pull_request_target|:\s*write\b|secrets\.")
        self.assertIn("persist-credentials: false", yml)
        self.assertIn("unittest discover", yml)
        self.assertRegex(yml, r"actions/checkout@[a-f0-9]{40}")


if __name__ == "__main__":
    unittest.main()
