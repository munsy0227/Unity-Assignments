"""Bell of the Fallen. Six original cues sharing the knight's A–D–F–E motif."""

import numpy as np

from synth import (RATE, TAU, bell, clock, drum, ensemble, envelope, piano,
                   pitch, ring, room, wind)

# Six-note voicings, from bass to treble. Lower-case roots are minor.
VOICES = {
    "d": (38, 45, 50, 53, 57, 64),
    "d/F": (41, 45, 50, 53, 57, 62),
    "d/A": (33, 45, 50, 53, 57, 62),
    "D": (38, 45, 50, 54, 57, 64),
    "B": (34, 41, 50, 53, 57, 62),  # B flat major seventh
    "B/D": (38, 46, 50, 53, 58, 65),
    "E": (39, 46, 51, 55, 58, 62),  # E flat major seventh
    "F": (41, 48, 53, 57, 60, 67),
    "F/A": (33, 41, 48, 53, 57, 60),
    "C": (36, 43, 48, 52, 55, 62),
    "C/E": (40, 43, 48, 52, 55, 60),
    "g": (31, 43, 50, 55, 58, 65),
    "g/B": (34, 43, 50, 55, 58, 62),
    "G": (31, 43, 50, 55, 59, 62),
    "a": (33, 40, 48, 52, 57, 60),
    "A": (33, 45, 49, 52, 55, 61),
    "As": (33, 45, 50, 52, 57, 62),
}


def lay(bus, samples, start, gain):
    """Wrap note tails into the next cycle instead of trimming them."""
    offset = start % len(bus)
    take = min(len(samples), len(bus) - offset)
    bus[offset:offset + take] += samples[:take] * gain
    if take < len(samples):
        bus[:len(samples) - take] += samples[take:] * gain


class Score:
    def __init__(self, seed, tempo, changes):
        self.rng = np.random.default_rng(seed)
        self.bar = 240 / tempo
        self.chords = [VOICES[name] for name in changes.split()]
        self.frames = round(self.bar * len(self.chords) * RATE)
        self.bus = np.zeros((2, self.frames), np.float32)

    def place(self, beat, sound, volume, pan=0, human=.012):
        seconds = beat * self.bar / 4 + self.rng.uniform(-human, human)
        angle = (pan + 1) * np.pi / 4
        gain = volume * self.rng.uniform(.91, 1.09)
        lay(self.bus[0], sound, round(seconds * RATE), gain * np.cos(angle))
        lay(self.bus[1], sound, round(seconds * RATE), gain * np.sin(angle))

    def play(self, beat, note, volume, pan=0, voice="piano", beats=3):
        duration = beats * self.bar / 4
        if voice in ("piano", "harp"):
            sound = piano(self.rng, note, duration + .44, voice == "harp")
        elif voice == "bell":
            sound = bell(pitch(note), duration + 1)
        else:
            sound = ensemble(self.rng, note, duration, voice)
        self.place(beat, sound, volume, pan)

    def line(self, start, bars, gain, voice, pan=0, transpose=0):
        """A melody score. Each event gives beat, MIDI note and held beats."""
        for i, phrase in enumerate(bars):
            for beat, note, length in phrase:
                self.play(4 * (start + i) + beat, note + transpose,
                          gain, pan, voice, length)

    def pad(self, bar, gain, voice="strings", length=4):
        chord = self.chords[bar]
        indices = (1, 2, 3, 4) if voice == "choir" else (0, 2, 3, 4)
        for index, pan in zip(indices, (.05, -.46, .51, -.18)):
            self.play(4 * bar, chord[index], gain, pan, voice, length)

    def air(self, low, high, gain, period):
        # Asynchronous swells on the two sides keep the landscape moving.
        length = round(period * RATE)
        count = int(np.ceil(self.frames / length))
        for j in range(count):
            t = clock(period * 1.8)
            sound = wind(self.rng, t, low, high)
            sound *= envelope(t, period * .8, period)
            when = self.frames * j / count + length * self.rng.uniform(-.2, .2)
            lay(self.bus[j % 2], sound, round(when), gain)
            lay(self.bus[1 - j % 2], sound, round(when) + 917, gain * .32)

    def drums(self, bar, pattern, level):
        for offset, f, gain in pattern:
            duration = .92 if f < 74 else .47
            body = drum(f, duration)
            t = clock(.23)
            skin = wind(self.rng, t, 150, 3900) * envelope(t, .002, .226)
            body[:len(skin)] += .28 * skin * np.exp(-27 * t)
            self.place(4 * bar + offset, body, level * gain)

    def master(self, seconds, wetness):
        # Crossfeed before the two distinct hall responses.
        for channel in range(2):
            dry = self.bus[channel]
            tail = room(self.rng, dry + .18 * self.bus[1 - channel], seconds)
            dry += tail * (wetness * dry.std() / tail.std())
            dry -= np.mean(dry)
        return self.bus.T


