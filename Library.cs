using System;

namespace LIBRARYMANAGEMENTSYSTEM;

public class Library

{
    private List<Book> Books { get; set; }
    private List<User> Users { get; set; }

    public Library()
    {
        this.Books = new List<Book>();
        this.Users = new List<User>();
    }

    public void AddBook(Book book)
    {
        if(book == null)
        {
            throw new ArgumentNullException("Book cannot be null");
        }
        Books.Add(book);
        
    }

    public void RegisterUser(User user)
    {
        if(user == null)
        {
            throw new ArgumentNullException("User cannot be null");
        }
        Users.Add(user);
    }
    public void DisplayBooks()
    {
        foreach(var book in Books)
        {
            System.Console.WriteLine(book);
        }
        
    }

    public void DisplayUsers()
    {
        foreach(var user in Users)
        {
            System.Console.WriteLine(user);
        }
    }

public List<Book> SearchBooks(string title)
{
    if (title == null)
    {
        throw new ArgumentNullException(nameof(title));
    }

    return Books
        .Where(book => book.Title?.Contains(title) ?? false)
        .ToList();
}

    public Book? GetBooksById(int Id)
    {
        return Books.FirstOrDefault(book => book.Id == Id);
    }


    public void BorrowBook(int userId, int bookId)
    {
        var user = Users.FirstOrDefault(user => user.Id == userId);
        var book = Books.FirstOrDefault(book => book.Id == bookId);

        if(user == null)
        {
            throw new InvalidOperationException("The user not found");
        }

        if(book == null)
        {
             throw new InvalidOperationException("The book not found");
        }

        book.Borrow();
        user.BorrowedBooks.Add(book);

    }

    public void ReturnBook(int userId, int bookId)
    {
        var user = Users.FirstOrDefault(u => u.Id == userId);
        var book = Books.FirstOrDefault(b => b.Id == bookId);

        if(user == null)
        {
            System.Console.WriteLine("The user is not Found");
        }
        if(book == null)
        {
            System.Console.WriteLine("The book is not Found");
        }
        if (!user.BorrowedBooks.Contains(book))
        {
            throw new InvalidOperationException("User has not borrowed this book.");
        }
        book.Return();
        user.BorrowedBooks.Remove(book);
        
    }





}
