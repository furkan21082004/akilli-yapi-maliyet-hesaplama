using AkilliYapiHesaplama.Models;

namespace AkilliYapiHesaplama.Services;

public static class ConstructionCalculationService
{
    public static void Calculate(ProjectCalculationData data)
    {
        double area = data.Area;
        int floorCount = data.FloorCount <= 0 ? 1 : data.FloorCount;

        double buildingCoefficient = GetBuildingCoefficient(data.BuildingType);
        double qualityCoefficient = GetQualityCoefficient(data.SelectedQuality);

        double floorEffect = 1 + ((floorCount - 1) * 0.03);
        double roomEffect = 1 + (data.TotalRoomCount * 0.01);
        double wetAreaEffect = 1 + (data.BathroomCount * 0.015);

        data.ConcreteAmount = area * 0.32 * buildingCoefficient * floorEffect;
        data.IronAmount = data.ConcreteAmount * 0.115 * floorEffect;
        data.BrickAmount = area * 65 * buildingCoefficient + (data.TotalRoomCount * 120);
        data.CementAmount = data.ConcreteAmount * 6.8;
        data.SandAmount = data.ConcreteAmount * 0.85;

        data.PaintAmount = area * 3.2 * qualityCoefficient * roomEffect;

        data.FloorCoveringArea = area * GetMaterialCoefficient(data, "Zemin Kaplamaları");
        data.CeilingArea = area * GetMaterialCoefficient(data, "Tavan Sistemleri");

        data.ExteriorFacadeArea = (area * 0.45 * buildingCoefficient) + (floorCount * 22);
        data.RoofArea = data.AverageFloorArea * GetRoofCoefficient(data.BuildingType);

        data.ElectricalArea = area * GetMaterialCoefficient(data, "Elektrik ve Aydınlatma");
        data.PlumbingPointCount = (data.BathroomCount * 8) + (data.KitchenCount * 5);

        data.HeatingCoolingArea = area * GetMaterialCoefficient(data, "Isıtma – Soğutma");
        data.SmartHomePointCount = data.TotalRoomCount * GetSmartHomeCoefficient(data);
        data.SecurityPointCount = (data.WindowCount + data.DoorCount) * GetSecurityCoefficient(data);

        data.KitchenArea = data.KitchenCount * 12 * GetMaterialCoefficient(data, "Mutfak");
        data.BathroomArea = data.BathroomCount * 6 * GetMaterialCoefficient(data, "Banyo") * wetAreaEffect;

        data.LandscapeArea = CalculateLandscapeArea(data, area);
    }

    private static double GetBuildingCoefficient(string buildingType)
    {
        return buildingType switch
        {
            "Villa" => 1.10,
            "Apartman" => 1.25,
            "Ticari Bina" => 1.40,
            _ => 1.00
        };
    }

    private static double GetQualityCoefficient(string quality)
    {
        return quality switch
        {
            "Ekonomik" => 0.90,
            "Standart" => 1.00,
            "Premium" => 1.20,
            _ => 1.00
        };
    }

    private static double GetRoofCoefficient(string buildingType)
    {
        return buildingType switch
        {
            "Villa" => 1.15,
            "Apartman" => 0.85,
            "Ticari Bina" => 0.75,
            _ => 1.00
        };
    }

    private static double GetMaterialCoefficient(ProjectCalculationData data, string category)
    {
        if (!data.SelectedMaterials.TryGetValue(category, out string? selectedMaterial))
            return 1.00;

        return selectedMaterial switch
        {
            "Laminat parke" => 1.00,
            "Kaliteli laminat / LVT" => 1.12,
            "Masif ahşap parke" => 1.25,

            "Standart alçı tavan" => 1.00,
            "Asma tavan" => 1.15,
            "Dekoratif LED tavan sistemi" => 1.30,

            "Hazır mutfak dolabı" => 1.00,
            "Modüler kaliteli mutfak" => 1.20,
            "Özel tasarım ankastre mutfak" => 1.45,

            "Standart seramik ve vitrifiye" => 1.00,
            "Kaliteli seramik ve duşakabin" => 1.18,
            "Premium seramik ve özel banyo tasarımı" => 1.40,

            "Standart elektrik tesisatı" => 1.00,
            "LED aydınlatma sistemi" => 1.15,
            "Akıllı aydınlatma sistemi" => 1.35,

            "Kombi ve petek sistemi" => 1.00,
            "Yerden ısıtma destekli sistem" => 1.18,
            "VRF / merkezi iklimlendirme sistemi" => 1.45,

            _ => 1.00
        };
    }

    private static double GetSmartHomeCoefficient(ProjectCalculationData data)
    {
        if (!data.SelectedMaterials.TryGetValue("Akıllı Ev Teknolojileri", out string? selectedMaterial))
            return 1.00;

        return selectedMaterial switch
        {
            "Temel otomasyon altyapısı" => 1.00,
            "Akıllı priz ve aydınlatma" => 1.50,
            "Tam entegre akıllı ev sistemi" => 2.20,
            _ => 1.00
        };
    }

    private static double GetSecurityCoefficient(ProjectCalculationData data)
    {
        if (!data.SelectedMaterials.TryGetValue("Güvenlik Sistemleri", out string? selectedMaterial))
            return 1.00;

        return selectedMaterial switch
        {
            "Standart çelik kapı" => 1.00,
            "Kamera destekli güvenlik" => 1.25,
            "Akıllı alarm ve kamera sistemi" => 1.60,
            _ => 1.00
        };
    }

    private static double CalculateLandscapeArea(ProjectCalculationData data, double area)
    {
        double availableLand = data.LandArea - area;

        if (availableLand < 0)
            availableLand = 0;

        double landscapeCoefficient = data.BuildingType == "Villa" ? 0.60 : 0.25;

        if (data.SelectedMaterials.TryGetValue("Bahçe ve Peyzaj", out string? selectedMaterial))
        {
            landscapeCoefficient = selectedMaterial switch
            {
                "Basit bahçe düzenlemesi" => landscapeCoefficient,
                "Otomatik sulama ve peyzaj" => landscapeCoefficient * 1.15,
                "Profesyonel peyzaj ve dekoratif alanlar" => landscapeCoefficient * 1.35,
                _ => landscapeCoefficient
            };
        }

        return availableLand * landscapeCoefficient;
    }
}