def title():
    s = Score(704, 60, "d B F/A C g d/F B A d B/D F C/E g d/A A As")
    s.air(145, 1740, .029, 6.2)
    s.play(.08, 50, .26, .35, "bell", 8)
    s.play(31.98, 62, .156, -.37, "bell", 6)
    for i, c in enumerate(s.chords):
        b = 4 * i
        s.pad(i, .1 if i < 8 else .136)
        if 3 <= i < 15:
            s.pad(i, .13 if i < 8 else .158, "choir")
        s.play(b, c[0], .63, -.07, beats=4)
        s.play(b + .66, c[1] + 12, .27, -.31, beats=2.8)
        if i not in (3, 7, 15):
            s.play(b + 1.33, c[3] + 12, .256, .36, beats=2.6)
            s.play(b + 2, c[2] + 12, .29, -.15, beats=2)
        if i % 4 == 2:
            s.play(b + 3.33, c[4] + 12, .26, .42, beats=1.6)

    s.line(0, [
        [(1, 69, 1), (2, 74, 1.5), (3.5, 77, 1)],
        [(0, 76, 1), (1, 74, 2), (3, 69, .7)],
        [(0, 72, 2.6), (2.5, 69, .8), (3.25, 65, .75)],
        [(0, 67, 3), (3.5, 64, 1)],
        [(0, 70, 1.5), (1.5, 69, .5), (2, 67, 2)],
        [(0, 65, 1), (1, 69, 1), (2, 74, 1.8)],
        [(0, 72, 1.5), (1.5, 70, 1), (2.5, 69, .5), (3, 65, 1)],
        [(0, 64, 2), (2, 61, 1), (3, 64, 1)],
        [(0, 69, .85), (1, 74, 1.9), (3, 77, .8)],
        [(0, 81, 2), (2, 77, 1), (3, 76, 1)],
        [(0, 77, 2.5), (2.5, 72, 1), (3.5, 69, .6)],
        [(0, 67, 1.5), (1.5, 72, 2), (3.5, 74, .5)],
        [(0, 70, 2), (2, 67, 1.5)],
        [(0, 65, 2), (2, 64, .5), (2.5, 62, .5), (3, 57, 1)],
        [(0, 61, 1), (1, 64, 1), (2, 69, 2)],
        [(0, 64, 3.5)],
    ], .76, "piano", .09)
    s.line(8, [
        [(0, 62, 3.7)], [(0, 65, 2), (2, 64, 1.7)],
        [(0, 60, 3.8)], [(0, 55, 2), (2, 60, 1.8)],
        [(0, 58, 3.8)], [(0, 57, 3.7)], [(0, 55, 2), (2, 52, 1.66)]
    ], .18, "strings", -.25)
    return s.master(4.5, .59)


