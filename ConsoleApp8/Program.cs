using System;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
public class Book
{

    public Book(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
    }
    public static bool operator ==(Book b1, Book b2)
    {
        return b1.Title == b2.Title &&
               b1.Author == b2.Author &&
               b1.Genre == b2.Genre &&
               b1.Year == b2.Year;
    }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    public static bool operator !=(Book b1, Book b2)
    {
        return !(b1 == b2);
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Title, Author, Genre, Year);
    }

    public override string ToString()
    {
        return $"{Title} , {Author} , {Genre} , {Year}";
    }
}
public class BookManager
{
    public int Count => books.Count;

    private List<Book> books = new List<Book>();
    public static BookManager operator +(BookManager manager, Book book)
    {
        manager.books.Add(book);
        return manager;
    }
    public static BookManager operator -(BookManager manager, Book book)
    {
        if (!manager.books.Remove(book))
            throw new Exception("Such a book does not exist");
        return manager;
    }
    public static BookManager operator --(BookManager manager)
    {
        if (manager.books.Count > 0)
            manager.books.RemoveAt(manager.books.Count - 1);
        return manager;
    }
    public Book this[int index]
    {
        get
        {
            if (index < 0 || index >= books.Count)
                throw new IndexOutOfRangeException();
            return books[index];
        }
        set
        {
            if (index < 0 || index >= books.Count)
                throw new IndexOutOfRangeException();
            books[index] = value;
        }
    }
    public void ShowAllBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("The book list is empty");
            return;
        }
        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {books[i]}");
        }
    }
}
class Program
{
    static void Main()
    {
        BookManager manager = new BookManager();

        while (true)
        {
            Console.WriteLine("1. Add a book");
            Console.WriteLine("2. Delete the book");
            Console.WriteLine("3. Delete the last book");
            Console.WriteLine("4. Show all books");
            Console.WriteLine("5. Compare two books");
            Console.WriteLine("6. Exit");
            Console.Write(">> ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Name: ");
                    string title = Console.ReadLine();
                    Console.Write("Author: ");
                    string author = Console.ReadLine();
                    Console.Write("Genre: ");
                    string genre = Console.ReadLine();
                    Console.Write("Year: ");
                    int year = int.Parse(Console.ReadLine());
                    manager += new Book(title, author, genre, year);
                    break;

                case "2":
                    Console.Write("Name of the book to delete: ");
                    string delTitle = Console.ReadLine();
                    Book toDelete = null;
                    for (int i = 0; i < manager.Count; i++)
                    {
                        if (manager[i].Title == delTitle)
                        {
                            toDelete = manager[i];
                            break;
                        }
                    }

                    try
                    {
                        if (toDelete != null)
                            manager -= toDelete;
                        else
                            throw new Exception("Book is not found");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case "3":
                    manager--;
                    Console.WriteLine("The last book has been deleted");
                    break;

                case "4":
                    manager.ShowAllBooks();
                    break;

                case "5":
                    Console.Write("Enter the index of the first book: ");
                    int index1 = Convert.ToInt32(Console.ReadLine()) - 1;
                    Console.Write("Enter the index of the second book: ");
                    int index2 = Convert.ToInt32(Console.ReadLine()) - 1;
                    try
                    {
                        Console.WriteLine(manager[index1] == manager[index2] ? "The books are the same" : "Books are different");
                    }
                    catch
                    {
                        Console.WriteLine("Wrong index");
                    }
                    break;

                case "6":
                    break;

                default:
                    Console.WriteLine("Wrong choise");
                    break;
            }
        }
    }
}
