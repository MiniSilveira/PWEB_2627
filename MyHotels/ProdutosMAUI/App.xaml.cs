using Microsoft.Extensions.Logging;

namespace MyHotels.Cliente.MAUI;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new MainPage();
    }

}