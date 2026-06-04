using Microsoft.Maui.Controls;

namespace AkilliYapiHesaplama.Views;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(1500);

        await Navigation.PushAsync(new HomePage());
    }
}