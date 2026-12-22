"""Check the mix operations and the actual assets shipped with the game."""

import json
import subprocess
import unittest
import wave

import numpy as np

from render import EFFECT_DB, OUT, TRACKS, gain_stage
from score import lay
from synth import RATE


class MixTests(unittest.TestCase):
    def test_circular_placement_matches_per_sample_addition(self):
        rng = np.random.default_rng(44)
        for size in (1, 2, 17, 129, 2048):
            offsets = [-size, -1, 0, 1, size - 1, size]
            offsets.extend(rng.integers(-4 * size, 4 * size, size=60))
            for i, start in enumerate(offsets):
                n = size if i < 6 else rng.integers(1, size + 1)
                gain = rng.uniform(-2, 2)
                note = rng.normal(size=n)
                actual = rng.normal(size=size)
                expected = actual.copy()
                for j, sample in enumerate(note):
                    expected[(start + j) % size] += sample * gain
                lay(actual, note, start, gain)
                np.testing.assert_allclose(actual, expected)

    def test_gain_stage_preserves_polarity_and_rejects_clipping(self):
        rng = np.random.default_rng(101)
        for shape in ((RATE // 10,), (15847,), (8192, 2)):
            signal = rng.normal(size=shape).astype(np.float32)
            ref = gain_stage(signal, -20, .61)
            self.assertGreater(np.std(ref), .02)
            for _ in range(32):
                source = signal * float(10 ** rng.uniform(-4, 2))
                out = gain_stage(-source, -20, .61)
                np.testing.assert_allclose(out, -ref, atol=1e-6)
                self.assertLessEqual(abs(out).max(), .61)

    def test_reject_silence(self):
        with self.assertRaises(ValueError):
            gain_stage(np.zeros(RATE), -20, .61)


class DeliveryTests(unittest.TestCase):
    def test_pcm_effects(self):
        for key in EFFECT_DB:
            with self.subTest(effect=key):
                with wave.open(str(OUT / f"{key}.wav")) as f:
                    self.assertEqual(f.getparams()[:3], (1, 2, RATE))
                    x = np.frombuffer(f.readframes(f.getnframes()), "<i2")
                self.assertGreater(np.std(x), 40)
                self.assertLess(abs(x.astype(int)).max(), 22000)
                self.assertEqual((x[0], x[-1]), (0, 0))

    def test_compressed_loop_boundaries(self):
        for key in TRACKS:
            with self.subTest(music=key):
                path = OUT / f"{key}.ogg"
                details = subprocess.check_output([
                    "ffprobe", "-v", "error", "-of", "json", "-show_entries",
                    "stream=channels,sample_rate,duration_ts", path
                ])
                info = json.loads(details)["streams"][0]
                self.assertEqual(info["channels"], 2)
                self.assertEqual(int(info["sample_rate"]), RATE)
                raw = subprocess.check_output([
                    "ffmpeg", "-v", "error", "-i", path, "-f", "f32le", "-"
                ])
                x = np.frombuffer(raw, "<f4").reshape(-1, 2)
                self.assertLessEqual(45 * RATE, len(x))
                self.assertLessEqual(len(x), 90 * RATE)
                self.assertEqual(len(x), info["duration_ts"])
                self.assertLess(abs(x).max(), .8)
                self.assertGreater(x.std(axis=0).min(), .055)
                jump = abs(x[0] - x[-1]).max()
                normal_step = np.std(np.diff(x, axis=0))
                self.assertLess(jump, min(.035, 5 * normal_step))


if __name__ == "__main__":
    unittest.main()
