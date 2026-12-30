using UnityEngine;

namespace RotfReborn.Audio
{
    /// <summary>The AIR client's Song: one looping track with a volume that can glide (GTween's default ease, linear).</summary>
    public sealed class Song
    {
        private readonly GameObject host; private AudioSource source; private AudioClip clip;
        private float volume, from, to, time, duration; private bool pending, stopWhenSilent;
        public bool Loaded => clip != null;
        /// <summary>Set when the file is there or can not be had.</summary>
        public bool Settled { get; private set; }
        public bool Gone { get; private set; }

        public Song(string name, SoundFiles files, GameObject host)
        {
            this.host = host;
            files.Load("music", name, c =>
            {
                Settled = true; if (Gone) { if (c != null) Object.Destroy(c); return; }
                clip = c; if (pending) Begin();
            });
        }

        public void Play(float v) { pending = true; Volume = v; if (Loaded) Begin(); }

        private void Begin()
        {
            if (clip == null) return;
            if (source == null) { source = host.AddComponent<AudioSource>(); source.loop = true; source.playOnAwake = false; }
            source.clip = clip; source.volume = volume; source.Play();
        }

        public float Volume { get => volume; set { volume = from = to = value; duration = 0; stopWhenSilent = false; if (source != null) source.volume = value; } }

        public void FadeTo(float v, float seconds) { from = volume; to = v; time = 0; duration = seconds; stopWhenSilent = false; }

        /// <summary>Fades to silence and lets the track go.</summary>
        public void FadeOut(float seconds) { pending = false; if (source == null) { Stop(); return; } FadeTo(0, seconds); stopWhenSilent = true; }

        public void Stop()
        {
            pending = false; Gone = true;
            if (source != null) { source.Stop(); Object.Destroy(source); source = null; }
            if (clip != null) { Object.Destroy(clip); clip = null; }
        }

        public void Tick(float dt)
        {
            if (duration <= 0) return;
            time += dt; float t = Mathf.Clamp01(time / duration); volume = Mathf.Lerp(from, to, t); if (source != null) source.volume = volume;
            if (t < 1) return;
            duration = 0; if (stopWhenSilent) Stop();
        }
    }
}
