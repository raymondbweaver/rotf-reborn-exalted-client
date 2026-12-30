using System;
using System.Collections.Generic;
using System.Linq;
using RotfReborn.Protocol;
using UnityEngine;

namespace RotfReborn.Audio
{
    /// <summary>The AIR client's sound package: SoundEffectLibrary (effects), Music (one song, or the three realm songs that play in step and cross fade) and SoundIcon.</summary>
    [GameSystem(10)]
    public sealed class AudioSystem : GameSystem, IAudio
    {
        private const float RealmFade = 0.5f; private const int MaxVoices = 32; // Flash has 32 sound channels
        private static readonly string[] realms = { "Realm-1", "Realm-2", "Realm-3" };
        // AssetLoader.load asks for these at the start.
        private static readonly string[] first = { "button_click", "death_screen", "enter_realm", "error", "inventory_move_item", "level_up", "loot_appears", "no_mana", "use_key", "use_potion" };

        private sealed class Effect { public AudioClip Clip; public bool Loading; public readonly List<float> Waiting = new List<float>(); }
        private readonly Dictionary<string, Effect> effects = new Dictionary<string, Effect>();
        private readonly List<AudioSource> voices = new List<AudioSource>(); private readonly List<float> levels = new List<float>();
        private readonly Dictionary<string, Song> realmSongs = new Dictionary<string, Song>();
        private readonly List<Song> fading = new List<Song>();
        private GameObject host; private SoundFiles files; private IOptions options;
        private Song normal; private string normalName, realm, requested; private bool realmsStarted;

        private bool MusicOn => options?.Get("playMusic", false) ?? false;
        private float MusicVolume => options?.Get("musicVolume", 0.5f) ?? 0.5f;
        private bool EffectsOn => options?.Get("playSFX", true) ?? true;

        protected override void Init()
        {
            Ctx.Provide<IAudio>(this);
            files = new SoundFiles(() => Ctx.Get<IAccount>()?.BaseUrl);
            host = new GameObject("Audio"); UnityEngine.Object.DontDestroyOnLoad(host); host.AddComponent<AudioListener>();
            Ctx.Packets.On<PlaySound>(p => { if (Ctx.World.Entities.TryGetValue(p.OwnerId, out var e)) PlayOwn(e, p.SoundId); });
        }

        public override void Start()
        {
            // One listener is enough; the scene's camera may bring its own.
            foreach (var l in UnityEngine.Object.FindObjectsByType<AudioListener>(FindObjectsInactive.Include)) if (l.gameObject != host) l.enabled = false;
            options = Ctx.Get<IOptions>();
            if (options != null) options.Changed += OnOption;
            foreach (string n in first) Load(n);
        }

        // ---- effects
        private Effect Load(string name)
        {
            if (effects.TryGetValue(name, out var e)) return e;
            effects[name] = e = new Effect { Loading = true };
            files.Load("sfx", name, clip => { e.Clip = clip; e.Loading = false; foreach (float v in e.Waiting) Voice(clip, v); e.Waiting.Clear(); });
            return e;
        }

        public void Sfx(string name, float volume = 1, bool weapon = false)
        {
            if (string.IsNullOrEmpty(name) || !(weapon ? options?.Get("playPewPew", true) ?? true : EffectsOn)) return;
            var e = Load(name); if (e.Loading) e.Waiting.Add(volume); else Voice(e.Clip, volume);
        }

        /// <summary>GameObject.playSound: the object XML's &lt;Sound id="n"&gt;.</summary>
        private void PlayOwn(Entity e, int id)
        {
            var sounds = e.Def?.Xml?.Elements("Sound"); if (sounds == null) return;
            string name = null; foreach (var s in sounds) { int.TryParse((string)s.Attribute("id") ?? "0", out int at); if (at == id) name = s.Value; }
            if (name != null) Sfx(name);
        }

