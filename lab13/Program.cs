using System;

Console.WriteLine("Введите строку:");
string input = Console.ReadLine();

if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Строка пуста или содержит только пробелы.");
    return;
}
string[] words = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

if (words.Length < 2)
{
    Console.WriteLine("В строке меньше двух слов — предпоследнего слова нет.");
    return;
}
string penultimateWord = words[words.Length - 2];

Console.WriteLine($"Предпоследнее слово: \"{penultimateWord}\"");