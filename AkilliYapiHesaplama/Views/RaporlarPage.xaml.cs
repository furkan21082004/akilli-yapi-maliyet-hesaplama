using System.Collections.ObjectModel;
using AkilliYapiHesaplama.Models;
using AkilliYapiHesaplama.Services;

namespace AkilliYapiHesaplama.Views;

public partial class RaporlarPage : ContentPage
{
    public ObservableCollection<SavedReport> Reports { get; set; } = new();

    public RaporlarPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadReportsAsync();
    }

    private async Task LoadReportsAsync()
    {
        Reports.Clear();

        var reports = await ReportStorageService.GetReportsAsync();

        foreach (var report in reports)
            Reports.Add(report);

        ReportsCollection.ItemsSource = Reports;
    }

    private async void ReportCard_Tapped(object sender, TappedEventArgs e)
    {
        if (sender is not Border border)
            return;

        if (border.BindingContext is not SavedReport report)
            return;

        var projectData = new ProjectCalculationData
        {
            BuildingType = report.BuildingType,
            SelectedQuality = report.SelectedQuality,

            Area = report.Area,
            FloorCount = report.FloorCount,

            BedroomCount = report.BedroomCount,
            LivingRoomCount = report.LivingRoomCount,
            KitchenCount = report.KitchenCount,
            BathroomCount = report.BathroomCount,

            MaterialCost = report.MaterialCost,
            LaborCost = report.LaborCost,
            TotalCost = report.TotalCost
        };

        await Navigation.PushAsync(new RaporPage(projectData));
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}