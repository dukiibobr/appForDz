var notes = new List<string>();
var isRunning = true;

while (isRunning)
{
    ShowMenu();
    Console.Write("Оберіть дію: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddNote(notes);
            break;
        case "2":
            ShowNotes(notes);
            break;
        case "3":
            isRunning = false;
            Console.WriteLine("Програму завершено.");
            break;
        default:
            Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
            break;
    }

    if (isRunning)
    {
        Console.WriteLine("\nНатисніть Enter, щоб продовжити...");
        Console.ReadLine();
        Console.Clear();
    }
}

static void ShowMenu()
{
    Console.WriteLine("=== НОТАТКИ ===");
    Console.WriteLine("1. Додати нотатку");
    Console.WriteLine("2. Переглянути нотатки");
    Console.WriteLine("3. Вийти");
    Console.WriteLine();
}

static void AddNote(List<string> notes)
{
    Console.Write("Введіть текст нотатки: ");
    var text = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(text))
    {
        Console.WriteLine("Нотатка не може бути порожньою.");
        return;
    }

    notes.Add(text.Trim());
    Console.WriteLine("Нотатку збережено.");
}

static void ShowNotes(List<string> notes)
{
    if (notes.Count == 0)
    {
        Console.WriteLine("Нотаток поки немає.");
        return;
    }

    Console.WriteLine("\nВаші нотатки:");

    for (var i = 0; i < notes.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {notes[i]}");
    }
}
