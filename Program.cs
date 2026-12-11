using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<Reader> readers = new Queue<Reader>();

        readers.Enqueue(new Reader(1, "Иванов Иван Иванович", 101));
        readers.Enqueue(new Reader(2, "Петрова Анна Сергеевна", 102));
        readers.Enqueue(new Reader(3, "Сидоров Алексей Петрович", 103));
        readers.Enqueue(new Reader(4, "Ким Мария Андреевна", 104));
        readers.Enqueue(new Reader(5, "Смирнов Дмитрий Олегович", 105));

        Console.WriteLine("Ожидающие читатели:");

        foreach (Reader reader in readers)
        {
            Console.WriteLine(reader);
        }

        if (readers.Count > 0)
        {
            Console.WriteLine("\nПервый читатель в очереди:");
            Console.WriteLine(readers.Peek());
        }
        else
        {
            Console.WriteLine("\nОчередь читателей пуста.");
        }

        if (readers.Count > 0)
        {
            Reader servedReader = readers.Dequeue();

            Console.WriteLine("\nОбслужен читатель:");
            Console.WriteLine(servedReader);
        }
        else
        {
            Console.WriteLine("\nНет читателей для обслуживания.");
        }

        readers.Enqueue(new Reader(6, "Волкова Елена Викторовна", 106));

        Console.WriteLine("\nОчередь после добавления нового читателя:");

        foreach (Reader reader in readers)
        {
            Console.WriteLine(reader);
        }

        Console.WriteLine($"\nКоличество ожидающих читателей: {readers.Count}");
    }
}
