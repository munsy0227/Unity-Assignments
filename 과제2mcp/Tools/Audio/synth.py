"""Original instrument models and dry effects for Bell of the Fallen."""

import numpy as np

RATE = 48000
TAU = np.float32(2 * np.pi)


def clock(seconds):
    return np.arange(round(seconds * RATE), dtype=np.float32) / RATE


def pitch(midi):
    return 440 * 2 ** ((midi - 69) / 12)


def ease(x):
    u = np.clip(x, 0, 1)
    return u * u * (3 - 2 * u)


def envelope(t, attack, release):
    return ease(t / attack) * ease((t[-1] - t) / release)


def mix(*parts):
    """Lay out (start time, amplitude, mono samples) tuples."""
    n = max(round(at * RATE) + len(x) for at, _, x in parts)
    out = np.zeros(n, np.float32)
    for at, gain, x in parts:
        begin = round(at * RATE)
        out[begin:begin + len(x)] += gain * x
    return out


def wind(rng, t, low, high):
    """A noise band with soft edges. Its RMS is independent of bandwidth."""
    n = 1 << (len(t) - 1).bit_length()
    spectrum = np.fft.rfft(rng.standard_normal(n, dtype=np.float32))
    f = np.arange(len(spectrum), dtype=np.float32) * (RATE / n)
    spectrum *= ease((f - low * .5) / low) * ease((1.5 * high - f) / high)
    signal = np.fft.irfft(spectrum)[:len(t)]
    return signal / max(signal.std(), 1e-6)


def room(rng, signal, seconds):
    """Fold a diffuse hall tail around the playback seam for looped music."""
    t = clock(seconds)
    ir = (wind(rng, t, 160, 6500) * np.exp(-11 * t / seconds)
          + wind(rng, t, 80, 1800) * np.exp(-7.5 * t / seconds))
    ir *= ease((t - .017) / .02)
    ir /= np.linalg.norm(ir)
    # Avoid large prime-factor transforms for short effects.
    n = 1 << (len(signal) + len(t) - 1).bit_length()
    spectrum = np.fft.rfft(signal, n)
    spectrum *= np.fft.rfft(ir, n)
    wet = np.fft.irfft(spectrum)
    frames = len(signal)
    wet[:len(t)] += wet[frames:frames + len(t)]
    return wet[:frames]


def bell(f, duration, weight=1.0):
    """Bronze modes: hum, prime, tierce, quint, nominal and upper partials."""
    t = clock(duration)
    y = np.zeros_like(t)
    modes = ((.501, .37, 5), (1, .69, 5), (1.192, .45, 6),
             (1.486, .22, 7), (2.003, .78, 7), (2.57, .23, 17),
             (3.014, .32, 9), (3.69, .31, 14), (4.174, .42, 21),
             (5.392, .25, 32), (6.315, .27, 34), (8.86, .19, 45),
             (9.45, .18, 41), (11.62, .18, 69), (13.71, .21, 113),
             (17.21, .25, 142), (19.76, .22, 188), (23.77, .16, 225))
    for ratio, gain, decay in modes:
        phase = TAU * f * ratio * t
        # Slightly split modes make the beating of a real uneven casting.
        detune = .48 + .00132 * f * ratio
        pair = np.sin(phase) + .63 * np.sin(phase + TAU * detune * t + ratio)
        y += gain * pair * np.exp(-decay * t / duration)
    return y * envelope(t, .001 * weight, .06 * duration)


def ring(f, seconds, bite=1.0):
    """A bright small metal resonator for buckles and blade impacts."""
    t = clock(seconds)
    partials = (1, 1.43, 1.527, 2.18, 2.71, 3.91, 4.49)
    y = sum(np.sin(TAU * t * f * ratio) * np.exp(-(5 + i * 1.2) * t / seconds)
            * (1 if i == 0 else bite / (1 + i * .45))
            for i, ratio in enumerate(partials))
    return envelope(t, .0008, .008) * y


def sweep(low, high, seconds, attack=.01):
    t = clock(seconds)
    phase = low * t + .5 * (high - low) * t * t / seconds
    return np.sin(TAU * phase) * envelope(t, attack, seconds - attack)


def drum(f, seconds):
    t = clock(seconds)
    phase = TAU * f * (t + .044 * (1 - np.exp(-66 * t)))
    y = np.sin(phase) + .37 * np.sin(1.57 * phase)
    y += .12 * np.sin(2.63 * phase) * np.exp(-17 * t)
    return np.tanh(y * 1.4) * envelope(t, .001, .04) * np.exp(-6 * t / seconds)


