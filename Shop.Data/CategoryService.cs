using Microsoft.EntityFrameworkCore;

public class CategoryService
{
    public async Task addCategory(string name)
    {
        using var db = new AppDbContext();

        var cat=new Category
        {
            Name=name
        };
        await db.categories.AddAsync(cat);
        await db.SaveChangesAsync();
    }

    public async Task deleteCategory(int id)
    {
        using var db = new AppDbContext();
        var category= await db.categories.FirstOrDefaultAsync(t=>t.Id==id);
        if (category != null)
        {
             db.categories.Remove(category);
             await db.SaveChangesAsync();

        }

    }


    public List<Category> afisareCategory()
    {
        List<Category> vect=new List<Category>();
        using var db=new AppDbContext();
        foreach(var category in db.categories.OrderBy(t => t.Id))
        {
            vect.Add(category);
        }
        return vect;

    }

    public async Task updateCategory(int id,string name)
    {
        using var db = new AppDbContext();
        var user=await db.categories.FirstOrDefaultAsync(u=>u.Id==id);
        if (user != null)
        {
            user.Name=name;
            await db.SaveChangesAsync();
        }
    }

}