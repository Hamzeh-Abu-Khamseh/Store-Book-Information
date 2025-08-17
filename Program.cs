using System;

public class Program
{
    public static void Main(string[] args)
    {
        Dictionary<string, (string, string)> Books = new Dictionary<string, (string, string)>()
        {
             { "978-3-16-148410-0", ("The Great Gatsby", "F. Scott Fitzgerald") },
            { "978-1-61-729494-5", ("C# in Depth", "Jon Skeet") }
        };

        foreach(var book in Books)
        {
            Console.WriteLine($"ISBN: {book.Key}, Title: {book.Value.Item1}, Author: {book.Value.Item2}");
        }

        Console.ReadKey();
    }
}