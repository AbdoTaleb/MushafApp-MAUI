using Plugin.Maui.Audio;

namespace MushafApp.Services;

public class AyahAudioService : IDisposable
{
    private readonly IAudioManager _audioManager;
    private IAudioPlayer? _player;
    private MemoryStream? _currentStream;

    private bool _isPaused;
    private bool _isStopped = true;

    public bool IsPaused => _isPaused;
    public bool IsStopped => _isStopped;
    public bool HasPlayer => _player is not null;

    public AyahAudioService(IAudioManager audioManager)
    {
        _audioManager = audioManager;
    }

    public bool IsPlaying => _player?.IsPlaying ?? false;

    public double CurrentPositionMs
    {
        get
        {
            if (_player is null)
                return 0;

            return _player.CurrentPosition * 1000;
        }
    }

    public async Task PlayFromUrlAsync(string audioUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(audioUrl))
            return;

        Stop();

        byte[] audioBytes = await Task.Run(async () =>
        {
            using var httpClient = new HttpClient();
            return await httpClient.GetByteArrayAsync(audioUrl, cancellationToken);
        }, cancellationToken);

        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            _currentStream = new MemoryStream(audioBytes);
            _currentStream.Position = 0;

            _player = _audioManager.CreatePlayer(_currentStream);
            _player.Volume = 1.0;
            _player.Play();

            _isPaused = false;
            _isStopped = false;
        });
    }

    public void Stop()
    {
        if (_player is not null)
        {
            if (_player.IsPlaying || _isPaused)
                _player.Stop();

            _player.Dispose();
            _player = null;
        }

        if (_currentStream is not null)
        {
            _currentStream.Dispose();
            _currentStream = null;
        }

        _isPaused = false;
        _isStopped = true;
    }

    public void Dispose()
    {
        Stop();
    }

    public void Pause()
    {
        if (_player is not null && _player.IsPlaying)
        {
            _player.Pause();
            _isPaused = true;
            _isStopped = false;
        }
    }

    public void Resume()
    {
        if (_player is not null && _isPaused)
        {
            _player.Play();
            _isPaused = false;
            _isStopped = false;
        }
    }
}