using System;

namespace Books_Lib.Models;

public class Book
{
    public int Id {get; set;}
    public string Title {get;set;} = string.Empty;
    public string AuthorName {get;set;} = string.Empty;
    public int Copies {get;set;}
}
