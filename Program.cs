using System;

namespace LIBRARYMANAGEMENTSYSTEM;

public class Program

{


   public static void Main(string[] args)
    {
        var library = new Library();
        var book1 = new Book(1, "The Great Gatsby", 1925, "F. Scott Fitzgerald");
        var book2 = new Book(2, "To Kill a Mockingbird", 1960, "Harper Lee");
        var user1 = new User(1, "Tom", "tom@example.com");

        library.AddBook(book1);
        library.AddBook(book2);
        library.RegisterUser(user1);
        System.Console.WriteLine("Books in the library:");
        library.DisplayBooks();
        System.Console.WriteLine("\n Users in the library:");
        library.DisplayUsers();
        
        var books = library.SearchBooks("Kill");
            Console.WriteLine("\nMatching Books:");
            foreach (var book in books)
            {
                Console.WriteLine(book);
            }
          System.Console.WriteLine("\nThe Book is \n"+library.GetBooksById(1));

            library.BorrowBook(1, 1);
            Console.WriteLine("\n Book borrowed successfully.");
            Console.WriteLine("\nUpdated Book is :");
            Console.WriteLine(library.GetBooksById(1));


            Console.WriteLine("\n Returning the book :");
            library.ReturnBook(1,1);
            Console.WriteLine("\n Return of Book Success is :");
            Console.WriteLine(library.GetBooksById(1));

    }


}
