namespace MyHotels.Cliente.MAUI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new MyHotels.Cliente.MAUI.MainPage();
    }
}