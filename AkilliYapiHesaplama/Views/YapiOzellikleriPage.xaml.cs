using Microsoft.Maui.Controls;
using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Views
{
    public partial class YapiOzellikleriPage : ContentPage
    {
        private readonly ProjectCalculationData _projectData;

        // Bu deðerler tek kat için girilir
        private int odaSayisi = 3;
        private int banyoSayisi = 1;
        private int kapiSayisi = 5;
        private int pencereSayisi = 4;

        public YapiOzellikleriPage(ProjectCalculationData projectData)
        {
            InitializeComponent();

            _projectData = projectData;

            DegerleriGuncelle();
        }

        private async void Geri_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void OdaAzalt_Clicked(object sender, EventArgs e)
        {
            if (odaSayisi > 0)
                odaSayisi--;

            DegerleriGuncelle();
        }

        private void OdaArtir_Clicked(object sender, EventArgs e)
        {
            odaSayisi++;
            DegerleriGuncelle();
        }

        private void BanyoAzalt_Clicked(object sender, EventArgs e)
        {
            if (banyoSayisi > 0)
                banyoSayisi--;

            DegerleriGuncelle();
        }

        private void BanyoArtir_Clicked(object sender, EventArgs e)
        {
            banyoSayisi++;
            DegerleriGuncelle();
        }

        private void KapiAzalt_Clicked(object sender, EventArgs e)
        {
            if (kapiSayisi > 0)
                kapiSayisi--;

            DegerleriGuncelle();
        }

        private void KapiArtir_Clicked(object sender, EventArgs e)
        {
            kapiSayisi++;
            DegerleriGuncelle();
        }

        private void PencereAzalt_Clicked(object sender, EventArgs e)
        {
            if (pencereSayisi > 0)
                pencereSayisi--;

            DegerleriGuncelle();
        }

        private void PencereArtir_Clicked(object sender, EventArgs e)
        {
            pencereSayisi++;
            DegerleriGuncelle();
        }

        private void DegerleriGuncelle()
        {
            OdaSayisiLabel.Text = odaSayisi.ToString();
            BanyoSayisiLabel.Text = banyoSayisi.ToString();
            KapiSayisiLabel.Text = kapiSayisi.ToString();
            PencereSayisiLabel.Text = pencereSayisi.ToString();
        }

        private async void DevamEt_Clicked(object sender, EventArgs e)
        {
            int katSayisi = _projectData.FloorCount;

            if (katSayisi <= 0)
                katSayisi = 1;

            // Kullanýcýnýn bu sayfada girdiði deðerler tek kat içindir.
            // Sonuç ekranýnda toplam yapý ihtiyacý için kat sayýsý ile çarpýlýr.
            _projectData.BedroomCount = odaSayisi * katSayisi;
            _projectData.BathroomCount = banyoSayisi * katSayisi;
            _projectData.DoorCount = kapiSayisi * katSayisi;
            _projectData.WindowCount = pencereSayisi * katSayisi;

            // Her katta 1 salon ve 1 mutfak olduðu varsayýlýr.
            _projectData.LivingRoomCount = katSayisi;
            _projectData.KitchenCount = katSayisi;

            await Navigation.PushAsync(
                new KaliteSecimiPage(_projectData)
            );
        }
    }
}