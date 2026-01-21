using Shop.Data; 

namespace Shop.App;

public partial class LoginPage : ContentPage
{

    public  LoginPage()
    {
        InitializeComponent();
	}
	private async void btn_apasare(object sender, EventArgs e)
	{
		string valUsername=user.Text;
		string valPassword=password.Text;
		int rez=await App.userService.logareCont(valUsername,valPassword);
		if(rez==1){
			await Navigation.PushAsync(new AdminPage());
		}
		else if (rez == 2)
		{
			await Navigation.PushAsync(new UtilizatorShop());
		}
		else{
			await DisplayAlert("Acces Respins", "Utilizator sau parolă incorectă.", "Mai încearcă");
		}
	}
}