def forest():
    s = Score(1797, 80, "d g/B B d/A F C g As d B F A "
              "g d/F C E d g/B B A F/A C/E g As")
    s.air(85, 770, .043, 5.1)
    s.air(1210, 5600, .011, 3.7)
    for i, c in enumerate(s.chords):
        b = 4 * i
        s.pad(i, .105 if i < 12 else .133)
        s.play(b, c[0], .6, -.11, beats=2.6)
        if i not in (7, 15, 23):
            # A swaying 12/8 pulse with a gap at the end of each phrase.
            order = ((1, 3, 4, 5, 3, 4), (1, 2, 3, 4, 2, 5))[i % 2]
            for step, index in enumerate(order):
                high = 12 if i % 4 != 3 else 0
                s.play(b + 2 * step / 3, c[index] + high, .31 - .02 * step,
                       -.32 if step % 2 else .31, "harp", 1.67)
        if 4 <= i < 21:
            s.drums(i, [(0, 61, .82), (2.66, 136, .46)], .28)
        if i in (6, 10, 14, 18, 22):
            s.drums(i, [(1.33, 117, .45), (3.67, 85, .8)], .25)
        if 8 <= i < 16:
            for off, note in ((0, c[1]), (2, c[1]), (2.66, c[2])):
                s.play(b + off, note, .31, -.4, "spiccato", .55)
        if i in (4, 12, 20):
            s.play(b, c[2] + 12, .078, .57, "bell", 5.3)

    s.line(0, [
        [(1.33, 69, .56), (2, 74, .94), (3, 76, .29), (3.33, 77, .6)],
        [(0, 79, 1.87), (2, 77, .6), (2.67, 74, 1.28)],
        [(0, 70, 1.27), (1.33, 69, 1.27), (2.67, 65, .94)],
        [(0, 64, .63), (2/3, 62, 2.4)],
        [(0, 72, 1.93), (2, 69, .61), (2.67, 65, 1.27)],
        [(0, 67, 1.26), (1.33, 64, .94), (2.67, 60, 1.18)],
        [(0, 58, 1.26), (1.33, 62, .61), (2, 67, 1.24)],
        [(0, 64, 2.8)],
    ], .267, "flute", -.12)
    s.line(8, [
        [(0, 62, 1.26), (1.33, 65, .61), (2, 64, 1.2), (3.33, 62, .6)],
        [(0, 57, 1.9), (2, 58, 1.82)],
        [(0, 60, 2.22), (2.67, 57, 1.12)],
        [(0, 55, 1.9), (2, 52, 1.87)],
        [(0, 55, 2.57), (2.67, 58, .96)],
        [(0, 57, 1.27), (1.33, 62, 2.5)],
        [(0, 60, 2.48), (2.67, 55, 1.2)],
        [(0, 58, .61), (2/3, 55, 1.19), (2, 51, 1.66)],
    ], .18, "strings", .26)
    s.line(16, [
        [(0, 74, 2.2), (2.67, 69, 1.2)],
        [(0, 70, .61), (2/3, 74, .61), (1.33, 77, 1.23), (2.67, 79, 1.2)],
        [(0, 81, 1.92), (2, 77, .61), (2.67, 74, .94)],
        [(0, 76, .61), (2/3, 73, 1.19), (2, 69, 1.28)],
        [(0, 65, .61), (2/3, 69, .61), (1.33, 72, 2.27)],
        [(0, 67, 1.92), (2, 64, 1.24)],
        [(0, 62, 1.22), (1.33, 58, 1.22), (2.67, 55, .94)],
        [(0, 57, 2.95)],
    ], .255, "flute", .12)
    return s.master(3.5, .53)


