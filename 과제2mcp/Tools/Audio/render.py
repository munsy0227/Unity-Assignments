"""Render original audio into the corresponding Unity Resources directory."""

import argparse
from pathlib import Path
import subprocess
import uuid
import wave

import numpy as np

from synth import RATE, effects, room

OUT = Path(__file__).resolve().parents[2] / "Assets/Resources/Bell/Audio"
TRACKS = ("title", "forest", "tide", "crown", "boss", "ending")

# Loudest 100 ms of a cue before in-game gain. Small repeated sounds sit lower.
EFFECT_DB = {
    "move": -32, "select": -27, "step": -28, "jump": -24,
    "doublejump": -23, "land": -21, "dash": -23, "swing": -23,
    "swing2": -22, "hit": -19, "hurt": -18, "death": -17, "kill": -22,
    "soul": -30, "heal": -23, "bell": -20, "warn": -22, "slam": -18,
    "wave": -22, "shot": -21, "rock": -21, "bossdeath": -17, "finalbell": -16
}


def gain_stage(signal, rms_db, peak):
    """Soft-limit transients after matching a reference level."""
    if signal.ndim == 1:
        size = RATE // 10
        windows = np.lib.stride_tricks.sliding_window_view(signal, size)
        energy = np.max(np.mean(windows[::size // 2] ** 2, axis=1))
    else:
        energy = np.mean(signal ** 2)
    if not np.isfinite(energy) or energy <= 0:
        raise ValueError("Silent or invalid source")
    gain = 10 ** (rms_db / 20) / np.sqrt(energy)
    return peak * np.tanh(signal * (gain / peak))


def write_clip(path, signal):
    """Write complete clips before exposing them to an open Unity editor."""
    music = signal.ndim == 2
    temp = path.with_name(path.name + "~")
    if music:
        subprocess.run([
            "ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(RATE),
            "-ac", "2", "-i", "pipe:0", "-c:a", "libvorbis",
            "-q:a", "6.5", "-f", "ogg", str(temp)
        ], input=signal.astype("<f4", copy=False).tobytes(), check=True)
    else:
        with wave.open(str(temp), "wb") as audio:
            audio.setnchannels(1)
            audio.setsampwidth(2)
            audio.setframerate(RATE)
            audio.writeframes(np.rint(signal * 32767).astype("<i2").tobytes())
    meta = path.with_name(path.name + ".meta")
    if not meta.exists():
        # Keep long cues compressed in memory. The short ones use mono PCM.
        meta.write_text(f"""fileFormatVersion: 2
guid: {uuid.uuid4().hex}
AudioImporter:
  externalObjects: {{}}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: {int(music)}
    sampleRateSetting: 0
    sampleRateOverride: {RATE}
    compressionFormat: {int(music)}
    quality: 0.86
    conversionMode: 0
    preloadAudioData: 1
  platformSettingOverrides: {{}}
  forceToMono: 0
  normalize: 0
  loadInBackground: 0
  ambisonic: 0
  3D: 0
  userData:
  assetBundleName:
  assetBundleVariant:
""")
    temp.replace(path)
    print(f"{path.name:16} {len(signal)/RATE:6.2f}s "
          f"peak {np.max(np.abs(signal)):.3f}", flush=True)


def render_fx(directory):
    rng = np.random.default_rng(731001)
    clips = effects(rng)
    if clips.keys() != EFFECT_DB.keys():
        raise ValueError("Every cue needs a mix level")
    for key, dry in clips.items():
        hall = key in ("bell", "finalbell", "death", "bossdeath", "heal")
        seconds = 2.35 if hall else .24
        signal = np.pad(dry, (0, round(RATE * seconds)))
        signal += (.18 if hall else .08) * room(rng, signal, seconds)
        x = gain_stage(signal, EFFECT_DB[key], .62)
        write_clip(directory / f"{key}.wav", x)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--out", type=Path, default=OUT)
    parser.add_argument("cues", nargs="*",
                        help="fx or any of " + ", ".join(TRACKS))
    options = parser.parse_args()
    options.out.mkdir(parents=True, exist_ok=True)
    for key in options.cues or ("fx", *TRACKS):
        if key == "fx":
            render_fx(options.out)
        elif key in TRACKS:
            from score import score

            signal = score(key)
            x = gain_stage(signal, -19.5 if key == "boss" else -21, .77)
            write_clip(options.out / f"{key}.ogg", x)
        else:
            parser.error(f"Unknown cue {key}")


if __name__ == "__main__":
    main()
