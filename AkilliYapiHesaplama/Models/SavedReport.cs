namespace AkilliYapiHesaplama.Models;

public class SavedReport
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public string BuildingType { get; set; } = "";
    public string SelectedQuality { get; set; } = "";

    public double Area { get; set; }
    public int FloorCount { get; set; }
    public int BedroomCount { get; set; }
    public int LivingRoomCount { get; set; }
    public int KitchenCount { get; set; }
    public int BathroomCount { get; set; }

    public double MaterialCost { get; set; }
    public double LaborCost { get; set; }
    public double TotalCost { get; set; }

    public double EconomicCost { get; set; }
    public double StandardCost { get; set; }
    public double PremiumCost { get; set; }

    public string EstimatedDuration { get; set; } = "";
    public int DurabilityScore { get; set; }

    public string TotalCostText => $"₺{TotalCost:N0}";
    public string AreaText => $"{Area:N0} m²";
    public string DurabilityText => $"{DurabilityScore}/100";
    public string CreatedAtText => CreatedAt.ToString("dd.MM.yyyy HH:mm");
}