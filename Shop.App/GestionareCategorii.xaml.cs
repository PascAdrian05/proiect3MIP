using Shop.Data; // Asigură-te că ai clasa Category aici

namespace Shop.App;

public partial class GestionareCategorii : ContentPage
{
    
   

    private Category _category;
    public GestionareCategorii(Category category)
    {
        InitializeComponent();
        _category=category;
        if (_category != null)
        {
            EntNume.Text=_category.Name;
        }
        
    }


    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string numeIntrodus = EntNume.Text;

        
        if (string.IsNullOrWhiteSpace(numeIntrodus))
        {
            await DisplayAlert("Eroare", "Te rog introdu un nume!", "OK");
            return;
        }

        if (_category != null)
        {
           
             await App.categoryService.updateCategory(_category.Id,numeIntrodus);
            
            await DisplayAlert("Succes", "Categoria a fost modificată!", "OK");
        }
        else
        {
            
             await App.categoryService.addCategory(numeIntrodus);

            await DisplayAlert("Succes", "Categoria a fost creată!", "OK");
        }

        await Navigation.PopAsync();
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}