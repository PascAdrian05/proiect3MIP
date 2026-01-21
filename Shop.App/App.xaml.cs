using Microsoft.Extensions.DependencyInjection;

namespace Shop.App;

public partial class App : Application
{
	public static UserService userService { get; private set; }
	public static CategoryService categoryService{get;private set;}
	public static ProductService productService{get;private set;}
	public App()
	{
		InitializeComponent();
		userService=new UserService();
		categoryService=new CategoryService();
		productService=new ProductService();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new AppShell());
	}
}