using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Views;

public partial class KaliteSecimiPage : ContentPage
{
    private readonly ProjectCalculationData _projectData;
    private string selectedQuality = "Standart";

    public KaliteSecimiPage(ProjectCalculationData projectData)
    {
        InitializeComponent();

        _projectData = projectData;

        selectedQuality = _projectData.SelectedQuality;
        SelectCard(selectedQuality);
    }

    private void ResetCards()
    {
        EconomicCard.Stroke = Color.FromArgb("#D9C7A5");
        StandardCard.Stroke = Color.FromArgb("#D9C7A5");
        PremiumCard.Stroke = Color.FromArgb("#D9C7A5");

        EconomicCard.StrokeThickness = 1.5;
        StandardCard.StrokeThickness = 1.5;
        PremiumCard.StrokeThickness = 1.5;

        EcoCheck.IsVisible = false;
        StandardCheck.IsVisible = false;
        PremiumCheck.IsVisible = false;
    }

    private void SelectCard(string quality)
    {
        ResetCards();

        selectedQuality = quality;
        _projectData.SelectedQuality = quality;

        if (quality == "Ekonomik")
        {
            EconomicCard.Stroke = Color.FromArgb("#FF8303");
            EconomicCard.StrokeThickness = 2.5;
            EcoCheck.IsVisible = true;
        }
        else if (quality == "Standart")
        {
            StandardCard.Stroke = Color.FromArgb("#FF8303");
            StandardCard.StrokeThickness = 2.5;
            StandardCheck.IsVisible = true;
        }
        else if (quality == "Premium")
        {
            PremiumCard.Stroke = Color.FromArgb("#FF8303");
            PremiumCard.StrokeThickness = 2.5;
            PremiumCheck.IsVisible = true;
        }
    }

    private void EconomicTapped(object sender, EventArgs e)
    {
        SelectCard("Ekonomik");
    }

    private void StandardTapped(object sender, EventArgs e)
    {
        SelectCard("Standart");
    }

    private void PremiumTapped(object sender, EventArgs e)
    {
        SelectCard("Premium");
    }

    private async void Geri_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void DevamEt_Clicked(object sender, EventArgs e)
    {
        _projectData.SelectedQuality = selectedQuality;

        await Navigation.PushAsync(
            new MalzemeOzellestirmePage(_projectData)
        );
    }
}