def tide():
    s = Score(871, 64, "g d/F E d B F C As g d/F E d g B F C g/B d/A A As")
    s.air(61, 507, .064, 4.4)
    s.air(440, 4300, .021, 6.9)
    for _ in range(52):
        # Oscillating air bubbles rise in pitch as the ring shrinks.
        t = clock(s.rng.uniform(.065, .19))
        f = s.rng.uniform(450, 1950)
        wave = np.sin(TAU * f * t * (1 + .97 * t))
        wave *= np.exp(-42 * t) * envelope(t, .004, .019)
        s.place(s.rng.uniform(0, 80), wave, .227, s.rng.uniform(-.83, .83))

    for i, c in enumerate(s.chords):
        b = i * 4
        s.pad(i, .189, "choir")
        s.play(b, c[0], .176, 0, "strings", 3.93)
        if i % 4 == 0:
            s.play(b + .05, c[2], .142, -.35, "bell", 7)
        if i in (3, 7, 15, 19):
            s.play(b, c[0], .54)
            continue
        contour = ((1, 2, 4, 3, 4, 5), (2, 4, 5, 4, 3, 1))[i % 2]
        for step, j in enumerate(contour):
            pan = -.55 if step < 3 else .44
            off = step * .5 if i < 8 else step / 3
            s.play(b + off, c[j] + 12, .26, pan, "harp", 2.4)
            s.play(b + off + .75, c[j] + 12, .087, -pan, "harp", 1.6)
        if 8 <= i < 16:
            s.play(b + 2.5, c[0] + 12, .38, .09, beats=2.45)

    s.line(0, [
        [(0, 62, 3.5)], [(0, 57, 1.25), (1.5, 62, 1.4), (3, 65, 1)],
        [(0, 63, 1.98), (2, 62, 1), (3, 58, 1)], [(0, 57, 3)],
        [(0, 53, 1), (1.5, 57, 1), (2.5, 58, 1)],
        [(0, 60, 2.8), (3, 65, .78)], [(0, 64, 2), (2, 60, 1)],
        [(0, 57, 2.64)],
    ], .226, "strings", -.18)
    s.line(8, [
        [(0, 74, 1.5), (1.5, 70, .43), (2, 67, 1.66)],
        [(0, 69, 2), (2, 74, .5), (2.5, 77, .96), (3.5, 76, .47)],
        [(0, 75, 1.9), (2, 74, .93), (3, 70, .93)], [(0, 69, 3.78)],
        [(0, 67, 2), (2, 70, 1.87)], [(0, 74, 2), (2, 77, 1.9)],
        [(0, 79, 1.32), (1.5, 77, .98), (2.5, 72, 1.3)],
        [(0, 76, 2.9), (3, 74, .9)],
        [(0, 70, 1.96), (2, 67, 1.89)],
        [(0, 65, 1.25), (1.5, 69, .49), (2, 62, 1.95)],
        [(0, 61, 1.82), (2, 57, 1.95)], [(0, 64, 2.48)],
    ], .3, "flute", .14)
    return s.master(5.5, .77)


def crown():
    s = Score(194, 90, "d E d A B g As A d B G A "
              "d/F g/B E A g d/F E d B g A As")
    s.air(70, 600, .043, 6.3)
    for i, c in enumerate(s.chords):
        b = i * 4
        s.pad(i, .157 + .017 * (i % 4), "choir")
        s.play(b, c[0], .197, -.02, "strings", 3.8)
        if i < 8 or i >= 16:
            s.drums(i, [(0, 55, 1), (2, 82, .7), (3.5, 96, .37)], .55)
        if i not in (7, 15, 23):
            for off, j in ((0, 0), (.75, 1), (1, 2), (2.5, 1), (3, 3)):
                s.play(b + off, c[j], .35, -.26, "spiccato", .52)
        if 8 <= i < 16:
            s.play(b, c[0], .49)
            for off, j in ((0, 2), (1, 3), (1.5, 4), (3, 5)):
                s.play(b + off, c[j] + 12, .32, .22, beats=1.5)
        if i % 4 == 0:
            s.play(b, 50, .121, -.37, "bell", 8)
        if i % 4 == 3:
            # A chain pulls taut under the vaulted ceiling.
            for j in range(9):
                pitch_hz = s.rng.uniform(940, 1800)
                clank = ring(pitch_hz, s.rng.uniform(.14, .61))
                s.place(b + 2.6 + j / 8, clank, .064, -.49 + .13 * j)

    s.line(0, [
        [(0, 57, .86), (1, 62, 1.83), (3, 65, .94)],
        [(0, 63, 1.7), (2, 62, 1.31), (3.5, 58, .46)],
        [(0, 57, 1.8), (2, 53, 1.83)], [(0, 52, 2.8)],
        [(0, 58, 1.46), (1.5, 62, 1.30), (3, 65, .94)],
        [(0, 67, 1.72), (2, 62, 1.68)],
        [(0, 64, .85), (1, 62, 1.84), (3, 57, .86)], [(0, 61, 2.66)]
    ], .168, "horn", .2)
    s.line(8, [
        [(0, 62, 1.88), (2, 65, 1.82)], [(0, 70, 2.9), (3, 69, .96)],
        [(0, 67, .94), (1, 71, 1.84), (3, 74, .96)], [(0, 73, 2.69)],
        [(0, 74, 2), (2, 77, 1.79)], [(0, 79, 1.55), (2, 74, 1.85)],
        [(0, 75, .8), (1, 74, 1.86), (3, 70, .91)], [(0, 69, 3.2)],
    ], .155, "strings", -.29)
    s.line(16, [
        [(0, 67, 1.84), (2, 62, 1.87)], [(0, 65, .94), (1, 62, 2.82)],
        [(0, 63, 1.31), (1.5, 58, 1.3), (3, 55, .86)], [(0, 57, 3.2)],
        [(0, 53, 1.89), (2, 58, 1.78)], [(0, 55, 2), (2, 50, 1.9)],
        [(0, 49, 1.78), (2, 52, 1.13), (3.5, 55, .38)], [(0, 57, 2.45)],
    ], .16, "horn", .25)
    return s.master(5.1, .49)


