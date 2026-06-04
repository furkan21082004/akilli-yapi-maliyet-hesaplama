using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AkilliYapiHesaplama.Models;

public class CostItem : INotifyPropertyChanged
{
    public string Name { get; set; }
    public string Unit { get; set; }
    public double Quantity { get; set; }

    private double unitPrice;

    public double UnitPrice
    {
        get => unitPrice;
        set
        {
            if (unitPrice == value)
                return;

            unitPrice = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public double TotalPrice => Quantity * UnitPrice;

    public CostItem(string name, double quantity, string unit)
    {
        Name = name;
        Quantity = quantity;
        Unit = unit;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}