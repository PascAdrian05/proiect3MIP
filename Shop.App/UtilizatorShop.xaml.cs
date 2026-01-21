using Shop.Data;

namespace Shop.App;

public partial class UtilizatorShop : ContentPage
{
    private int? _selectedCategoryId = null;

    public UtilizatorShop()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        IncarcaCategorii();
        await IncarcaProduse();
    }

    
    private void IncarcaCategorii()
    {
        var categorii = App.categoryService.afisareCategory();
        
    
        var listaCompleta = new List<Category>();
        listaCompleta.Add(new Category { Id = -1, Name = "Toate" });
        listaCompleta.AddRange(categorii);

        PckCategoryFilter.ItemsSource = listaCompleta;
    }

    
    private async Task IncarcaProduse()
    {
        string text = SrcSearch.Text;
        
        
        int? filtruCat = (_selectedCategoryId != null && _selectedCategoryId > 0) ? _selectedCategoryId : null;

        
        var produse = await App.productService.GetAllAsync(text, filtruCat);

        ProductsCollection.ItemsSource = null;
        ProductsCollection.ItemsSource = produse;
    }

    
    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        await IncarcaProduse();
    }

    private async void OnCategoryChanged(object sender, EventArgs e)
    {
        if (PckCategoryFilter.SelectedItem is Category cat)
        {
            _selectedCategoryId = cat.Id;
        }
        await IncarcaProduse();
    }

    
    private async void OnBuyClicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var produs = btn.CommandParameter as Product;

        if (produs == null) return;

        if (produs.Stock > 0)
        {
            bool confirma = await DisplayAlert("Confirmare", $"Vrei să cumperi {produs.name} la prețul de {produs.Price} lei?", "DA", "NU");
            
            if (confirma)
            {
                // Scădem stocul
                produs.Stock = produs.Stock - 1;

                // Actualizăm în baza de date
                await App.productService.UpdateAsync(produs);

                await DisplayAlert("Succes", "Produs achiziționat! Mulțumim.", "OK");
                
                // Reîmprospătăm lista ca să se vadă stocul nou
                await IncarcaProduse();
            }
        }
        else
        {
            await DisplayAlert("Stoc Epuizat", "Ne pare rău, acest produs nu mai este pe stoc.", "OK");
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        
        await Navigation.PopToRootAsync();
    }
}