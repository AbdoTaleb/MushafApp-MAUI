using System.ComponentModel;
using System.Runtime.CompilerServices;
using MushafApp.Models;
using MushafApp.Services;

namespace MushafApp.ViewModels;

public class MushafViewModel : INotifyPropertyChanged
{
    private readonly MushafPageBuilderService _pageBuilderService;
    private readonly AyahSegmentsService _ayahSegmentsService;
    private readonly AyahAudioService _ayahAudioService;

    private CancellationTokenSource? _playbackTrackingCts;
    private readonly SurahMetadataService _surahMetadataService;

    private List<WordSegmentModel> _currentSegments = new();
    private bool _userPausedPlayback;


    public MushafViewModel(
    MushafPageBuilderService pageBuilderService,
    AyahSegmentsService ayahSegmentsService,
    AyahAudioService ayahAudioService,
    SurahMetadataService surahMetadataService)
    {
        _pageBuilderService = pageBuilderService;
        _ayahSegmentsService = ayahSegmentsService;
        _ayahAudioService = ayahAudioService;
        _surahMetadataService = surahMetadataService;
    }

    private bool _isMiniPlayerVisible;
    public bool IsMiniPlayerVisible
    {
        get => _isMiniPlayerVisible;
        set
        {
            if (_isMiniPlayerVisible == value)
                return;

            _isMiniPlayerVisible = value;
            OnPropertyChanged();
        }
    }

    private PlaybackMode _playbackMode = PlaybackMode.Continue;

    public PlaybackMode PlaybackMode
    {
        get => _playbackMode;
        set
        {
            _playbackMode = value;
            OnPropertyChanged();
        }
    }

