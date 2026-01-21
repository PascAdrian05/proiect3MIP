using Microsoft.VisualBasic;
using Shop.Data;

namespace Shop.App;

public partial class GestionareDate : ContentPage
{

    User usr;
    public GestionareDate(User userSelectat )
    {
        usr=userSelectat;
        InitializeComponent();
        if (usr != null)
        {
        EntUsername.Text=usr.Username;
        PckRole.SelectedItem=usr.Role;
        SwIsActive.IsToggled=usr.IsActive;
        EntFullName.Text=usr.FullName;
        }
        
    }

    public async void OnSaveClicked(object sender,EventArgs e)
    {
        string nume=EntUsername.Text;
        if (!nume.Equals(""))
        {
            bool verif=false;
            List<User> x=App.userService.afisareUtilizator();
            for(int i = 0; i < x.Count; i++)
            {
                if (x[i].Username.Equals(nume)&&x[i].Id!=usr.Id)
                {
                    verif=true;
                    break;
                }
            }
            if (verif == false)
            {
                if (usr != null)
                {
                    await  App.userService.updateUtilizator(usr.Id,EntUsername.Text,EntPassword.Text,EntFullName.Text,PckRole.SelectedItem?.ToString(),SwIsActive.IsToggled);
                }
                else
                {
                    await App.userService.AdaugareAsync(EntUsername.Text,EntPassword.Text,EntFullName.Text,PckRole.SelectedItem?.ToString(),SwIsActive.IsToggled);                }
           
    
             await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Acces Respins", "Exista deja cont cu userul acesta", "Mai încearcă");
            }
        }
    }
    public async void OnCancelClicked(object sender,EventArgs e)
    {
        await Navigation.PopAsync();
    }

}