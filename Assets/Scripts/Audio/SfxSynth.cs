using UnityEngine;

namespace Jackstone
{
    public static class SfxSynth
    {
        private const int SampleRate = 22050;

        public static AudioClip Tone(string name, float startHz, float endHz, float duration, float noise, float decay)
        {
            int samples = Mathf.Max(16, Mathf.CeilToInt(SampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float u = i / (float)samples;
                float hz = Mathf.Lerp(startHz, endHz, u);
                phase += 2f * Mathf.PI * hz / SampleRate;
                float envelope = Mathf.Exp(-decay * u) * (1f - u * 0.15f);
                float sample = Mathf.Sin(phase) * envelope;

                if (noise > 0f)
                {
                    sample += (Random.value * 2f - 1f) * noise * envelope;
                }

                data[i] = Mathf.Clamp(sample * 0.5f, -1f, 1f);
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