        private void Voice(AudioClip clip, float volume)
        {
            if (clip == null) return;
            int i = 0; while (i < voices.Count && voices[i].isPlaying) i++;
            if (i == MaxVoices) return;
            if (i == voices.Count) { var s = host.AddComponent<AudioSource>(); s.playOnAwake = false; voices.Add(s); levels.Add(0); }
            voices[i].clip = clip; voices[i].volume = levels[i] = volume; voices[i].Play();
        }

        // ---- music
        public void Music(string name)
        {
            requested = name; if (string.IsNullOrEmpty(name)) return;
            if (name == "Realm") { StopNormal(); return; } // the server names the song of the zone right after
            if (IsRealm(name)) { SwitchToRealm(name); return; }
            StopRealms();
            if (!MusicOn) { if (normal != null) normal.Volume = 0; return; }
            if (normal != null && normalName == name) return;
            normal?.Stop(); normal = new Song(name, files, host); normal.Play(MusicVolume); normalName = name; realm = null;
        }

        private static bool IsRealm(string name) => Array.IndexOf(realms, name) >= 0;
        private void StopNormal() { normal?.Stop(); normal = null; normalName = null; }

        private void SwitchToRealm(string name)
        {
            StopNormal();
            if (!MusicOn) { realm = name; return; }
            if (realmSongs.Count == 0) foreach (string r in realms) realmSongs[r] = new Song(r, files, host);
            string before = realm; realm = name;
            if (before != name && before != null && realmSongs.TryGetValue(before, out var old)) old.FadeTo(0, RealmFade);
            if (realmsStarted) realmSongs[name].FadeTo(MusicVolume, RealmFade); // else Tick starts all three together
        }

        /// <summary>The three start in the same moment, silent, so a change of zone goes on at the same bar.</summary>
        private void StartRealmsWhenReady()
        {
            if (realmsStarted || realmSongs.Count == 0) return;
            foreach (var s in realmSongs.Values) if (!s.Loaded) return;
            realmsStarted = true; foreach (var s in realmSongs.Values) s.Play(0);
            if (MusicOn && realm != null) realmSongs[realm].FadeTo(MusicVolume, RealmFade);
        }

        private void StopRealms()
        {
            foreach (var s in realmSongs.Values) { s.FadeOut(RealmFade); fading.Add(s); }
            realmSongs.Clear(); realmsStarted = false; realm = null;
        }

        // ---- options (Music.setPlayMusic, setMusicVolume, SoundEffectLibrary.updateTransform)
        private void OnOption(string key)
        {
            if (key == "playMusic") { if (MusicOn) MusicBack(); else { if (normal != null) normal.Volume = 0; foreach (var s in realmSongs.Values) s.Volume = 0; } }
            else if (key == "musicVolume")
            {
                if (realm != null && realmSongs.ContainsKey(realm)) foreach (var s in realmSongs) s.Value.Volume = MusicOn && s.Key == realm ? MusicVolume : 0;
                else if (normal != null) normal.Volume = MusicOn ? MusicVolume : 0;
            }
            else if (key == "playSFX") for (int i = 0; i < voices.Count; i++) voices[i].volume = EffectsOn ? levels[i] : 0;
        }

        private void MusicBack()
        {
            if (realm != null && realmSongs.TryGetValue(realm, out var s)) s.FadeTo(MusicVolume, RealmFade);
            else if (requested != null && IsRealm(requested)) SwitchToRealm(requested);
            else if (normal != null && normalName == requested) normal.Volume = MusicVolume;
            else if (requested != null) Music(requested);
        }

        public bool SoundOn => MusicOn || EffectsOn;
        public void ToggleSound() { if (options == null) return; bool on = !SoundOn; options.Set("playMusic", on); options.Set("playSFX", on); options.Set("playPewPew", on); }

        public override void Tick(int now, int dt)
        {
            files.Tick(); StartRealmsWhenReady();
            float s = dt / 1000f; normal?.Tick(s); foreach (var r in realmSongs.Values) r.Tick(s);
            for (int i = fading.Count - 1; i >= 0; i--) { fading[i].Tick(s); if (fading[i].Gone) fading.RemoveAt(i); }
        }
    }
}
