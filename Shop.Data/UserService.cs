
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
public class UserService
{
   
   public async Task AdaugareAsync(string username, string password, string fullName, string role, bool isActive)
{
   

    
    byte[] saltBytes = new byte[16];
    using (var rng = RandomNumberGenerator.Create())
    {
        rng.GetBytes(saltBytes);
    }

    
    string saltString = Convert.ToBase64String(saltBytes);
    string hashString;

    #pragma warning disable SYSLIB0060
    using (var algo = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256))
    {
        byte[] hashBytes = algo.GetBytes(32);
        hashString = Convert.ToBase64String(hashBytes);
    }
    #pragma warning restore SYSLIB0060

   

    using var db = new AppDbContext();

    var userNou = new User
    {
        Username = username,
        PasswordHash = hashString,
        PasswordSalt = saltString,
        FullName = fullName,
        Role = role,
        IsActive = isActive
    };

    
    await db.users.AddAsync(userNou);

    
    await db.SaveChangesAsync();
}


public async Task<int> logareCont(string username,string password)
    {
        using var db = new AppDbContext();
        var user= await db.users.FirstOrDefaultAsync(u=>u.Username==username);

         if (user == null)
    {
        Console.WriteLine("Nu exista cont cu acest username");
        return 0;
        
    }

    else if (!user.IsActive)
    {
        Console.WriteLine("Contul este dezactivat");
        return 0;
        
    }
        else
        {
    byte[] saltBytes = Convert.FromBase64String(user.PasswordSalt);

    
    string hashCalculat;
    #pragma warning disable SYSLIB0060
    using (var algo = new Rfc2898DeriveBytes(password,saltBytes,10000,HashAlgorithmName.SHA256))
    {
        byte[] hashBytes = algo.GetBytes(32);
        hashCalculat = Convert.ToBase64String(hashBytes);
    }
    #pragma warning restore SYSLIB0060

    
    if (hashCalculat == user.PasswordHash)
            {
                if (user.Role == "Admin")
                {
                    return 1;
                }
                else if (user.Role == "User")
                {
                    return 2;
                }
                else
                {
                    return 0; 
                }
            }
    else
    {
        Console.WriteLine("Parola Gresita!");
       return 0;
    }
      }
    
   
    }

    public List<User> afisareUtilizator()
    {
        List<User> vect=new List<User>();
        using var db = new AppDbContext();
       foreach(var user in db.users.OrderBy(t => t.Id))
        {
            vect.Add(user);
        }
        return vect;
    }

    public async  Task<bool> stergereUtilizator(int Id)
    {
       using var db = new AppDbContext();
       var user= await db.users.FirstOrDefaultAsync(u=>u.Id==Id);
        if (user != null)
        {
            db.users.Remove(user);
            await db.SaveChangesAsync();
            return true;
        }
        else
        {
          return false;
        }


    }

    public async Task updateUtilizator(int id,string username,string password,string fullName, string role, bool isActive)
    {
        using var db = new AppDbContext();
        var user=await db.users.FirstOrDefaultAsync(u=>u.Id==id);
        if (user != null)
        {
            if (!string.IsNullOrEmpty(password))
            {
                byte[] saltBytes = new byte[16];
    using (var rng = RandomNumberGenerator.Create())
    {
        rng.GetBytes(saltBytes);
    }

    
    string saltString = Convert.ToBase64String(saltBytes);
    string hashString;

    #pragma warning disable SYSLIB0060
    using (var algo = new Rfc2898DeriveBytes(password, saltBytes, 10000, HashAlgorithmName.SHA256))
    {
        byte[] hashBytes = algo.GetBytes(32);
        hashString = Convert.ToBase64String(hashBytes);
    }
    #pragma warning restore SYSLIB0060


    user.PasswordHash=hashString;
    user.PasswordSalt=saltString;



            }
            user.FullName = fullName;
            user.Username=username;
            user.Role=role;
            user.IsActive=isActive;
            await db.SaveChangesAsync();
        }

    }





}