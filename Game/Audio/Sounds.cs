using System;
using Microsoft.Xna.Framework.Audio;

namespace GameProject {
    /// <summary>Every sound is made from scratch when the game loads.</summary>
    public class Sounds {
        public Sounds() {
            _tick = Make(0.07f, t => Sine(620, t) * MathF.Exp(-60 * t) * 0.6f);
            _thud = Make(0.35f, t => Sine(110 - 120 * t, t) * MathF.Exp(-12 * t) + _low.Next(0.15f) * MathF.Exp(-25 * t) * 0.8f);
            _pop = Make(0.16f, t => Sweep(300, 900, t, 0.16f) * MathF.Exp(-14 * t) * 0.6f);
            _boing = Make(0.45f, t => MathF.Sin(MathF.Tau * (210 * t + 380 * t * t) + 3f * MathF.Sin(MathF.Tau * 13 * t)) * MathF.Exp(-6 * t) * 0.6f);
            _sizzle = Make(0.9f, t => (_low.Next(0.8f) - _low2.Next(0.3f)) * 0.6f * MathF.Min(1, t * 20) * MathF.Exp(-3.5f * t) * Fade(t, 0.9f));
            _buzz = Make(0.18f, t => (Square(95, t) * 0.25f + _low.Next(0.6f) * 0.4f) * Fade(t, 0.18f));
            _roar = Make(1f, t => (Square(74 + 26 * MathF.Sin(MathF.PI * t), t) * 0.3f + _low.Next(0.2f) * 1.3f) * (0.7f + 0.3f * Sine(27, t)) * MathF.Min(1, t * 14) * Fade(t, 1f));
            _quack = Make(0.16f, t => (Square(310 - 500 * t, t) * 0.2f + Sine(930 - 1500 * t, t) * 0.2f) * MathF.Min(1, t * 60) * Fade(t, 0.16f));
            _boom = Make(1.5f, t => _low.Next(0.035f + 0.05f * MathF.Exp(-4 * t)) * 2.6f * MathF.Exp(-2.2f * t) + Sine(58 - 14 * t, t) * MathF.Exp(-2.6f * t) * 0.8f);
            _splash = Make(0.8f, t => _low.Next(0.5f - 0.45f * MathF.Min(1, t * 1.6f)) * MathF.Exp(-5 * t) * 1.1f + Sweep(500, 140, t, 0.3f) * MathF.Exp(-14 * t) * 0.5f);
            _rain = Make(0.9f, t => (_low.Next(0.55f) - _low2.Next(0.12f)) * 0.55f * MathF.Min(1, t * 8) * Fade(t, 0.9f));
            _zap = Make(0.7f, t => (Square(70 + 1400 * MathF.Exp(-22 * t), t) * 0.35f + _low.Next(0.7f)) * MathF.Exp(-9 * t) + _low2.Next(0.05f) * 1.8f * MathF.Exp(-4 * t));
            _shine = Make(1f, t => (Sine(523.25f, t) + Sine(659.25f, t) + Sine(783.99f, t)) * 0.2f * MathF.Min(1, t * 6) * Fade(t, 1f));
            _whoosh = Make(0.6f, t => _low.Next(0.05f + 0.3f * MathF.Sin(MathF.PI * t / 0.6f)) * MathF.Sin(MathF.PI * t / 0.6f) * 1.1f);
            _bong = Make(1.8f, t => (Bell(196f, t * 0.6f) + 0.5f * Bell(293.66f, t * 0.6f)) * 0.6f * Fade(t, 1.8f));
            _meow = Make(0.5f, t => {
                float hz = 430 + 330 * MathF.Sin(MathF.PI * MathF.Min(1f, t / 0.5f));
                return (Sine(hz, t) * 0.3f + Sine(hz * 2, t) * 0.16f + Sine(hz * 3, t) * 0.08f) * MathF.Min(1, t * 14) * Fade(t, 0.5f);
            });
            _shriek = Make(0.6f, t => MathF.Sin(MathF.Tau * (820 * t + 240 * t * t) + 5f * MathF.Sin(MathF.Tau * 9 * t)) * 0.4f * MathF.Min(1, t * 25) * Fade(t, 0.6f));
            _boo = Make(1f, t => (Sine(230 - 50 * t, t) + 0.5f * Sine(460 - 100 * t, t)) * (0.7f + 0.3f * Sine(7, t)) * 0.45f * MathF.Min(1, t * 9) * Fade(t, 1f));
            _creak = Make(0.45f, t => Square(48 + 70 * t + 9 * Sine(5, t), t) * _low.Next(0.5f) * 0.9f * MathF.Min(1, t * 12) * Fade(t, 0.45f));
            _wave = Make(1.2f, t => _low.Next(0.04f + 0.14f * MathF.Sin(MathF.PI * t / 1.2f)) * MathF.Sin(MathF.PI * t / 1.2f) * 1.5f);
            _lurk = Make(1.1f, t => {
                float at = t % 0.55f, hz = at < 0.24f ? 65.4f : 69.3f;
                return (Square(hz, t) * 0.25f + Sine(hz * 2, t) * 0.5f) * MathF.Min(1, at % 0.24f * 30) * MathF.Exp(-5 * (at % 0.24f)) * Fade(t, 1.1f);
            });
            _horn = Make(1.1f, t => ((Square(155.6f, t) + Square(196f, t)) * 0.1f + Sine(155.6f, t) * 0.3f) * MathF.Min(1, t * 12) * Fade(t, 1.1f));
            _crack = Make(0.3f, t => (_low.Next(0.9f) * (t % 0.09f < 0.02f ? 1.6f : 0.1f)) * MathF.Exp(-5 * t));
            _cluck = Make(0.4f, t => {
                float at = t < 0.13f ? t : t - 0.13f, hz = t < 0.13f ? 520 : 640 + 500 * at;
                return (Square(hz, at) * 0.14f + Sine(hz, at) * 0.3f) * MathF.Min(1, at * 80) * MathF.Exp((t < 0.13f ? -22 : -9) * at) * Fade(t, 0.4f);
            });
            _ribbit = Make(0.42f, t => {
                float at = t < 0.17f ? t : t - 0.17f;
                return Square(150 + 420 * at, at) * (0.5f + 0.5f * Square(38, at)) * 0.34f * MathF.Min(1, at * 40) * MathF.Exp(-7 * at) * Fade(t, 0.42f);
            });
            _beep = Make(0.36f, t => Square(t < 0.1f ? 880 : t < 0.2f ? 1174.66f : 1567.98f, t) * 0.16f * Fade(t, 0.36f));
            _ding = Make(1.3f, t => (Bell(587.33f, t) + (t > 0.32f ? Bell(466.16f, t - 0.32f) : 0)) * 0.42f);
            _snoreIn = Make(0.9f, t => (Square(46 + 14 * t, t) * 0.3f + _low.Next(0.35f) * 0.9f) * (0.55f + 0.45f * Square(23, t)) * MathF.Min(1, t * 5) * Fade(t, 0.9f));
            _snoreOut = Make(0.8f, t => (Sine(520 - 260 * t, t) * 0.22f + _low.Next(0.2f) * 0.7f) * MathF.Min(1, t * 10) * Fade(t, 0.8f));
            _moo = Make(1.1f, t => {
                float hz = 128 + 46 * MathF.Sin(MathF.PI * MathF.Min(1f, t / 0.9f));
                return (Sine(hz, t) * 0.35f + Sine(hz * 2, t) * 0.25f + Sine(hz * 3, t) * 0.16f + Square(hz, t) * 0.05f) * MathF.Min(1, t * 9) * Fade(t, 1.1f);
            });
            _bleat = Make(0.7f, t => (Square(330, t) * 0.14f + Sine(330, t) * 0.3f + Sine(660, t) * 0.14f) * (0.6f + 0.4f * Sine(11, t)) * MathF.Min(1, t * 18) * Fade(t, 0.7f));
            _tune = Make(1.9f, t => {
                float s = 0;
                for (int i = 0; i < _lullaby.Length; i++) {
                    float at = t - i * 0.22f;
                    if (at > 0f && at < 0.3f) s += (Square(392f * MathF.Pow(2, _lullaby[i] / 12f), at) * 0.12f + Sine(392f * MathF.Pow(2, _lullaby[i] / 12f), at) * 0.3f) * MathF.Min(1, at * 40) * Fade(at, 0.3f);
                }
                return s;
            });
            _tada = Make(1.3f, t => (Bell(523.25f, t) + (t > 0.12f ? Bell(659.25f, t - 0.12f) + Bell(783.99f, t - 0.12f) + Bell(1046.5f, t - 0.12f) : 0)) * 0.3f);
            _chime = Make(1.1f, t => Bell(523.25f, t) * 0.5f);
            _lost = Make(1.6f, t => (Bell(311.13f, t) + (t > 0.28f ? Bell(261.63f, t - 0.28f) : 0) + (t > 0.62f ? Bell(196f, t - 0.62f) : 0)) * 0.42f);
            _won = Make(3.2f, t => {
                float s = 0;
                for (int i = 0; i < _fanfare.Length; i++) {
                    float at = i * 0.16f;
                    if (t > at) s += Bell(523.25f * MathF.Pow(2, _fanfare[i] / 12f), t - at);
                }
                return s * 0.24f;
            });
        }