def piano(rng, note, seconds, plucked=False):
    f = pitch(note)
    t = clock(seconds)
    y = np.zeros_like(t)
    # Inharmonic strings, beating unisons and a hammer or finger transient.
    stiffness = .000065 * (1 + (f / 740) ** 2)
    brightness = .31 if plucked else .17
    partials = (1, .56, .29, .22, .12, .06, .075, .04, .02, .04, .018, .016)
    for i, level in enumerate(partials, 1):
        phase = TAU * f * i * np.sqrt(1 + i * i * stiffness) * t
        mode = np.sin(phase + i / 4)
        if not plucked and i <= 5:
            mode *= .71 + .29 * np.cos(TAU * .0016 * f * i * t)
        decay = (1.29 if plucked else .55) + f / 870 + brightness * i
        y += level * mode * (.57 * np.exp(-5 * decay * t)
                             + .43 * np.exp(-decay * t))
    strike = t[:int(.072 * RATE)]
    transient = wind(rng, strike, 135, 4900)
    y[:len(strike)] += .12 * transient * np.exp(-95 * strike)
    return y * envelope(t, .0016 if plucked else .004, .25)


def ensemble(rng, note, duration, voice="strings"):
    f = pitch(note)
    attack, release = {
        "strings": (.34, .74), "choir": (.63, .94),
        "flute": (.12, .35), "spiccato": (.017, .16), "horn": (.123, .38)
    }[voice]
    attack = min(duration * .37, attack)
    t = clock(duration + release)
    y = np.zeros_like(t)
    # Detuned players with independent bowed or sung attacks and vibrato.
    for cents in (-6, 0, 6) if voice != "flute" else (0,):
        start = rng.uniform(.0, TAU)
        vibrato = rng.uniform(4.5, 5.5)
        tuning = 2 ** ((cents + rng.uniform(-1.6, 1.6)) / 1200)
        phase = TAU * f * tuning * t + start
        phase += .00059 * f * np.sin(TAU * vibrato * t + start) * ease(t / .21)
        if voice == "horn":
            phase += .008 * f * np.exp(-21 * t)
        for harmonic in range(1, 23):
            hz = f * harmonic
            if voice == "choir":
                # Broad vowel formants common to all the voices.
                level = (.41 + 1.4 * np.exp(-((hz - 478) / 132) ** 2)
                         + 1.03 * np.exp(-((hz - 899) / 148) ** 2)
                         + .87 * np.exp(-((hz - 2650) / 350) ** 2))
            elif voice == "flute":
                level = .24 ** (harmonic - 1)
            elif voice == "horn":
                level = .66 + 1.28 * np.exp(-((hz - 656) / 428) ** 2)
            else:
                level = .76 + .42 * np.sin(harmonic * .8) ** 2
                level += .72 * np.exp(-((hz - 2430) / 950) ** 2)
            level *= np.exp(-hz / 3710) / harmonic
            y += level * np.sin(harmonic * phase + .3 * harmonic ** 2)
    y *= envelope(t, attack, release)
    if voice == "spiccato":
        y *= np.exp(-2.6 * t / duration)
    else:
        y *= .91 + .09 * np.sin(TAU * rng.uniform(.31, .86) * t)
    if voice == "flute":
        air = wind(rng, t, 740, 4400)
        y += .035 * envelope(t, .05, release) * air
    return y