def boss():
    s = Score(554, 120, "d d E A d B g A B C d d/F E B A A "
              "g d/F B C g E A As d B F/A C g d/A A A")
    for i, c in enumerate(s.chords):
        b = 4 * i
        # Let the drums fall away for the answer to the brass theme.
        if 16 <= i < 20:
            s.pad(i, .183, "strings")
            s.play(b, c[0], .72)
            pulse = (0, 2)
        else:
            s.pad(i, .163, "strings" if i < 8 else "choir")
            s.drums(i, [(0, 56, 1.1), (1.5, 84, .85), (3, 62, .94)], .92)
            # Broken metallic offbeats at the crest of each attack.
            for step in (1, 2.5) if i % 2 else (1.5, 3.5):
                t = clock(.22)
                strike = wind(s.rng, t, 2400, 12000)
                strike *= np.exp(-19 * t) * envelope(t, .001, .08)
                s.place(b + step, strike, .161, .53 if i % 2 else -.53)
            pulse = (0, .5, 1.5, 2, 2.5, 3)
            if i % 2:
                s.drums(i, [(1, 115, .66), (3.5, 115, .78)], .74)
            if i % 4 == 3:
                s.drums(i, [(2.25, 171, .6), (2.5, 123, .68),
                            (3.25, 180, .76), (3.75, 96, .92)], .58)
        for off, j in zip(pulse, (0, 1, 0, 1, 2, 1)):
            s.play(b + off, c[j], .55, -.24, "spiccato", .56)
            s.play(b + off, c[j] + 12, .29, .29, "spiccato", .48)
        if 8 <= i < 16 or 20 <= i < 32:
            for j in range(8):
                note = c[(4, 2, 3, 2)[j % 4]]
                s.play(b + j / 2, note + 12, .213, -.45, "spiccato", .43)
        if i % 8 == 0:
            s.play(b, 50, .158, -.32, "bell", 6)
        if i in (7, 15, 23, 31):
            t = clock(.94)
            surge = wind(s.rng, t, 400, 6700) * envelope(t, .86, .08)
            s.place(b + 2.26, surge, .119, .3)

    call = [
        [(0, 57, 1.2), (1.5, 62, 1.17), (3, 65, .92)],
        [(0, 64, .86), (1, 62, 1.71)], [(0, 63, 1.4), (1.5, 58, 2.24)],
        [(0, 57, 2.74), (3, 61, .89)], [(0, 62, 2.72), (3, 65, .94)],
        [(0, 70, 1.84), (2, 69, 1.74)], [(0, 67, 1.44), (1.5, 62, 2.14)],
        [(0, 61, 1.25), (1.5, 57, 1.88)],
    ]
    s.line(0, call, .218, "horn", .1)
    s.line(8, [
        [(0, 65, 2.7), (3, 62, .95)], [(0, 64, 1.23), (1.5, 67, 2.17)],
        [(0, 69, 2.79), (3, 74, .96)], [(0, 77, 1.82), (2, 76, 1.85)],
        [(0, 75, 2.69), (3, 74, .98)], [(0, 70, 1.35), (1.5, 65, 1.4)],
        [(0, 64, 1.31), (1.5, 61, 1.37), (3, 57, .8)], [(0, 52, 2.64)],
    ], .262, "strings", .28)
    s.line(16, [
        [(0, 62, 1.4), (1.5, 67, 1.93)], [(0, 65, 2.18), (2.5, 62, 1.28)],
        [(0, 58, 1.46), (1.5, 62, 1.87)], [(0, 60, 3.46)],
        [(0, 55, .83), (1, 58, .83), (2, 62, 1.8)],
        [(0, 63, 2.78), (3, 67, .96)], [(0, 69, 1.31), (1.5, 64, 1.3)],
        [(0, 62, 1.19), (1.5, 57, 1.23), (3, 52, .84)],
    ], .213, "choir", .2)
    s.line(24, [
        call[0], [(0, 70, 1.21), (1.5, 69, 1.31), (3, 65, .94)],
        [(0, 72, 2.65), (3, 69, .94)], [(0, 67, 1.41), (1.5, 64, 2.13)],
        [(0, 62, 1.34), (1.5, 58, 1.25), (3, 55, .83)],
        [(0, 57, 1.21), (1.5, 62, 1.42), (3, 65, .96)],
        [(0, 64, 1.27), (1.5, 61, 1.19), (3, 57, .95)],
        [(0, 55, .86), (1, 52, .9), (2, 49, 1.2)],
    ], .238, "horn", .17)
    return s.master(3.1, .408)