        public bool Muted { get; set; }

        public void Tick() => Play(_tick, 0.5f, 0.1f);
        public void Thud(float pitch = 0f) => Play(_thud, 0.8f, 0.05f, pitch);
        public void Pop(float pitch = 0f) => Play(_pop, 0.45f, 0.1f, pitch);
        public void Boing(float pitch = 0f) => Play(_boing, 0.5f, 0.05f, pitch);
        public void Sizzle() => Play(_sizzle, 0.6f, 0.05f);
        public void Buzz(float pitch = 0f) => Play(_buzz, 0.5f, 0.05f, pitch);
        public void Roar() => Play(_roar, 0.9f, 0.05f);
        public void Quack() => Play(_quack, 0.5f, 0.05f);
        public void Boom() => Play(_boom, 1f, 0.05f);
        public void Splash() => Play(_splash, 0.8f, 0.08f);
        public void Rain() => Play(_rain, 0.7f, 0.08f);
        public void Zap() => Play(_zap, 0.8f, 0.05f);
        public void Spark() => Play(_zap, 0.35f, 0.05f, 0.9f);
        public void Shine() => Play(_shine, 0.7f, 0f);
        public void Whoosh() => Play(_whoosh, 0.8f, 0.08f);
        public void Bong() => Play(_bong, 0.8f, 0f);
        public void Meow(float pitch = 0f) => Play(_meow, 0.6f, 0.08f, pitch);
        public void Shriek(float pitch = 0f) => Play(_shriek, 0.45f, 0.05f, pitch);
        public void Boo() => Play(_boo, 0.8f, 0.03f);
        public void Creak() => Play(_creak, 0.6f, 0.08f);
        public void Wave() => Play(_wave, 0.6f, 0.08f);
        /// <summary>Something is in the water.</summary>
        public void Lurk() => Play(_lurk, 0.9f, 0f);
        public void Horn() => Play(_horn, 0.6f, 0.02f);
        public void Crack() => Play(_crack, 0.8f, 0.08f);
        public void Cluck(float pitch = 0f) => Play(_cluck, 0.6f, 0.05f, pitch);
        public void Ribbit(float pitch = 0f) => Play(_ribbit, 0.6f, 0.05f, pitch);
        public void Beep(float pitch = 0f) => Play(_beep, 0.5f, 0.03f, pitch);
        /// <summary>The seat belt sign.</summary>
        public void Ding() => Play(_ding, 0.7f, 0f);
        public void SnoreIn() => Play(_snoreIn, 0.6f, 0.06f);
        public void SnoreOut() => Play(_snoreOut, 0.5f, 0.06f);
        public void Moo(float pitch = 0f) => Play(_moo, 0.7f, 0.05f, pitch);
        public void Bleat(float pitch = 0f) => Play(_bleat, 0.6f, 0.06f, pitch);
        /// <summary>A lullaby on a harmonica.</summary>
        public void Tune() => Play(_tune, 0.7f, 0f);
        public void Tada() => Play(_tada, 0.8f, 0f);
        public void Lost() => Play(_lost, 0.7f, 0f);
        public void Won() => Play(_won, 0.9f, 0f);
        /// <summary>One note per age, so a run that lasts climbs up the scale.</summary>
        public void Chime(int age) {
            int note = age % (_scale.Length * 2);
            if (note >= _scale.Length) note = _scale.Length * 2 - 1 - note;
            Play(_chime, 0.6f, 0f, _scale[note] / 12f);
        }

