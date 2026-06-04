using Microsoft.Maui.Controls;

namespace AkilliYapiHesaplama.Views
{
    public partial class AyarlarPage : ContentPage
    {
        public AyarlarPage()
        {
            InitializeComponent();
        }

        private async void Geri_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}