using System;
using System.Collections.Generic;

public class Book
{
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }

    // Book constructor
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    // Returns book information
    public string GetInfo()
    {
        return $"Title: {Title}, Author: {Author}, Year: {Year}";
    }
}

public class BookManager
{
    private List<Book> books = new List<Book>(); // List of all books

    // Adds a new book to the list
    public void AddBook(string title, string author, int year)
    {
        books.Add(new Book(title, author, year));
    }

    // Shows all books
    public void ShowAllBooks()
    {
        if (books.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("No books.");
            Console.ResetColor();
            return;
        }

        foreach (var book in books)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(book.GetInfo());
            Console.ResetColor();
        }
    }

    // Finds a book by title (case-insensitive)
    public Book SearchByTitle(string title)
    {
        return books.Find(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
    }
}


class Program
{
    static void Main(string[] args)
    {
        BookManager manager = new BookManager(); // Create manager

        // Menu loop
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n   BOOK MANAGEMENT SYSTEM   ");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("1. Add New Book");
            Console.WriteLine("2. View All Books");
            Console.WriteLine("3. Search Book by Title");
            Console.WriteLine("4. Exit");
            Console.ResetColor();
            Console.Write("Choose an option: ");

            // Check user's choice
            switch (Console.ReadLine())
            {
                case "1": Add(manager); break;
                case "2": manager.ShowAllBooks(); break;
                case "3": Search(manager); break;
                case "4": return;
                default: Console.WriteLine("Invalid."); break;
            }
        }
    }

    // Add a new book
    static void Add(BookManager manager)
    {
        Console.Write("Enter title: ");
        string title = ReadNonEmpty();  // Validated input

        Console.Write("Enter author: ");
        string author = ReadNonEmpty(); // Validated input

        Console.Write("Enter year: ");
        int year = ReadYear();  // Valid year input

        manager.AddBook(title, author, year);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Book added successfully!");
        Console.ResetColor();
    }
    
    // Search for a book by title
    static void Search(BookManager manager)
    {
        Console.Write("Enter title: ");
        string title = ReadNonEmpty();

        Book book = manager.SearchByTitle(title);

        if (book != null)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(book.GetInfo());
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Book not found!");
            Console.ResetColor();
        }
    }

    // Reads text that cannot be empty
    static string ReadNonEmpty()
    {
        while (true)
        {
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
                return s.Trim();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("Field cannot be empty. Try again: ");
            Console.ResetColor();
        }
    }

    // Reads a valid year
    static int ReadYear()
    {
        int currentYear = DateTime.Now.Year;

        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out int year) && year >= 1 && year <= currentYear)
            {
                return year;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write($"Invalid year (1–{currentYear}). Try again: ");
            Console.ResetColor();
        }
    }
} 