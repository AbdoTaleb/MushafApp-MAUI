using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using MushafApp.Models;
using MushafApp.Services;

namespace MushafApp.ViewModels;

public class SurahListViewModel : INotifyPropertyChanged
{
    private readonly SurahMetadataService _surahMetadataService = new();

    private List<Surah> _allSurahs = new();

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value)
                return;

            _searchText = value;
            OnPropertyChanged();
            ApplyFilter();
        }
    }

    public ObservableCollection<Surah> Surahs { get; } = new();

    private bool _isLoading;
    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (_isLoading == value)
                return;

            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public async Task LoadAsync()
    {
        if (_allSurahs.Count > 0)
            return;

        IsLoading = true;

        try
        {
            _allSurahs = await _surahMetadataService.GetSurahsAsync();
            ApplyFilter();
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ApplyFilter()
    {
        var filtered = _allSurahs.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            string query = SearchText.Trim();

            filtered = filtered.Where(s =>
                s.ArabicName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                s.Id.ToString().Contains(query));
        }

        Surahs.Clear();

        foreach (var surah in filtered)
        {
            Surahs.Add(surah);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}