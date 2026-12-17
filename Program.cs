List<string> filmi = new List<string>();
List<string> zhanri = new List<string>();
List<int> ocenki = new List<int>();
int menu = -1;

while (menu != 0)
{
    Console.WriteLine("=== Мои фильмы ===");
    Console.WriteLine("1. Добавить фильм");
    Console.WriteLine("2. Посмотреть список");
    Console.WriteLine("3. Инфо о фильме");
    Console.WriteLine("4. Удалить фильм");
    Console.WriteLine("0. Выход");
    Console.Write("Выбор: ");

    if (!int.TryParse(Console.ReadLine(), out menu))
    {
        Console.WriteLine("Ошибка, введи цифру.");
        menu = -1;
        continue;
    }

    if (menu == 1) Dobavit();
    else if (menu == 2) Spisok();
    else if (menu == 3) Info();
    else if (menu == 4) Udalit();
    else if (menu == 0) Console.WriteLine("Пока!");
    else Console.WriteLine("Нет такого пункта.");
}

void Dobavit()
{
    Console.Write("Название фильма: ");
    string name = Console.ReadLine() ?? "";
    if (name.Trim() == "")
    {
        Console.WriteLine("Пусто, не добавил.");
        return;
    }

    Console.Write("Жанр: ");
    string zhanr = Console.ReadLine() ?? "";
    if (zhanr.Trim() == "")
    {
        Console.WriteLine("Жанр пустой.");
        return;
    }

    Console.Write("Оценка (1-10): ");
    if (!int.TryParse(Console.ReadLine(), out int ball) || ball < 1 || ball > 10)
    {
        Console.WriteLine("Оценка от 1 до 10 должна быть.");
        return;
    }

    filmi.Add(name.Trim());
    zhanri.Add(zhanr.Trim());
    ocenki.Add(ball);
    Console.WriteLine("Готово, фильм в списке.");
}

void Spisok()
{
    if (filmi.Count == 0)
    {
        Console.WriteLine("Пока пусто.");
        return;
    }

    Console.WriteLine("Просмотрено:");
    for (int i = 0; i < filmi.Count; i++)
    {
        Console.WriteLine($"{i + 1} {filmi[i]} - {ocenki[i]}/10");
    }
    Console.WriteLine($"Всего: {filmi.Count}");
}

void Info()
{
    Spisok();
    if (filmi.Count == 0) return;

    Console.Write("Какой номер открыть: ");
    if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > filmi.Count)
    {
        Console.WriteLine("Нет такого номера.");
        return;
    }

    int idx = n - 1;
    Console.WriteLine($"Фильм: {filmi[idx]}");
    Console.WriteLine($"Жанр: {zhanri[idx]}");
    Console.WriteLine($"Оценка: {ocenki[idx]}");
}

void Udalit()
{
    Spisok();
    if (filmi.Count == 0) return;

    Console.Write("Какой номер удалить: ");
    if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > filmi.Count)
    {
        Console.WriteLine("Нет такого номера.");
        return;
    }

    int idx = n - 1;
    string ud = filmi[idx];
    filmi.RemoveAt(idx);
    zhanri.RemoveAt(idx);
    ocenki.RemoveAt(idx);
    Console.WriteLine($"Удалил: {ud}");
}