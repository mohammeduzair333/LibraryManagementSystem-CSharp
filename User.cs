using System;

namespace LIBRARYMANAGEMENTSYSTEM;

public class User

{
   public int Id { get; private set; }
   public String? Name { get; private set; }
   public String? Email{ get; private set; }
   public List<Book>? BorrowedBooks { get; private set; }

   public User(int id, string name, string email)
    {
        this.Id = id;
        this.Name = name;
        this.Email= email;
        this.BorrowedBooks = new List<Book>();
    }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Email: {Email}, BorrowedBooks: {BorrowedBooks?.Count ?? 0}";
    }




}
