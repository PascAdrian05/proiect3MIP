using Shop.Data;

namespace Shop.App;

public partial class GestionareProduct : ContentPage
{
    Product prod;
    List<Category> categoriiDisponibile;

    public GestionareProduct(Product produsSelectat)
    {
        InitializeComponent();
        prod = produsSelectat;
        
        
        categoriiDisponibile = App.categoryService.afisareCategory();
        PckCategory.ItemsSource = categoriiDisponibile;

        if (prod != null)
        {
            EntName.Text = prod.name; 
            EntPrice.Text = prod.Price.ToString(); 
            EntStock.Text = prod.Stock.ToString();

            if (prod.CategoryId > 0)
            {
                PckCategory.SelectedItem = categoriiDisponibile.FirstOrDefault(c => c.Id == prod.CategoryId);
            }
        }
    }

public async void OnSaveClicked(object sender, EventArgs e)
{
    string nume = EntName.Text;
    
   
    if ((!string.IsNullOrEmpty(nume)) && (PckCategory.SelectedItem != null) && (float.TryParse(EntPrice.Text, out var pret) && pret > 0))
    {
        bool verif = false;
        
        var x = await App.productService.GetAllAsync(null, null);

        for (int i = 0; i < x.Count; i++)
        {
            if (x[i].name.Equals(nume) && (prod == null || x[i].Id != prod.Id))
            {
                verif = true;
                break;
            }
        }

        if (verif == false)
        {
            var categorieSelectata = PckCategory.SelectedItem as Category;
            
          
            
            int stoc = 0;
            int.TryParse(EntStock.Text, out stoc);

            if (prod != null)
            {
                prod.name = nume;
                prod.CategoryId = categorieSelectata.Id;
                prod.Price = pret; 
                prod.Stock = stoc;

                await App.productService.UpdateAsync(prod);
            }
            else
            {
                var produsNou = new Product
                {
                    name = nume,
                    CategoryId = categorieSelectata.Id,
                    Price = pret, 
                    Stock = stoc
                };
                await App.productService.AddAsync(produsNou);
            }

            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Eroare", "Exista deja un produs cu acest nume", "OK");
        }
    }
    else
    {
       
        await DisplayAlert("Eroare", "Completeaza numele, alege o categorie si asigura-te ca pretul este valid (>0)", "OK");
    }
}

    public async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}