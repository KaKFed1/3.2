using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
namespace Notatnik;

/// Zapis do notatki.json: UTF-8 bez BOM, polskie znaki zapisane jako litery (nie \u0105),
/// zapis przez plik tymczasowy, więc awaria w trakcie nie niszczy poprzedniej wersji.
public class NoteStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    private static readonly UTF8Encoding Utf8 = new(false);

    public string Path { get; }
    public NoteStore(string? path = null)
    {
        var dir = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Notatnik");
        Directory.CreateDirectory(dir);
        Path = path ?? System.IO.Path.Combine(dir, "notatki.json");
    }

    /// Brak pliku = pusta lista. Uszkodzony plik jest kopiowany do .bak i NIE jest nadpisywany po cichu.
    public List<Note> Load(out string? error)
    {
        error = null;
        if (!File.Exists(Path)) return new();
        try
        {
            var json = File.ReadAllText(Path, Utf8);
            return JsonSerializer.Deserialize<List<Note>>(json) ?? new();
        }
        catch (Exception ex)
        {
            try { File.Copy(Path, Path + ".bak", true); } catch { /* kopia best-effort */ }
            error = $"Nie udało się wczytać notatek ({ex.Message}). Kopia: {Path}.bak";
            return new();
        }
    }

    public bool Save(List<Note> notes, out string? error)
    {
        error = null;
        var tmp = Path + ".tmp";
        try
        {
            File.WriteAllText(tmp, JsonSerializer.Serialize(notes, Options), Utf8);
            File.Move(tmp, Path, true);
            return true;
        }
        catch (Exception ex)
        {
            error = $"Nie udało się zapisać: {ex.Message}";
            return false;
        }
    }
}
