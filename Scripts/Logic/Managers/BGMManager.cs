namespace BulletHellGame.Logic.Managers
{
    public class BGMManager
    {
        private static readonly float GLOBAL_BGM_SCALE = 0.1f;

        private static BGMManager _instance;
        public static BGMManager Instance => _instance ??= new BGMManager();

        private AudioStreamPlayer _player;
        private string _currentTrack;

        private BGMManager()
        {
            // Subscribe to settings changes
            SettingsManager.Instance.OnVolumeChanged += () => SetVolume(SettingsManager.Instance.MusicVolume);
        }

        /// <summary>Attaches the music player to the scene tree.</summary>
        public void Initialize(Node host)
        {
            _player = new AudioStreamPlayer { Name = "BGM" };
            host.AddChild(_player);
            SetVolume(SettingsManager.Instance.MusicVolume);
        }

        public void PlayBGM(string trackName, bool loop = true)
        {
            string trackPath = FindTrack(trackName);

            if (_currentTrack == trackPath)
            {
                // Track is already playing
                return;
            }

            // Stop the current track if there is one
            StopBGM();

            if (trackPath == null)
            {
                GD.PushError($"BGM track not found: {trackName}");
                return;
            }

            // Load and play the new track
            var stream = (AudioStream)GD.Load<AudioStream>(trackPath).Duplicate();
            switch (stream)
            {
                case AudioStreamMP3 mp3: mp3.Loop = loop; break;
                case AudioStreamOggVorbis ogg: ogg.Loop = loop; break;
                case AudioStreamWav wav: wav.LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled; wav.LoopEnd = (int)(wav.GetLength() * wav.MixRate); break;
            }

            SetVolume(SettingsManager.Instance.MusicVolume);
            _player.Stream = stream;
            _player.Play();
            _currentTrack = trackPath;
        }

        public void StopBGM()
        {
            if (_player.Playing || _player.StreamPaused)
            {
                _player.Stop();
                _player.StreamPaused = false;
                _currentTrack = null;
            }
        }

        public void PauseBGM()
        {
            if (_player.Playing)
            {
                _player.StreamPaused = true;
            }
        }

        public void ResumeBGM()
        {
            if (_player.StreamPaused)
            {
                _player.StreamPaused = false;
            }
        }

        private void SetVolume(float volume)
        {
            if (_player == null) return;
            float masterVolume = SettingsManager.Instance.MasterVolume;
            _player.VolumeDb = Mathf.LinearToDb(Mathf.Clamp(masterVolume * volume, 0f, 1f) * GLOBAL_BGM_SCALE);
        }

        private static string FindTrack(string trackName)
        {
            foreach (string extension in new[] { ".mp3", ".ogg", ".wav" })
            {
                string path = $"res://Content/Music/{trackName}{extension}";
                if (ResourceLoader.Exists(path)) return path;
            }
            return null;
        }
    }
}