    private bool _isPlaybackActive;
    public bool IsPlaybackActive
    {
        get => _isPlaybackActive;
        set
        {
            if (_isPlaybackActive == value)
                return;

            _isPlaybackActive = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PlayPauseButtonText));
        }
    }

    public string PlayPauseButtonText => IsPlaybackActive ? "⏸" : "▶";

    private int _currentPlayingSurah;
    public int CurrentPlayingSurah
    {
        get => _currentPlayingSurah;
        set
        {
            if (_currentPlayingSurah == value)
                return;

            _currentPlayingSurah = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CurrentPlayingSurahTitle));
        }
    }

    private int _currentPlayingAyah;
    public int CurrentPlayingAyah
    {
        get => _currentPlayingAyah;
        set
        {
            if (_currentPlayingAyah == value)
                return;

            _currentPlayingAyah = value;
            OnPropertyChanged();
        }
    }

    private string _currentPlayingSurahTitle = string.Empty;
    public string CurrentPlayingSurahTitle
    {
        get => _currentPlayingSurahTitle;
        set
        {
            if (_currentPlayingSurahTitle == value)
                return;

            _currentPlayingSurahTitle = value;
            OnPropertyChanged();
        }
    }
    private string _currentReciterName = "عبدالباسط";


   

    


    public string CurrentReciterName
    {
        get => _currentReciterName;
        set
        {
            _currentReciterName = value;
            OnPropertyChanged();
        }
    }

    private string _currentPlayingAyahText = string.Empty;
    public string CurrentPlayingAyahText
    {
        get => _currentPlayingAyahText;
        set
        {
            if (_currentPlayingAyahText == value)
                return;

            _currentPlayingAyahText = value;
            OnPropertyChanged();
        }
    }

    private List<MushafWordModel> _miniPlayerWords = new();
    public List<MushafWordModel> MiniPlayerWords
    {
        get => _miniPlayerWords;
        set
        {
            _miniPlayerWords = value;
            OnPropertyChanged();
        }
    }

    private MushafPageModel? _currentPage;
    public MushafPageModel? CurrentPage
    {
        get => _currentPage;
        set
        {
            if (_currentPage == value)
                return;

            _currentPage = value;
            OnPropertyChanged();
        }
    }

    private int _pageNumber = 1;
    public int PageNumber
    {
        get => _pageNumber;
        set
        {
            if (_pageNumber == value)
                return;

            _pageNumber = value;
            OnPropertyChanged();
        }
    }

    public async Task LoadPageAsync(int pageNumber)
    {
        StopPlayback();

        var page = await _pageBuilderService.BuildPageAsync(pageNumber);
        if (page is null)
            return;

        PageNumber = pageNumber;
        CurrentPage = page;

        // 🔥 preload الجهتين
        _ = Task.Run(() => _pageBuilderService.BuildPageAsync(pageNumber + 1));
        _ = Task.Run(() => _pageBuilderService.BuildPageAsync(pageNumber - 1));
    }

    public async Task NextPageAsync()
    {
        int nextPage = PageNumber + 1;

        var page = await _pageBuilderService.BuildPageAsync(nextPage);
        if (page is null)
            return;

        PageNumber = nextPage;
        CurrentPage = page;

        // 🔥 preload الصفحة اللي بعدها
        _ = Task.Run(() => _pageBuilderService.BuildPageAsync(nextPage + 1));
    }

    public async Task PreviousPageAsync()
    {
        if (PageNumber <= 1)
            return;

        int prevPage = PageNumber - 1;

        var page = await _pageBuilderService.BuildPageAsync(prevPage);
        if (page is null)
            return;

        PageNumber = prevPage;
        CurrentPage = page;

        // 🔥 preload الصفحة اللي قبلها
        _ = Task.Run(() => _pageBuilderService.BuildPageAsync(prevPage - 1));
    }

    public async Task LoadSurahAsync(int surahNumber)
    {
        int firstPage = await _pageBuilderService.GetFirstPageForSurahAsync(surahNumber);
        await LoadPageAsync(firstPage);
    }

    public async Task PlayAyahAsync(int surah, int ayah)
    {
        if (CurrentPage is null)
            return;

        var ayahAudio = await _ayahSegmentsService.GetAyahAsync(surah, ayah);
        if (ayahAudio is null || string.IsNullOrWhiteSpace(ayahAudio.AudioUrl))
            return;

        StopPlaybackInternal(hideMiniPlayer: false);

        ClearPlayingHighlight();
        ClearMiniPlayerHighlight();

        SelectAyah(surah, ayah);
        UpdateMiniPlayerState(surah, ayah);

        _currentSegments = ayahAudio.Segments;
        _userPausedPlayback = false;

        _playbackTrackingCts = new CancellationTokenSource();

        await _ayahAudioService.PlayFromUrlAsync(ayahAudio.AudioUrl, _playbackTrackingCts.Token);

        IsPlaybackActive = true;
        IsMiniPlayerVisible = true;

        _ = TrackPlaybackAsync(surah, ayah, _currentSegments, _playbackTrackingCts.Token);
    }

    private void StopPlaybackInternal(bool hideMiniPlayer)
    {
        try
        {
            _playbackTrackingCts?.Cancel();
            _playbackTrackingCts?.Dispose();
            _playbackTrackingCts = null;
        }
        catch
        {
        }

        _ayahAudioService.Stop();
        ClearPlayingHighlight();
        ClearMiniPlayerHighlight();

        IsPlaybackActive = false;

        if (hideMiniPlayer)
            IsMiniPlayerVisible = false;
    }

    public void StopPlayback()
    {
        _userPausedPlayback = false;
        StopPlaybackInternal(hideMiniPlayer: true);
    }

    public void SelectAyah(int surah, int ayah)
    {
        if (CurrentPage is null)
            return;

        foreach (var word in GetAllWords())
        {
            word.IsSelected = word.Surah == surah && word.Ayah == ayah;
        }
    }

    public void ClearSelectedAyah()
    {
        if (CurrentPage is null)
            return;

        foreach (var word in GetAllWords())
        {
            word.IsSelected = false;
        }
    }

    private async Task TrackPlaybackAsync(
    int surah,
    int ayah,
    List<WordSegmentModel> segments,
    CancellationToken cancellationToken)
    {
        bool completedNaturally = false;

        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (_ayahAudioService.IsPaused)
                {
                    await Task.Delay(100, cancellationToken);
                    continue;
                }

                if (_ayahAudioService.IsStopped)
                    break;

                if (!_ayahAudioService.IsPlaying)
                {
                    completedNaturally = true;
                    break;
                }

                double currentMs = _ayahAudioService.CurrentPositionMs;

                var currentSegment = segments.FirstOrDefault(segment =>
                    currentMs >= segment.StartMs && currentMs <= segment.EndMs);

                double progress = 0;

                if (currentSegment is not null)
                {
                    double duration = currentSegment.EndMs - currentSegment.StartMs;

                    if (duration > 0)
                    {
                        progress = (currentMs - currentSegment.StartMs) / duration;
                        progress = Math.Max(0, Math.Min(1, progress));
                    }
                }

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    UpdatePlayingWord(surah, ayah, currentSegment?.WordIndex, progress);
                });

                await Task.Delay(100, cancellationToken);
            }
        }
        catch (TaskCanceledException)
        {
        }
        finally
        {
            MainThread.BeginInvokeOnMainThread(ClearPlayingHighlight);

            if (!cancellationToken.IsCancellationRequested &&
                !_userPausedPlayback &&
                !_ayahAudioService.IsPaused &&
                completedNaturally)
            {
                switch (PlaybackMode)
                {
                    case PlaybackMode.Continue:
                        await PlayNextAyahAsync(surah, ayah);
                        break;

                    case PlaybackMode.Repeat:
                        await PlayAyahAsync(surah, ayah);
                        break;

                    case PlaybackMode.Stop:
                        StopPlayback();
                        break;
                }
            }
        }
    }

    private void UpdatePlayingWord(int surah, int ayah, int? playingWordIndex, double progress)
    {
        if (CurrentPage is null)
            return;

        foreach (var word in GetAllWords())
        {
            bool isSameAyah = word.Surah == surah && word.Ayah == ayah;
            bool isCurrentWord = isSameAyah && playingWordIndex.HasValue && word.Word == playingWordIndex.Value;

            word.IsCurrentlyPlaying = isCurrentWord;
            word.PlayingProgress = isCurrentWord ? progress : 0;
        }

        UpdateMiniPlayerWord(surah, ayah, playingWordIndex, progress);
    }

    private void ClearPlayingHighlight()
    {
        if (CurrentPage is null)
            return;

        foreach (var word in GetAllWords())
        {
            word.IsCurrentlyPlaying = false;
            word.PlayingProgress = 0;
        }
    }

    private IEnumerable<MushafWordModel> GetAllWords()
    {
        if (CurrentPage is null)
            return Enumerable.Empty<MushafWordModel>();

        return CurrentPage.Lines.SelectMany(line => line.Words);
    }

    private async Task PlayNextAyahAsync(int surah, int ayah)
    {
        int nextAyah = ayah + 1;

        var nextAyahAudio = await _ayahSegmentsService.GetAyahAsync(surah, nextAyah);

        // إذا ما لقى آية تالية في نفس السورة، جرّب أول آية من السورة التالية
        if (nextAyahAudio is null)
        {
            int nextSurah = surah + 1;
            nextAyah = 1;

            nextAyahAudio = await _ayahSegmentsService.GetAyahAsync(nextSurah, nextAyah);

            if (nextAyahAudio is null)
                return;

            surah = nextSurah;
        }

        int targetPage = await _pageBuilderService.GetPageNumberForAyahAsync(surah, nextAyah);

        if (targetPage != PageNumber || !CurrentPageContainsAyah(surah, nextAyah))
        {
            await LoadPageWithoutStoppingAsync(targetPage);
        }

        await PlayAyahAsync(surah, nextAyah);
    }

    private List<MushafWordModel> GetAyahWords(int surah, int ayah)
    {
        if (CurrentPage is null)
            return new List<MushafWordModel>();

        return CurrentPage.Lines
            .Where(line => line.IsAyah)
            .SelectMany(line => line.Words)
            .Where(word => word.Surah == surah && word.Ayah == ayah)
            .OrderBy(word => word.Id)
            .ToList();
    }

    private void UpdateMiniPlayerState(int surah, int ayah)
    {
        CurrentPlayingSurah = surah;
        CurrentPlayingAyah = ayah;
        _ = LoadSurahTitleAsync(surah);

        var words = GetAyahWords(surah, ayah);
        MiniPlayerWords = words;

        CurrentPlayingAyahText = string.Join(" ", words.Select(w => w.Text));

        foreach (var word in GetAllWords())
        {
            word.IsMiniPlayerWord = false;
            word.MiniPlayerProgress = 0;
        }

        IsMiniPlayerVisible = true;
        IsPlaybackActive = true;
    }

    private async Task LoadSurahTitleAsync(int surahNumber)
    {
        var surah = await _surahMetadataService.GetSurahByNumberAsync(surahNumber);

        CurrentPlayingSurahTitle = surah is null
            ? $"سورة {surahNumber}"
            : $"سورة {surah.ArabicName}";
    }

    private void UpdateMiniPlayerWord(int surah, int ayah, int? playingWordIndex, double progress)
    {
        var ayahWords = GetAyahWords(surah, ayah);

        foreach (var word in ayahWords)
        {
            bool isCurrentWord = playingWordIndex.HasValue && word.Word == playingWordIndex.Value;
            word.IsMiniPlayerWord = isCurrentWord;
            word.MiniPlayerProgress = isCurrentWord ? progress : 0;
        }
    }

    private void ClearMiniPlayerHighlight()
    {
        foreach (var word in GetAllWords())
        {
            word.IsMiniPlayerWord = false;
            word.MiniPlayerProgress = 0;
        }
    }

    public async Task PlayNextFromMiniPlayerAsync()
    {
        await PlayNextAyahAsync(CurrentPlayingSurah, CurrentPlayingAyah);
    }

    public async Task PlayPreviousFromMiniPlayerAsync()
    {
        if (CurrentPlayingSurah <= 0 || CurrentPlayingAyah <= 0)
            return;

        int previousAyah = CurrentPlayingAyah - 1;

        if (previousAyah >= 1)
        {
            await PlayAyahAsync(CurrentPlayingSurah, previousAyah);
        }
    }

    public async Task TogglePlayPauseAsync()
    {
        if (_ayahAudioService.IsPaused)
        {
            _ayahAudioService.Resume();
            _userPausedPlayback = false;
            IsPlaybackActive = true;

            try
            {
                _playbackTrackingCts?.Cancel();
                _playbackTrackingCts?.Dispose();
            }
            catch
            {
            }

            _playbackTrackingCts = new CancellationTokenSource();
            _ = TrackPlaybackAsync(CurrentPlayingSurah, CurrentPlayingAyah, _currentSegments, _playbackTrackingCts.Token);

            await Task.CompletedTask;
            return;
        }

        if (IsPlaybackActive)
        {
            _userPausedPlayback = true;

            try
            {
                _playbackTrackingCts?.Cancel();
                _playbackTrackingCts?.Dispose();
                _playbackTrackingCts = null;
            }
            catch
            {
            }

            _ayahAudioService.Pause();
            IsPlaybackActive = false;
            return;
        }

        if (_ayahAudioService.HasPlayer)
        {
            _ayahAudioService.Resume();
            _userPausedPlayback = false;
            IsPlaybackActive = true;

            _playbackTrackingCts = new CancellationTokenSource();
            _ = TrackPlaybackAsync(CurrentPlayingSurah, CurrentPlayingAyah, _currentSegments, _playbackTrackingCts.Token);

            await Task.CompletedTask;
            return;
        }

        if (CurrentPlayingSurah > 0 && CurrentPlayingAyah > 0)
        {
            await PlayAyahAsync(CurrentPlayingSurah, CurrentPlayingAyah);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private async Task LoadPageWithoutStoppingAsync(int pageNumber)
    {
        PageNumber = pageNumber;
        CurrentPage = await _pageBuilderService.BuildPageAsync(pageNumber);
    }
    private bool CurrentPageContainsAyah(int surah, int ayah)
    {
        if (CurrentPage is null)
            return false;

        return CurrentPage.Lines
            .Where(line => line.IsAyah)
            .SelectMany(line => line.Words)
            .Any(word => word.Surah == surah && word.Ayah == ayah);
    }

    
}