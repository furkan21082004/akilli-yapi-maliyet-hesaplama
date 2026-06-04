using System.Collections.ObjectModel;
using System.Linq;
using AkilliYapiHesaplama.Models;
using AkilliYapiHesaplama.Services;

namespace AkilliYapiHesaplama.Views;

public partial class MalzemeOzellestirmePage : ContentPage
{
    public ObservableCollection<MaterialOption> Materials { get; set; }

    private readonly ProjectCalculationData _projectData;

    public MalzemeOzellestirmePage(ProjectCalculationData projectData)
    {
        InitializeComponent();

        _projectData = projectData;

        string selectedQuality = _projectData.SelectedQuality;

        Materials = new ObservableCollection<MaterialOption>
        {
            new("Zemin Kaplamalarý", "step5_tiles.png", "Laminat parke", "Kaliteli laminat / LVT", "Masif ahþap parke", selectedQuality),
            new("Kapýlar", "step5_door.png", "Standart iç kapý", "Lake kapý", "Ahþap özel tasarým kapý", selectedQuality),
            new("Pencereler", "step5_window.png", "PVC pencere", "Isý yalýtýmlý PVC pencere", "Alüminyum doðrama pencere", selectedQuality),
            new("Duvar Boyasý ve Kaplamalarý", "step5_paint_roller.png", "Plastik boya", "Silikonlu boya", "Dekoratif duvar kaplamasý", selectedQuality),
            new("Tavan Sistemleri", "step5_ceiling.png", "Standart alçý tavan", "Asma tavan", "Dekoratif LED tavan sistemi", selectedQuality),
            new("Mutfak", "step5_kitchen.png", "Hazýr mutfak dolabý", "Modüler kaliteli mutfak", "Özel tasarým ankastre mutfak", selectedQuality),
            new("Banyo", "step5_bathroom.png", "Standart seramik ve vitrifiye", "Kaliteli seramik ve duþakabin", "Premium seramik ve özel banyo tasarýmý", selectedQuality),
            new("Elektrik ve Aydýnlatma", "step5_electrical_energy.png", "Standart elektrik tesisatý", "LED aydýnlatma sistemi", "Akýllý aydýnlatma sistemi", selectedQuality),
            new("Isýtma – Soðutma", "step5_heater.png", "Kombi ve petek sistemi", "Yerden ýsýtma destekli sistem", "VRF / merkezi iklimlendirme sistemi", selectedQuality),
            new("Sýhhi Tesisat", "step5_faucet.png", "Standart tesisat ürünleri", "Kaliteli armatür ve tesisat", "Premium armatür ve gizli rezervuar sistemi", selectedQuality),
            new("Dýþ Cephe", "step5_building.png", "Standart dýþ cephe boya", "Isý yalýtýmlý mantolama", "Kompozit / taþ kaplama cephe", selectedQuality),
            new("Güvenlik Sistemleri", "step5_camera.png", "Standart çelik kapý", "Kamera destekli güvenlik", "Akýllý alarm ve kamera sistemi", selectedQuality),
            new("Bahçe ve Peyzaj", "step5_park.png", "Basit bahçe düzenlemesi", "Otomatik sulama ve peyzaj", "Profesyonel peyzaj ve dekoratif alanlar", selectedQuality),
            new("Akýllý Ev Teknolojileri", "step5_home_security.png", "Temel otomasyon altyapýsý", "Akýllý priz ve aydýnlatma", "Tam entegre akýllý ev sistemi", selectedQuality),
            new("Çatý Sistemleri", "step5_roof.png", "Standart çatý kaplama", "Isý yalýtýmlý çatý sistemi", "Premium çatý ve güneþ paneli altyapýsý", selectedQuality)
        };

        Materials[0].IsExpanded = true;

        BindingContext = this;
    }

    private void OnCardTapped(object sender, TappedEventArgs e)
    {
        if (sender is Grid grid && grid.BindingContext is MaterialOption item)
            item.IsExpanded = !item.IsExpanded;
    }

    private void OnEconomicTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is MaterialOption item)
            item.SelectedMaterial = item.EconomicName;
    }

    private void OnStandardTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is MaterialOption item)
            item.SelectedMaterial = item.StandardName;
    }

    private void OnPremiumTapped(object sender, TappedEventArgs e)
    {
        if (sender is Border border && border.BindingContext is MaterialOption item)
            item.SelectedMaterial = item.PremiumName;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        _projectData.SelectedMaterials = Materials.ToDictionary(
            x => x.CategoryName,
            x => x.SelectedMaterial
        );

        ConstructionCalculationService.Calculate(_projectData);

        await Navigation.PushAsync(new SonucPage(_projectData));
    }
}