def effects(rng):
    """One-shot cues. All impacts, cloth, water and metal are synthetic."""
    def grit(seconds, low, high, attack=.002):
        t = clock(seconds)
        tone = wind(rng, t, low, high)
        return tone * envelope(t, attack, seconds - attack)

    def chime(f, seconds):
        t = clock(seconds)
        y = np.sin(TAU * t * f) + .28 * np.sin(TAU * t * f * 2.002)
        y += .19 * np.sin(TAU * t * f * 3.984) * np.exp(-11 * t)
        return y * envelope(t, .006, .04) * np.exp(-5 * t / seconds)

    def rubble(count, length):
        return mix(*[
            (rng.uniform(0, length), rng.uniform(.13, .8),
             grit(rng.uniform(.012, .12), 180, rng.uniform(500, 5300)))
            for _ in range(count)
        ])

    def swish(size):
        return mix((0, .56, grit(.24 * size, 130, 2300, .073 * size)),
                   (.016, .43, grit(.17 * size, 900, 6500, .068 * size)),
                   (.025, .24, sweep(610 / size, 59, .17 * size, .062 * size)),
                   (.049, .7, grit(.2 * size, 55, 520, .03 * size)))

    return {
        "move": mix((0, .3, grit(.032, 350, 2700)), (0, .8, chime(880, .16))),
        "select": mix((0, .56, chime(587.33, .4)),
                      (.061, .7, chime(880, .52))),
        "step": mix((0, .65, drum(107, .083)),
                    (.006, .44, grit(.066, 220, 1000)),
                    (.03, .22, grit(.083, 920, 5000)),
                    (.03, .15, ring(1570, .095)), (.06, .24, drum(138, .068)),
                    (.05, .22, rubble(4, .064))),
        "jump": mix((0, .64, drum(124, .145)),
                    (.004, .24, grit(.107, 390, 3100)),
                    (.03, .21, ring(1230, .19)), (.075, .45, swish(.82))),
        "doublejump": mix((0, 1, swish(.77)), (.01, .27, sweep(317, 935, .19)),
                          (.064, .46, chime(587, .42)),
                          (.11, .48, chime(880, .6))),
        "land": mix((0, 1, drum(88, .32)), (0, .32, grit(.115, 200, 2200)),
                    (.018, .5, drum(131, .17)), (.026, .34, rubble(9, .12)),
                    (.07, .09, ring(1240, .24))),
        "dash": mix((0, .85, swish(1.4)), (.048, .74, grit(.33, 65, 360, .05)),
                    (.09, .28, sweep(294, 71, .26))),
        "swing": mix((0, .95, swish(.88)), (.047, .16, ring(1620, .29))),
        "swing2": mix((0, .9, swish(1.18)), (.059, .3, ring(1130, .43)),
                      (.077, .46, drum(114, .21))),
        "hit": mix((0, .53, grit(.03, 900, 8700)), (0, 1, drum(123, .21)),
                   (.005, .46, grit(.128, 140, 1180)),
                   (.006, .53, ring(943, .35)),
                   (.014, .2, ring(1505, .21))),
        "hurt": mix((0, 1.2, drum(78, .47)), (0, .4, grit(.19, 300, 1700)),
                    (0, .37, ring(463, .58)), (.02, .27, ring(492, .41)),
                    (.068, .33, sweep(232, 88, .32))),
        "death": mix((0, 1, drum(57, .85)), (.05, .26, grit(.68, 100, 620)),
                     (.13, .53, bell(146.83, 2.7)),
                     (.12, .31, sweep(212, 65, 1.2))),
        "kill": mix((0, .8, drum(75, .34)), (0, .34, grit(.19, 210, 1800)),
                    (.02, .25, rubble(12, .18)), (.025, .23, ring(987, .24)),
                    (.018, .12, grit(.34, 700, 2900, .19))),
        "soul": mix((0, .22, grit(.18, 1200, 5900, .071)),
                    (0, .33, sweep(440, 870, .14)), (.07, .7, chime(880, .42)),
                    (.12, .32, chime(1174.66, .41))),
        "heal": mix((0, .19, grit(.74, 400, 4400, .26)),
                    (0, .32, sweep(220, 440, .36, .18)),
                    *[(i * .068, .51, chime(pitch(note), .97))
                      for i, note in enumerate((57, 62, 65, 69, 74))]),
        "bell": mix((0, .24, grit(.047, 180, 3700)),
                    (0, 1, bell(293.66, 3.5))),
        "warn": mix((0, .21, grit(.56, 170, 1800, .45)),
                    (0, .6, ring(590, .57)), (.025, .32, ring(622, .56)),
                    (.05, .37, ring(304, .53)), (.05, .41, drum(83, .33))),
        "slam": mix((0, .46, grit(.075, 270, 6300)),
                    (.002, 1.7, drum(53, .89)),
                    (.032, .54, grit(.35, 75, 530)),
                    (.037, .36, rubble(24, .35)),
                    (.09, .47, drum(75, .53))),
        "wave": mix((0, .64, grit(.82, 96, 1100, .13)),
                    (.02, .29, grit(.96, 950, 6200, .21)),
                    (.04, .79, grit(.87, 37, 290, .08)),
                    (.015, .38, sweep(174, 39, .79))),
        "shot": mix((0, .34, grit(.044, 770, 6800)),
                    (.009, .72, sweep(503, 214, .16)),
                    (.013, .34, ring(641, .21)), (.013, .8, swish(.49))),
        "rock": mix((0, 1, drum(82, .38)), (.01, .42, grit(.18, 140, 1330)),
                    (.039, .5, rubble(21, .285)), (.108, .64, drum(113, .27))),
        "bossdeath": mix((0, 1.1, drum(48, 1.6)), (0, .39, rubble(39, .44)),
                         (.045, .3, grit(1.9, 130, 2700, .2)),
                         (.032, .4, sweep(274, 53, .91)),
                         (.09, .55, bell(220, 2.9)),
                         (.35, .33, bell(293.66, 2.8))),
        "finalbell": mix((0, .18, drum(96, .65)),
                         (0, .19, grit(.09, 100, 2100)),
                         (.004, 1, bell(146.83, 10.3, 2.2)),
                         (.018, .2, bell(293.66, 3.2, .7))),
    }
