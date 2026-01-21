using Shop.Data;

namespace Shop.App;

public partial class ManagementProduct : ContentPage
{
    private int? _selectedCategoryId = null;

    public ManagementProduct()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        IncarcaCategoriile();
        await IncarcaProduse();
    }

    private void IncarcaCategoriile()
    {
        var categories = App.categoryService.afisareCategory();
        PckCategoryFilter.ItemsSource = categories;
    }

    private async Task IncarcaProduse()
    {
        string searchText = SrcSearch.Text;
        var products = await App.productService.GetAllAsync(searchText, _selectedCategoryId);

        ProductsCollection.ItemsSource = null;
        ProductsCollection.ItemsSource = products;
    }

    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        await IncarcaProduse();
    }

    private async void OnCategoryChanged(object sender, EventArgs e)
    {
        if (PckCategoryFilter.SelectedItem is Category category)
        {
            _selectedCategoryId = category.Id;
        }
        else
        {
            _selectedCategoryId = null;
        }
        await IncarcaProduse();
    }

    private async void OnResetFiltersClicked(object sender, EventArgs e)
    {
        SrcSearch.Text = string.Empty;
        PckCategoryFilter.SelectedItem = null;
        _selectedCategoryId = null;
        await IncarcaProduse();
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new GestionareProduct(null));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var product = button.CommandParameter as Product;
        await Navigation.PushAsync(new GestionareProduct(product));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var product = button.CommandParameter as Product;

        bool confirm = await DisplayAlert("Stergere", $"Sigur stergi {product.name}?", "DA", "NU");
        if (confirm)
        {
            await App.productService.DeleteAsync(product.Id);
            await IncarcaProduse();
        }
    }
}