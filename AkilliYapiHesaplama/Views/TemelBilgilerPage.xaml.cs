using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Views
{
    public partial class TemelBilgilerPage : ContentPage
    {
        private readonly ProjectCalculationData _projectData;
        private int katSayisi = 2;

        public TemelBilgilerPage(ProjectCalculationData projectData)
        {
            InitializeComponent();

            _projectData = projectData;

            KatSayisiLabel.Text = katSayisi.ToString();
        }

        private async void Geri_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void KatAzalt_Clicked(object sender, EventArgs e)
        {
            if (katSayisi > 1)
            {
                katSayisi--;
                KatSayisiLabel.Text = katSayisi.ToString();
            }
        }

        private void KatArtir_Clicked(object sender, EventArgs e)
        {
            if (katSayisi < 50)
            {
                katSayisi++;
                KatSayisiLabel.Text = katSayisi.ToString();
            }
        }

        private async void DevamEt_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(InsaatAlaniEntry.Text))
            {
                await DisplayAlert("Eksik Bilgi", "Lütfen toplam inþaat alanýný girin.", "Tamam");
                return;
            }

            if (string.IsNullOrWhiteSpace(ArsaAlaniEntry.Text))
            {
                await DisplayAlert("Eksik Bilgi", "Lütfen arsa alanýný girin.", "Tamam");
                return;
            }

            if (!double.TryParse(
                    InsaatAlaniEntry.Text.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double insaatAlani))
            {
                await DisplayAlert("Hatalý Deðer", "Ýnþaat alaný sayýsal bir deðer olmalýdýr.", "Tamam");
                return;
            }

            if (!double.TryParse(
                    ArsaAlaniEntry.Text.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double arsaAlani))
            {
                await DisplayAlert("Hatalý Deðer", "Arsa alaný sayýsal bir deðer olmalýdýr.", "Tamam");
                return;
            }

            if (insaatAlani <= 0 || arsaAlani <= 0)
            {
                await DisplayAlert("Hatalý Deðer", "Alan deðerleri 0'dan büyük olmalýdýr.", "Tamam");
                return;
            }

            if (insaatAlani > arsaAlani)
            {
                await DisplayAlert(
                    "Alan Kontrolü",
                    "Toplam inþaat alaný, arsa alanýndan büyük olamaz. Lütfen deðerleri kontrol edin.",
                    "Tamam");
                return;
            }

            _projectData.Area = insaatAlani;
            _projectData.LandArea = arsaAlani;
            _projectData.FloorCount = katSayisi;

            await Navigation.PushAsync(new YapiOzellikleriPage(_projectData));
        }
    }
}