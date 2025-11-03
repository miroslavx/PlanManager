using Plugin.Maui.Audio;

namespace PlanManager.Services
{
    public class AudioService
    {
        private readonly IAudioManager _audioManager;
        private IAudioPlayer? _currentPlayer;

        public AudioService(IAudioManager audioManager)
        {
            _audioManager = audioManager;
        }

        public async Task PlayClickSound()
        {
            if (!IsSoundEnabled())
                return;

            try
            {
                var audioStream = await FileSystem.OpenAppPackageFileAsync("click.mp3");
                _currentPlayer = _audioManager.CreatePlayer(audioStream);
                _currentPlayer.Play();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Audio error: {ex.Message}");
            }
        }

        public void StopSound()
        {
            _currentPlayer?.Stop();
            _currentPlayer?.Dispose();
            _currentPlayer = null;
        }

        private bool IsSoundEnabled()
        {
            return Preferences.Get("sound_enabled", true);
        }
    }
}