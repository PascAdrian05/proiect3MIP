namespace Shop.App;


public partial class ManagementShop : ContentPage
{
   
    public ManagementShop()
    {
        InitializeComponent();
        
    }
    public async void OnCategoriesClicked(object sender,EventArgs e)
    {
        await Navigation.PushAsync(new ManagementCategory());
    }
    public async void OnProductsClicked(object sender,EventArgs e)
    {
        await Navigation.PushAsync(new ManagementProduct());
    }
}