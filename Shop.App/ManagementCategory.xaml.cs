using Shop.Data;
// Asigură-te că ai 'using Shop.App;' dacă CategoryPage e în acel namespace

namespace Shop.App;

public partial class ManagementCategory : ContentPage
{

     List<Category> v;

    public ManagementCategory()
    {
        InitializeComponent();
        
    }

    
    protected override void OnAppearing()
    {
        base.OnAppearing();
        v=App.categoryService.afisareCategory();
        CategoriesCollection.ItemsSource=v;
    }

    public async void OnAddCategoryClicked(object sender,EventArgs e)
    {
       await  Navigation.PushAsync(new GestionareCategorii(null));
        
    }
    public async void OnEditClicked(object sender,EventArgs e)
    {
        var buton = sender as Button;
        var categorySelectat = buton.CommandParameter as Category;
        await Navigation.PushAsync(new GestionareCategorii(categorySelectat));
    }

    public async void OnDeleteClicked(object sender,EventArgs e)
    {
        var buton = sender as Button;
        var categorySelectat = buton.CommandParameter as Category;
         bool confirm = await DisplayAlert("Ștergere", $"Sigur ștergi pe {categorySelectat.Name}?", "DA", "NU");
        if (confirm == true)
        {
            await App.categoryService.deleteCategory(categorySelectat.Id);
            v=App.categoryService.afisareCategory();
            CategoriesCollection.ItemsSource=v;
        }
    }

   

}