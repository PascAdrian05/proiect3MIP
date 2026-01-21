using System.Collections;
using System.Data;
using Microsoft.EntityFrameworkCore;
using Shop.Data; 

public class ProductService
{

    public async Task<List<Product>> GetAllAsync(string? searchText, int? categoryId)
    {
        using var db = new AppDbContext();

        
        var query = db.Products.Include(p => p.Category).AsQueryable();

        
        if (!string.IsNullOrEmpty(searchText))
        {
            
            query = query.Where(p => p.name.Contains(searchText));
        }

        
        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

      
        return await query.ToListAsync();
    }

    
    public async Task<Product?> GetByIdAsync(int id)
    {
        using var db = new AppDbContext();
        return await db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    
    public async Task AddAsync(Product product)
    {
        using var db = new AppDbContext();
        
        
        await db.Products.AddAsync(product);
        await db.SaveChangesAsync();
    }

    
    public async Task UpdateAsync(Product productModificat)
    {
        using var db = new AppDbContext();
        
        
        var produsVechi = await db.Products.FirstOrDefaultAsync(p => p.Id == productModificat.Id);

        if (produsVechi != null)
        {
            
            produsVechi.name = productModificat.name;
            produsVechi.Price = productModificat.Price;
            produsVechi.Stock = productModificat.Stock;
            produsVechi.CategoryId = productModificat.CategoryId;

            await db.SaveChangesAsync();
        }
    }

    
    public async Task DeleteAsync(int id)
    {
        using var db = new AppDbContext();
        var product = await db.Products.FirstOrDefaultAsync(p => p.Id == id);

        if (product != null)
        {
            db.Products.Remove(product);
            await db.SaveChangesAsync();
        }
    }
}