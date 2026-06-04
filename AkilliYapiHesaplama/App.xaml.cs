using Microsoft.Maui.Controls;
using AkilliYapiHesaplama.Views;

namespace AkilliYapiHesaplama;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        var navigationPage = new NavigationPage(new SplashPage());

        NavigationPage.SetHasNavigationBar(navigationPage.CurrentPage, false);

        navigationPage.BarBackgroundColor = Colors.Transparent;
        navigationPage.BarTextColor = Colors.Transparent;

        MainPage = navigationPage;
    }
}