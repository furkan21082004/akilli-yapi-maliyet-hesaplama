using Microsoft.Maui.Controls;

namespace AkilliYapiHesaplama.Views
{
    public partial class HomePage : ContentPage
    {
        public HomePage()
        {
            InitializeComponent();
        }

        private async void YeniHesaplama_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new YeniHesaplamaPage());
        }

        private async void Raporlar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RaporlarPage());
        }

        private async void Ayarlar_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AyarlarPage());
        }
    }
}