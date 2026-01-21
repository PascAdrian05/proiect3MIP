
using System.ComponentModel.DataAnnotations.Schema;
public class Product
{
    public int Id{get;set;}
    public string name{get;set;}=string.Empty;
    public float Price{get;set;}
    public int Stock{get;set;}

    public int CategoryId{get;set;}

    [ForeignKey("CategoryId")]
    public Category? Category{get;set;}

}