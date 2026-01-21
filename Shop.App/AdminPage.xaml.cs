
using Shop.Data;
namespace Shop.App;


public  partial class AdminPage : ContentPage
{
  
    public AdminPage()
    {
        InitializeComponent();
        
        
    }

    public async void  btnUtilizatori(object sender,EventArgs e)
    {
        
        await Navigation.PushAsync(new UserManagementPage());
    }
    public async void btnProdCat(object sender,EventArgs e)
    {
        await Navigation.PushAsync(new ManagementShop());
    }
}