using System;

namespace LIBRARYMANAGEMENTSYSTEM;

public class Book

{
   public int Id { get; private set; }
   public String? Title { get; private set; }
   public String? Author{ get; private set; }
   public int Year { get; private set; }
   public bool IsBorrowed { get; private set; }
   public Book(int id, String title,int year,String author)
    {
        this.Id = id;
        this.Title = title;
        this.Author = author;
        this.Year = year;
        this.IsBorrowed = false;
    }


    public override string ToString()
    {
        return $"Id: {Id}, Title: {Title}, Author: {Author}, Year: {Year}, IsBorrowed: {IsBorrowed}";
    }

    public void Borrow()
    {
        if (IsBorrowed)
        {
            throw new InvalidOperationException("The book is already Borrowed");
        }

        IsBorrowed = true;
    }

     public void Return()
    {
        if (!IsBorrowed)
        {
            throw new InvalidOperationException("Book is not borrowed.");
        }

        IsBorrowed = false;
}



}
