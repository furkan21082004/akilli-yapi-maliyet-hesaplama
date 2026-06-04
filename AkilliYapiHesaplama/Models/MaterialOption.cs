using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Graphics;

namespace AkilliYapiHesaplama.Models;

public partial class MaterialOption : INotifyPropertyChanged
{
    public string CategoryName { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public string EconomicName { get; set; } = string.Empty;
    public string StandardName { get; set; } = string.Empty;
    public string PremiumName { get; set; } = string.Empty;

    private string selectedMaterial = string.Empty;

    public string SelectedMaterial
    {
        get => selectedMaterial;
        set
        {
            if (selectedMaterial == value)
                return;

            selectedMaterial = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(IsEconomicSelected));
            OnPropertyChanged(nameof(IsStandardSelected));
            OnPropertyChanged(nameof(IsPremiumSelected));

            OnPropertyChanged(nameof(EconomicStroke));
            OnPropertyChanged(nameof(StandardStroke));
            OnPropertyChanged(nameof(PremiumStroke));

            OnPropertyChanged(nameof(EconomicBackground));
            OnPropertyChanged(nameof(StandardBackground));
            OnPropertyChanged(nameof(PremiumBackground));

            OnPropertyChanged(nameof(EconomicStrokeThickness));
            OnPropertyChanged(nameof(StandardStrokeThickness));
            OnPropertyChanged(nameof(PremiumStrokeThickness));

            OnPropertyChanged(nameof(EconomicCheckColor));
            OnPropertyChanged(nameof(StandardCheckColor));
            OnPropertyChanged(nameof(PremiumCheckColor));
        }
    }

    private bool isExpanded;

    public bool IsExpanded
    {
        get => isExpanded;
        set
        {
            if (isExpanded == value)
                return;

            isExpanded = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ArrowIcon));
        }
    }

    public bool IsEconomicSelected => SelectedMaterial == EconomicName;
    public bool IsStandardSelected => SelectedMaterial == StandardName;
    public bool IsPremiumSelected => SelectedMaterial == PremiumName;

    public string ArrowIcon => IsExpanded ? "⌃" : "⌄";

    private Color DefaultBorder => Color.FromArgb("#E8D8C0");
    private Color DefaultBg => Color.FromArgb("#FFF9F3");

    private Color EconomicBorder => Color.FromArgb("#2E8B57");
    private Color EconomicBg => Color.FromArgb("#EFF8F1");

    private Color StandardBorder => Color.FromArgb("#FF8303");
    private Color StandardBg => Color.FromArgb("#FFF0E3");

    private Color PremiumBorder => Color.FromArgb("#6C35D8");
    private Color PremiumBg => Color.FromArgb("#F3ECFF");

    public Color EconomicStroke => IsEconomicSelected ? EconomicBorder : DefaultBorder;
    public Color StandardStroke => IsStandardSelected ? StandardBorder : DefaultBorder;
    public Color PremiumStroke => IsPremiumSelected ? PremiumBorder : DefaultBorder;

    public Color EconomicBackground => IsEconomicSelected ? EconomicBg : DefaultBg;
    public Color StandardBackground => IsStandardSelected ? StandardBg : DefaultBg;
    public Color PremiumBackground => IsPremiumSelected ? PremiumBg : DefaultBg;

    public double EconomicStrokeThickness => IsEconomicSelected ? 2.3 : 0;
    public double StandardStrokeThickness => IsStandardSelected ? 2.3 : 0;
    public double PremiumStrokeThickness => IsPremiumSelected ? 2.3 : 0;

    public Color EconomicCheckColor => EconomicBorder;
    public Color StandardCheckColor => StandardBorder;
    public Color PremiumCheckColor => PremiumBorder;

    public MaterialOption(
        string categoryName,
        string icon,
        string economicName,
        string standardName,
        string premiumName,
        string selectedQuality)
    {
        CategoryName = categoryName;
        Icon = icon;
        EconomicName = economicName;
        StandardName = standardName;
        PremiumName = premiumName;

        SelectedMaterial = selectedQuality?.Trim() switch
        {
            "Ekonomik" => EconomicName,
            "Premium" => PremiumName,
            _ => StandardName
        };
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}