def ending():
    s = Score(1439, 54, "d d/F B F g d/F C As B C G D")
    s.air(200, 2170, .016, 7.5)
    for i, c in enumerate(s.chords):
        b = 4 * i
        if i == 0:
            s.play(.15, c[0], .061, .05, "strings", 3.87)
            continue
        level = .052 if i == 1 else .138
        s.pad(i, level, "strings" if i < 6 else "choir")
        if i in (4, 6, 8, 10):
            s.play(b + .15, c[4] + 12, .075, .45, "bell", 5)
        if i >= 2:
            s.play(b, c[0], .45, -.11, beats=4)
            for j in (2, 3, 4):
                s.play(b + j * .46, c[j] + 12, .19, -.23, "piano", 2.67)
    s.line(1, [
        [(2, 69, 1), (3, 74, 1)],
        [(0, 77, 1.29), (1.5, 76, .9), (2.5, 74, 1.3)],
        [(0, 72, 2), (2, 69, 1.87)], [(0, 67, 1), (1, 70, 1), (2, 74, 1.78)],
        [(0, 69, 2), (2, 65, 1.79)], [(0, 64, 1), (1, 67, 1), (2, 72, 1.93)],
        [(0, 69, 2.39), (2.5, 74, 1.33)], [(0, 77, 2), (2, 81, 1.89)],
        [(0, 79, 1.84), (2, 76, 1.78)],
        [(0, 74, .96), (1, 71, 1), (2, 67, 1.87)],
        [(0, 66, .66), (2/3, 69, .68), (1.33, 74, 2.5)]
    ], .615, "piano", .14)
    x = s.master(5.3, .735)
    # Give the final toll the first measure, then let the chamber breathe out.
    t = clock(s.frames / RATE)
    x *= (.19 + .81 * envelope(t, 9, 4))[:, None]
    return x


def score(name):
    return {
        "title": title, "forest": forest, "tide": tide,
        "crown": crown, "boss": boss, "ending": ending,
    }[name]()
