using System.Collections.ObjectModel;
using System.Globalization;
using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Views;

public partial class SonucPage : ContentPage
{
    private readonly ProjectCalculationData _projectData;

    public ObservableCollection<CostItem> CostItems { get; set; }
    public ObservableCollection<CostItem> SelectedMaterialCostItems { get; set; }

    private double laborPercent;

    public SonucPage(ProjectCalculationData projectData)
    {
        InitializeComponent();

        _projectData = projectData;

        CostItems = new ObservableCollection<CostItem>();
        SelectedMaterialCostItems = new ObservableCollection<CostItem>();

        BindingContext = this;

        PrepareCalculationData();
        PrepareSelectedMaterialCostItems();
        LoadPageData();
        CalculateTotals();
    }

    private void PrepareCalculationData()
    {
        CostItems.Add(new CostItem("Beton", _projectData.ConcreteAmount, "m³"));
        CostItems.Add(new CostItem("Demir", _projectData.IronAmount, "ton"));
        CostItems.Add(new CostItem("Tuğla / Briket", _projectData.BrickAmount, "adet"));
        CostItems.Add(new CostItem("Çimento", _projectData.CementAmount, "torba"));
        CostItems.Add(new CostItem("Kum", _projectData.SandAmount, "m³"));
        CostItems.Add(new CostItem("Boya", _projectData.PaintAmount, "litre"));

        CostItems.Add(new CostItem("Kapı", _projectData.DoorCount, "adet"));
        CostItems.Add(new CostItem("Pencere", _projectData.WindowCount, "adet"));
        CostItems.Add(new CostItem("Zemin Kaplama", _projectData.FloorCoveringArea, "m²"));
        CostItems.Add(new CostItem("Tavan Sistemi", _projectData.CeilingArea, "m²"));
        CostItems.Add(new CostItem("Dış Cephe", _projectData.ExteriorFacadeArea, "m²"));
        CostItems.Add(new CostItem("Çatı Sistemi", _projectData.RoofArea, "m²"));
        CostItems.Add(new CostItem("Elektrik ve Aydınlatma", _projectData.ElectricalArea, "m²"));
        CostItems.Add(new CostItem("Sıhhi Tesisat", _projectData.PlumbingPointCount, "nokta"));
        CostItems.Add(new CostItem("Isıtma / Soğutma", _projectData.HeatingCoolingArea, "m²"));
        CostItems.Add(new CostItem("Akıllı Ev Teknolojileri", _projectData.SmartHomePointCount, "nokta"));
        CostItems.Add(new CostItem("Güvenlik Sistemleri", _projectData.SecurityPointCount, "nokta"));
        CostItems.Add(new CostItem("Mutfak", _projectData.KitchenArea, "m²"));
        CostItems.Add(new CostItem("Banyo", _projectData.BathroomArea, "m²"));
        CostItems.Add(new CostItem("Bahçe / Peyzaj", _projectData.LandscapeArea, "m²"));
    }

    private void PrepareSelectedMaterialCostItems()
    {
        if (_projectData.SelectedMaterials == null || _projectData.SelectedMaterials.Count == 0)
            return;

        foreach (var material in _projectData.SelectedMaterials)
        {
            SelectedMaterialCostItems.Add(
                new CostItem($"{material.Key}: {material.Value}", 1, "adet")
            );
        }
    }

    private void LoadPageData()
    {
        TitleLabel.Text = "Hesaplama Sonucu";

        QualityBadgeLabel.Text = $"{_projectData.SelectedQuality} Kalite";
        BuildingImage.Source = GetBuildingImageSource();

        BuildingTypeLabel.Text = _projectData.BuildingType;
        AreaLabel.Text = $"{_projectData.Area:N0} m²";
        FloorCountLabel.Text = $"{_projectData.FloorCount} kat";

        BedroomLabel.Text = $"{_projectData.BedroomCount} oda";
        LivingRoomLabel.Text = $"{_projectData.LivingRoomCount} salon";
        KitchenLabel.Text = $"{_projectData.KitchenCount} mutfak";
        BathroomLabel.Text = $"{_projectData.BathroomCount} banyo";
        DoorWindowLabel.Text = $"{_projectData.DoorCount} kapı / {_projectData.WindowCount} pencere";

        laborPercent = GetDefaultLaborPercent();
        LaborPercentEntry.Text = laborPercent.ToString("0");
    }

