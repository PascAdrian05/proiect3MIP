using Shop.Data;

namespace Shop.App;


public partial class UserManagementPage: ContentPage
{
 
    List<User> v;
    public UserManagementPage()
    {
        InitializeComponent();
       
        
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        v=App.userService.afisareUtilizator();
        UsersCollection.ItemsSource=v;
       
    }

    public async void OnDeleteClicked(object sender,EventArgs e)
    {
        var buton = sender as Button;
        var userSelectat = buton.CommandParameter as User;
        bool confirm = await DisplayAlert("Ștergere", $"Sigur ștergi pe {userSelectat.Username}?", "DA", "NU");
        if (confirm == true)
        {
            await App.userService.stergereUtilizator(userSelectat.Id);
            v=App.userService.afisareUtilizator();
            UsersCollection.ItemsSource=v;
        }
        
    }
public void OnEditClicked(object sender,EventArgs e)
    {
        var buton = sender as Button;
        var userSelectat = buton.CommandParameter as User;
        Navigation.PushAsync(new GestionareDate(userSelectat));
    }

    public void OnAddUserClicked(object sender,EventArgs e)
    {
        Navigation.PushAsync(new GestionareDate(null));
    }


}