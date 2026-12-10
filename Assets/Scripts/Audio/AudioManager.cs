using UnityEngine;

namespace Jackstone
{
    public enum Sfx
    {
        Toss,
        Grab,
        Bounce,
        Catch,
        Win,
        Fail
    }

    public class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource source;
        [SerializeField] private float volume = 0.55f;

        private AudioClip tossClip;
        private AudioClip grabClip;
        private AudioClip bounceClip;
        private AudioClip catchClip;
        private AudioClip winClip;
        private AudioClip failClip;

        private void Awake()
        {
            if (source == null)
            {
                source = GetComponent<AudioSource>();
            }

            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
            }

            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 1f;

            tossClip = SfxSynth.Tone("sfx_toss", 320f, 720f, 0.16f, 0f, 4f);
            grabClip = SfxSynth.Tone("sfx_grab", 880f, 1320f, 0.09f, 0.05f, 5f);
            bounceClip = SfxSynth.Tone("sfx_bounce", 170f, 90f, 0.13f, 0.25f, 5f);
            catchClip = SfxSynth.Tone("sfx_catch", 480f, 940f, 0.16f, 0f, 4f);
            winClip = SfxSynth.Tone("sfx_win", 660f, 1320f, 0.38f, 0f, 2.4f);
            failClip = SfxSynth.Tone("sfx_fail", 320f, 110f, 0.42f, 0.05f, 2.6f);

            Debug.Log("[Jackstone] Audio clips synthesized");
        }

        public void Play(Sfx sfx, float pitch = 1f)
        {
            AudioClip clip = ClipFor(sfx);

            if (clip == null || source == null)
            {
                return;
            }

            source.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            source.PlayOneShot(clip, volume);
        }

        private AudioClip ClipFor(Sfx sfx)
        {
            switch (sfx)
            {
                case Sfx.Toss: return tossClip;
                case Sfx.Grab: return grabClip;
                case Sfx.Bounce: return bounceClip;
                case Sfx.Catch: return catchClip;
                case Sfx.Win: return winClip;
                case Sfx.Fail: return failClip;
                default: return null;
            }
        }
    }
}
