
IDocumentExporter[] exp = [new TxtExplorer(), new PdfExplorer()];
foreach (var e in exp)
{
    e.ShowInfo("Hello, world!");
    e.Export("Hello, world!");
}

public interface IDocumentExporter
{
    string FormatName { get; }
    void Export(string content);

    void ShowInfo(string content)
    {
        Console.WriteLine($"Экспорт в формат {FormatName}: {content}");
    }
}


public class TxtExplorer : IDocumentExporter
{
    public string FormatName => "TXT";
    public void Export(string content)
    {
        Console.WriteLine("Сохраняем текстовый файл...");
    }
}

public class PdfExplorer : IDocumentExporter
{
    public string FormatName => "PDF";
    public void Export(string content)
    {
        Console.WriteLine("Создаём PDF-документ...");
    }
}

















/*TextDocument doc = new TextDocument();
doc.Read("data.txt");
doc.Write("data.txt", "Привет мир!");
doc.Save();
interface IReadable
{
    void Read(string filename);
}
interface IWriteable
{
    void Write(string filename, string content);
}
interface ISaveable
{
    void Save();
}


public class TextDocument : IReadable, IWriteable, ISaveable
{
    private string content;

    public void Read(string filename)
    {
        Console.WriteLine($"Чтение из файла: {filename}");
        string content = "Текст из файла";
    }

    public void Save()
    {
        Console.WriteLine($"Файл сохранён. Содержимое: {content}");
    }

    public void Write(string filename, string content)
    {
        Console.WriteLine($"Запись в файл {filename}: {content}");
        this.content = content;
    }
}
*/



/*IPlayable[] instruments = [new Guitar(), new Piano(), new Drum()];

foreach (var instr in instruments)
{
    instr.Play();
}

public interface IPlayable
{
    void Play();
}

class Guitar : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Гитара играет аккорды");
    }
}

class Piano : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Пианино играет мелодию");
    }
}

class Drum : IPlayable
{
    public void Play()
    {
        Console.WriteLine("Барабан отбивает ритм");
    }
}


*/