    private string GetBuildingImageSource()
    {
        string buildingType = _projectData.BuildingType ?? "";

        if (buildingType.Contains("Villa", StringComparison.OrdinalIgnoreCase))
            return "step1_assets/villa.png";

        if (buildingType.Contains("Ticari", StringComparison.OrdinalIgnoreCase) ||
            buildingType.Contains("Commercial", StringComparison.OrdinalIgnoreCase))
            return "step1_assets/commercial.png";

        if (buildingType.Contains("Apartman", StringComparison.OrdinalIgnoreCase))
            return "step1_assets/apartments.png";

        return "step1_assets/house_main.png";
    }

    private double GetDefaultLaborPercent()
    {
        return _projectData.SelectedQuality switch
        {
            "Ekonomik" => 20,
            "Standart" => 30,
            "Premium" => 40,
            _ => 30
        };
    }

    private void OnUnitPriceChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is Entry entry && entry.BindingContext is CostItem item)
        {
            if (double.TryParse(
                    e.NewTextValue?.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out double price))
            {
                item.UnitPrice = price;
            }
            else
            {
                item.UnitPrice = 0;
            }

            CalculateTotals();
        }
    }

    private void OnLaborPercentChanged(object sender, TextChangedEventArgs e)
    {
        if (double.TryParse(
                e.NewTextValue?.Replace(",", "."),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out double percent))
        {
            laborPercent = percent;
        }
        else
        {
            laborPercent = 0;
        }

        CalculateTotals();
    }

    private void CalculateTotals()
    {
        double materialTotal = CostItems.Sum(x => x.TotalPrice);
        double selectedMaterialTotal = SelectedMaterialCostItems.Sum(x => x.TotalPrice);

        double totalMaterialCost = materialTotal + selectedMaterialTotal;
        double laborTotal = totalMaterialCost * laborPercent / 100;
        double generalTotal = totalMaterialCost + laborTotal;

        _projectData.MaterialCost = totalMaterialCost;
        _projectData.LaborCost = laborTotal;
        _projectData.TotalCost = generalTotal;

        MaterialTotalLabel.Text = FormatPrice(totalMaterialCost);
        LaborTotalLabel.Text = FormatPrice(laborTotal);
        GeneralTotalLabel.Text = FormatPrice(generalTotal);

        UpdateHeroTotal(generalTotal);
        UpdateQualityComparison(generalTotal);
    }

    private void UpdateHeroTotal(double value)
    {
        string formattedValue = FormatPrice(value);
        HeroTotalLabel.Text = formattedValue;

        int length = formattedValue.Length;

        if (length <= 8)
            HeroTotalLabel.FontSize = 38;
        else if (length <= 10)
            HeroTotalLabel.FontSize = 34;
        else if (length <= 12)
            HeroTotalLabel.FontSize = 30;
        else
            HeroTotalLabel.FontSize = 27;
    }

    private void UpdateQualityComparison(double generalTotal)
    {
        string selectedQuality = _projectData.SelectedQuality ?? "Standart";

        double economicTotal;
        double standardTotal;
        double premiumTotal;

        if (selectedQuality == "Ekonomik")
        {
            economicTotal = generalTotal;
            standardTotal = generalTotal * 1.18;
            premiumTotal = generalTotal * 1.38;
        }
        else if (selectedQuality == "Premium")
        {
            economicTotal = generalTotal * 0.72;
            standardTotal = generalTotal * 0.85;
            premiumTotal = generalTotal;
        }
        else
        {
            economicTotal = generalTotal * 0.85;
            standardTotal = generalTotal;
            premiumTotal = generalTotal * 1.18;
        }

        EconomicCompareLabel.Text = FormatPrice(economicTotal);
        StandardCompareLabel.Text = FormatPrice(standardTotal);
        PremiumCompareLabel.Text = FormatPrice(premiumTotal);
    }

    private string FormatPrice(double value)
    {
        return value.ToString("N0", new CultureInfo("tr-TR")) + " ₺";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnReportClicked(object sender, EventArgs e)
    {
        CalculateTotals();

        await Navigation.PushAsync(new RaporPage(_projectData));
    }
}