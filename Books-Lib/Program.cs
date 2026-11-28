using Books_Lib.db;
using Books_Lib.Models;
using Microsoft.EntityFrameworkCore;

using var db = new dbCon();

Console.WriteLine("=== Book Library (EF Demo) ===");
Console.WriteLine();

var running = true;

while (running)
{
    PrintMenu();
    var choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            ListBooks(db);
            break;
        case "2":
            AddBook(db);
            break;
        case "3":
            UpdateBook(db);
            break;
        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("invalid input try again");
            break;
        
    }
    
    Console.WriteLine();
}

Console.WriteLine("Goodbye");


void PrintMenu()
{
    Console.WriteLine("1) List books");
    Console.WriteLine("2) Add a book");
    Console.WriteLine("3) update copies for a book");
    Console.WriteLine("0) Exit");
    Console.WriteLine("-) Choice");
}

void WriteBook(Book book)
{
    Console.WriteLine($"ID: {book.Id}, Title: {book.Title}, Author Name: {book.AuthorName}, Copies: {book.Copies} ");
}


void ListBooks(dbCon dataBase)
{
    var books =dataBase.Books.AsNoTracking().OrderBy(book => book.Id).ToList();
    if (books.Count == 0)
    {
        Console.WriteLine("Add books first with option 2");
        return;
    }
    
    Console.WriteLine();
    foreach (var book in books)
    {
        WriteBook(book); 
    }
}

void AddBook(dbCon dataBase)
{
    string title = string.Empty;
    string authorName;
    int copies;

    Console.WriteLine("title");
    title = Console.ReadLine()?.Trim() ?? string.Empty;
    
    Console.WriteLine("Author Name");
    authorName = Console.ReadLine()?.Trim() ?? string.Empty;

    Console.Write("Copyies: ");
    copies = Convert.ToInt32(Console.ReadLine()?.Trim());

    var book = new Book
    {
      Title = title,
      AuthorName = authorName,
      Copies = copies  
    };

    dataBase.Books.Add(book);
    dataBase.SaveChanges();
    WriteBook(book);

}

void UpdateBook(dbCon dataBase)
{
    int id;

    Console.Write("Enter ID to update: ");
    id = Convert.ToInt32(Console.ReadLine()?.Trim());

    Book? book = dataBase.Books.Find(id);
    if (book is null)
    {
        Console.WriteLine($"Book with ID {id} was not found.");
        return;
    }

    Console.Write("How many copies: ");
    int copies = Convert.ToInt32(Console.ReadLine()?.Trim());
    book.Copies = copies;
    dataBase.SaveChanges();
    WriteBook(book);
    
}

