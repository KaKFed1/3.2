using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
namespace Notatnik;

public partial class MainWindow : Window
{
    private readonly NoteStore _store = new();
    private readonly ObservableCollection<Note> _notes = new();
    private bool _loadFailed;

    public MainWindow()
    {
        InitializeComponent();
        NotesList.ItemsSource = _notes;
        var loaded = _store.Load(out var err);
        foreach (var n in loaded) _notes.Add(n);
        if (err != null) { _loadFailed = true; Status(err); }
    }

    private void Status(string text) => StatusText.Text = text;

    private void OnSave(object? sender, RoutedEventArgs e)
    {
        var title = (TitleBox.Text ?? "").Trim();
        var body = (BodyBox.Text ?? "").Trim();
        if (title.Length == 0 && body.Length == 0) { Status("Notatka jest pusta."); return; }

        var note = new Note
        {
            Created = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            Title = title.Length == 0 ? "(bez tytułu)" : title,
            Body = body
        };
        _notes.Insert(0, note); // najnowsza na górze

        if (_store.Save(_notes.ToList(), out var err))
        {
            TitleBox.Text = ""; BodyBox.Text = "";
            Status(_loadFailed ? "Zapisano (poprzedni plik był uszkodzony, kopia w .bak)." : "Zapisano.");
        }
        else
        {
            _notes.RemoveAt(0); // nie udawaj, że zapis się udał
            Status(err ?? "Błąd zapisu.");
        }
    }
}