        private void Play(SoundEffect sound, float volume, float vary, float pitch = 0f) {
            if (Muted) return;
            pitch += (Random.Shared.NextSingle() * 2f - 1f) * vary;
            sound.Play(volume, Math.Clamp(pitch, -1f, 1f), 0f);
        }

        private static SoundEffect Make(float seconds, Func<float, float> wave) {
            int count = (int)(seconds * _rate);
            var bytes = new byte[count * 2];
            for (int i = 0; i < count; i++) {
                float v = MathF.Tanh(wave(i / (float)_rate)) * MathF.Min(1f, i / (_rate * 0.002f));
                // The last few milliseconds go to zero so it doesn't click.
                v *= MathF.Min(1f, (count - i) / 200f);
                short s = (short)(v * 30000f);
                bytes[i * 2] = (byte)s;
                bytes[i * 2 + 1] = (byte)(s >> 8);
            }
            return new SoundEffect(bytes, _rate, AudioChannels.Mono);
        }
        private static float Sine(float hz, float t) => MathF.Sin(MathF.Tau * hz * t);
        private static float Square(float hz, float t) => MathF.Sin(MathF.Tau * hz * t) > 0 ? 1f : -1f;
        private static float Sweep(float from, float to, float t, float length) {
            float k = MathF.Min(t, length);
            return MathF.Sin(MathF.Tau * (from * t + (to - from) * k * k / (2f * length)));
        }
        private static float Bell(float hz, float t) =>
            (Sine(hz, t) + 0.4f * Sine(hz * 2f, t) * MathF.Exp(-4 * t) + 0.25f * Sine(hz * 3.01f, t) * MathF.Exp(-9 * t)) * MathF.Exp(-4.5f * t) * MathF.Min(1f, t * 300f);
        private static float Fade(float t, float length) => MathF.Max(0f, 1f - t / length);

        // Noise that gets duller as the cutoff goes down.
        private class Noise(int seed) {
            public float Next(float cutoff) {
                _value += ((float)_random.NextDouble() * 2f - 1f - _value) * cutoff;
                return _value;
            }
            private readonly Random _random = new(seed);
            private float _value;
        }

        private const int _rate = 22050;
        private static readonly int[] _scale = [-12, -10, -8, -5, -3, 0, 2, 4, 7, 9, 12];
        private static readonly int[] _fanfare = [0, 4, 7, 12, 7, 12, 16, 19, 24];

        private static readonly int[] _lullaby = [4, 4, 7, 4, 4, 7, 12, 11];

        private readonly Noise _low = new(1);
        private readonly Noise _low2 = new(2);
        private readonly SoundEffect _tick, _thud, _pop, _boing, _sizzle, _buzz, _roar, _quack, _boom, _splash, _rain, _zap, _shine, _whoosh, _bong, _meow, _shriek, _boo, _creak, _wave, _lurk, _horn, _crack, _cluck, _ribbit, _beep, _ding, _snoreIn, _snoreOut, _moo, _bleat, _tune, _tada, _chime, _lost, _won;
    }
}
