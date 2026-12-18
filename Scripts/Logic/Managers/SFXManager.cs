namespace BulletHellGame.Logic.Managers
{
    public class SFXManager
    {
        private static readonly float GLOBAL_SFX_SCALE = 0.1f;

        private static SFXManager _instance;
        public static SFXManager Instance => _instance ??= new SFXManager();

        private readonly Dictionary<string, AudioStream> _soundEffects;
        private readonly Dictionary<string, AudioStreamPlayer> _soundInstances;
        private Node _host;

        private SFXManager()
        {
            _soundEffects = new Dictionary<string, AudioStream>();
            _soundInstances = new Dictionary<string, AudioStreamPlayer>();

            // Subscribe to volume changes
            SettingsManager.Instance.OnVolumeChanged += UpdateAllVolumes;
        }

        /// <summary>Node that owns the sound players.</summary>
        public void Initialize(Node host) => _host = host;

        public void LoadSound(string soundName, string soundPath)
        {
            if (!_soundEffects.ContainsKey(soundName))
            {
                _soundEffects[soundName] = GD.Load<AudioStream>(soundPath);
            }
        }

        public void PlaySound(string soundName, bool loop = false, bool varySound = true)
        {
            varySound = false; // Disable sound variance for now, there is a bug where it somehow changes the pitch/variance of the bgmusic too, wtfrick
            if (_soundEffects.TryGetValue(soundName, out AudioStream soundEffect))
            {
                // One player per sound; polyphony lets repeated plays overlap like separate sound instances.
                if (!_soundInstances.TryGetValue(soundName, out var instance))
                {
                    instance = new AudioStreamPlayer { Name = soundName, MaxPolyphony = 16 };
                    _host.AddChild(instance);
                    _soundInstances[soundName] = instance;
                }

                AudioStream stream = soundEffect;
                if (loop && soundEffect is AudioStreamWav wav)
                {
                    wav = (AudioStreamWav)wav.Duplicate();
                    wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
                    wav.LoopEnd = (int)(wav.GetLength() * wav.MixRate);
                    stream = wav;
                }

                float masterVolume = SettingsManager.Instance.MasterVolume;
                float sfxVolume = SettingsManager.Instance.SFXVolume;

                // Default variance values
                float pitchVariance = varySound ? 0.1f : 0f;
                float volumeVariance = varySound ? 0.1f : 0f;

                // Apply variations only if enabled (pitch is in octaves, as before)
                instance.PitchScale = Mathf.Pow(2f, Mathf.Clamp((Random.Shared.NextSingle() * 2 - 1) * pitchVariance, -1f, 1f));
                instance.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(masterVolume * sfxVolume * (1f + (Random.Shared.NextSingle() * 2 - 1) * volumeVariance), 0f, 1f) * GLOBAL_SFX_SCALE);
                instance.Stream = stream;
                instance.Play();
            }
        }

        public void StopSound(string soundName)
        {
            if (_soundInstances.TryGetValue(soundName, out AudioStreamPlayer instance))
            {
                instance.Stop();
            }
        }

        private void UpdateAllVolumes()
        {
            float masterVolume = SettingsManager.Instance.MasterVolume;
            float sfxVolume = SettingsManager.Instance.SFXVolume;

            foreach (var instance in _soundInstances.Values)
            {
                instance.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(masterVolume * sfxVolume, 0f, 1f) * GLOBAL_SFX_SCALE);
            }
        }
    }
}
