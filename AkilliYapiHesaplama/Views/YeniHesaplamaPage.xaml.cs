using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Views
{
    public partial class YeniHesaplamaPage : ContentPage
    {
        private string secilenYapiTuru = "Villa";

        public YeniHesaplamaPage()
        {
            InitializeComponent();
        }

        private async void Geri_Clicked(object sender, TappedEventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void Villa_Clicked(object sender, TappedEventArgs e)
        {
            secilenYapiTuru = "Villa";
            SecimiGuncelle("Villa");
        }

        private void Apartman_Clicked(object sender, TappedEventArgs e)
        {
            secilenYapiTuru = "Apartman";
            SecimiGuncelle("Apartman");
        }

        private void TicariBina_Clicked(object sender, TappedEventArgs e)
        {
            secilenYapiTuru = "Ticari Bina";
            SecimiGuncelle("Ticari Bina");
        }

        private async void DevamEt_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(secilenYapiTuru))
            {
                await DisplayAlert("Uyarý", "Lütfen bir yapý türü seçin.", "Tamam");
                return;
            }

            var projectData = new ProjectCalculationData
            {
                BuildingType = secilenYapiTuru
            };

            await Navigation.PushAsync(new TemelBilgilerPage(projectData));
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            SecimiGuncelle(secilenYapiTuru);
        }

        private void SecimiGuncelle(string secim)
        {
            if (VillaCard == null ||
                ApartmanCard == null ||
                TicariCard == null ||
                VillaCheck == null ||
                ApartmanCheck == null ||
                TicariCheck == null)
            {
                return;
            }

            VillaCard.Stroke = Color.FromArgb("#ECECEC");
            VillaCard.StrokeThickness = 1;
            VillaCheck.IsVisible = false;

            ApartmanCard.Stroke = Color.FromArgb("#ECECEC");
            ApartmanCard.StrokeThickness = 1;
            ApartmanCheck.IsVisible = false;

            TicariCard.Stroke = Color.FromArgb("#ECECEC");
            TicariCard.StrokeThickness = 1;
            TicariCheck.IsVisible = false;

            if (secim == "Villa")
            {
                VillaCard.Stroke = Color.FromArgb("#FF8303");
                VillaCard.StrokeThickness = 2;
                VillaCheck.IsVisible = true;
            }
            else if (secim == "Apartman")
            {
                ApartmanCard.Stroke = Color.FromArgb("#FF8303");
                ApartmanCard.StrokeThickness = 2;
                ApartmanCheck.IsVisible = true;
            }
            else if (secim == "Ticari Bina")
            {
                TicariCard.Stroke = Color.FromArgb("#FF8303");
                TicariCard.StrokeThickness = 2;
                TicariCheck.IsVisible = true;
            }
        }
    }
}