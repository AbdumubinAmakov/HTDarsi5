namespace Domain.Models;

public class Course
{
    public int Id{get;set;}
    public string Title {get;set;}=string.Empty;
    public string Description {get;set;}=string.Empty;
    public decimal Fee {get;set;}
    public bool HasDiscount {get;set;}

    public Course()
    {}
    public Course(int id, string title,  string description, decimal fee, bool hasDiscount)
    {
        Id=id;
        Title=title;
        Description=description;
        Fee=fee;
        HasDiscount=hasDiscount;
    }
}
