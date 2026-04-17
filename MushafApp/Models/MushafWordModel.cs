using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MushafApp.Models;

public class MushafWordModel : INotifyPropertyChanged
{
    private bool _isSelected;
    private bool _isCurrentlyPlaying;
    private double _playingProgress;

    public int Id { get; set; }

    public string Location { get; set; } = string.Empty;

    public int Surah { get; set; }

    public int Ayah { get; set; }

    public int Word { get; set; }

    public string Text { get; set; } = string.Empty;
    private bool _isMiniPlayerWord;
    private double _miniPlayerProgress;

    public bool IsMiniPlayerWord
    {
        get => _isMiniPlayerWord;
        set
        {
            if (_isMiniPlayerWord == value)
                return;

            _isMiniPlayerWord = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(MiniPlayerTextColor));
        }
    }

    public double MiniPlayerProgress
    {
        get => _miniPlayerProgress;
        set
        {
            var normalized = Math.Max(0, Math.Min(1, value));

            if (Math.Abs(_miniPlayerProgress - normalized) < 0.001)
                return;

            _miniPlayerProgress = normalized;
            OnPropertyChanged();
        }
    }

    public Color MiniPlayerTextColor
    {
        get
        {
            if (IsMiniPlayerWord)
                return Colors.White;

            return Color.FromArgb("#2A241E");
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
                return;

            _isSelected = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TextColor));
        }
    }

    public bool IsCurrentlyPlaying
    {
        get => _isCurrentlyPlaying;
        set
        {
            if (_isCurrentlyPlaying == value)
                return;

            _isCurrentlyPlaying = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TextColor));
        }
    }

    public double PlayingProgress
    {
        get => _playingProgress;
        set
        {
            var normalized = Math.Max(0, Math.Min(1, value));

            if (Math.Abs(_playingProgress - normalized) < 0.001)
                return;

            _playingProgress = normalized;
            OnPropertyChanged();
        }
    }

    public Color TextColor
    {
        get
        {
            if (IsCurrentlyPlaying)
                return Colors.White;

            if (IsSelected)
                return Color.FromArgb("#7A4B00");

            return Color.FromArgb("#1F1A17");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}