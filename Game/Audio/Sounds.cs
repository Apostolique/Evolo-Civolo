using System;
using Microsoft.Xna.Framework.Audio;

namespace GameProject {
    /// <summary>Every sound is made from scratch when the game loads.</summary>
    public class Sounds {
        public Sounds() {
            _tick = Make(0.07f, t => Sine(620, t) * MathF.Exp(-60 * t) * 0.6f);
            _thud = Make(0.35f, t => Sine(110 - 120 * t, t) * MathF.Exp(-12 * t) + _low.Next(0.15f) * MathF.Exp(-25 * t) * 0.8f);
            _nope = Make(0.28f, t => Square(t < 0.12f ? 196 : 147, t) * 0.22f * MathF.Exp(-6 * (t % 0.12f)) * Fade(t, 0.28f));
            _pop = Make(0.16f, t => Sweep(300, 900, t, 0.16f) * MathF.Exp(-14 * t) * 0.6f);
            _boom = Make(1.5f, t => _low.Next(0.035f + 0.05f * MathF.Exp(-4 * t)) * 2.6f * MathF.Exp(-2.2f * t) + Sine(58 - 14 * t, t) * MathF.Exp(-2.6f * t) * 0.8f);
            _splash = Make(0.8f, t => _low.Next(0.5f - 0.45f * MathF.Min(1, t * 1.6f)) * MathF.Exp(-5 * t) * 1.1f + Sweep(500, 140, t, 0.3f) * MathF.Exp(-14 * t) * 0.5f);
            _rain = Make(0.9f, t => (_low.Next(0.55f) - _low2.Next(0.12f)) * 0.55f * MathF.Min(1, t * 8) * Fade(t, 0.9f));
            _zap = Make(0.7f, t => (Square(70 + 1400 * MathF.Exp(-22 * t), t) * 0.35f + _low.Next(0.7f)) * MathF.Exp(-9 * t) + _low2.Next(0.05f) * 1.8f * MathF.Exp(-4 * t));
            _shine = Make(1f, t => (Sine(523.25f, t) + Sine(659.25f, t) + Sine(783.99f, t)) * 0.2f * MathF.Min(1, t * 6) * Fade(t, 1f));
            _whoosh = Make(0.6f, t => _low.Next(0.05f + 0.3f * MathF.Sin(MathF.PI * t / 0.6f)) * MathF.Sin(MathF.PI * t / 0.6f) * 1.1f);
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
        public void Nope() => Play(_nope, 0.5f, 0.03f);
        public void Pop() => Play(_pop, 0.45f, 0.15f);
        public void Boom() => Play(_boom, 1f, 0.05f);
        public void Splash() => Play(_splash, 0.8f, 0.08f);
        public void Rain() => Play(_rain, 0.7f, 0.08f);
        public void Zap() => Play(_zap, 0.8f, 0.05f);
        public void Shine() => Play(_shine, 0.7f, 0f);
        public void Whoosh() => Play(_whoosh, 0.8f, 0.08f);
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

        private readonly Noise _low = new(1);
        private readonly Noise _low2 = new(2);
        private readonly SoundEffect _tick, _thud, _nope, _pop, _boom, _splash, _rain, _zap, _shine, _whoosh, _chime, _lost, _won;
    }
}
