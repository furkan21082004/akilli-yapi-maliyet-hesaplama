namespace AkilliYapiHesaplama.Models;

public class ProjectCalculationData
{
    // =====================================================
    // YAPI TÜRÜ
    // =====================================================

    public string BuildingType { get; set; } = "Villa";

    // =====================================================
    // TEMEL BİLGİLER
    // =====================================================

    // Toplam inşaat alanı
    public double Area { get; set; }

    // Arsa alanı
    public double LandArea { get; set; }

    // Kat sayısı
    public int FloorCount { get; set; }

    // Kat başına ortalama alan
    public double AverageFloorArea
    {
        get
        {
            if (FloorCount <= 0)
                return Area;

            return Area / FloorCount;
        }
    }

    // =====================================================
    // YAPI ÖZELLİKLERİ
    // =====================================================

    // Yatak odası
    public int BedroomCount { get; set; }

    // Salon
    public int LivingRoomCount { get; set; } = 1;

    // Banyo
    public int BathroomCount { get; set; }

    // Mutfak
    public int KitchenCount { get; set; } = 1;

    // Kapı
    public int DoorCount { get; set; }

    // Pencere
    public int WindowCount { get; set; }

    // Toplam oda
    public int TotalRoomCount
    {
        get
        {
            return BedroomCount +
                   LivingRoomCount +
                   KitchenCount;
        }
    }

    // =====================================================
    // KALİTE
    // =====================================================

    public string SelectedQuality { get; set; } = "Standart";

    // =====================================================
    // MALZEME SEÇİMLERİ
    // =====================================================

    public Dictionary<string, string> SelectedMaterials { get; set; }
        = new();

    // =====================================================
    // KABA İNŞAAT METRAJLARI
    // =====================================================

    public double ConcreteAmount { get; set; }      // m³
    public double IronAmount { get; set; }          // ton
    public double BrickAmount { get; set; }         // adet
    public double CementAmount { get; set; }        // torba
    public double SandAmount { get; set; }          // m³
    public double PaintAmount { get; set; }         // litre

    // =====================================================
    // İNCE İŞLER
    // =====================================================

    public double FloorCoveringArea { get; set; }   // m²
    public double CeilingArea { get; set; }         // m²
    public double ExteriorFacadeArea { get; set; }  // m²
    public double RoofArea { get; set; }            // m²

    // =====================================================
    // TESİSAT VE SİSTEMLER
    // =====================================================

    public double ElectricalArea { get; set; }      // m²
    public double PlumbingPointCount { get; set; }  // adet
    public double HeatingCoolingArea { get; set; }  // m²

    public double SmartHomePointCount { get; set; } // adet
    public double SecurityPointCount { get; set; }  // adet

    // =====================================================
    // ÖZEL ALANLAR
    // =====================================================

    public double KitchenArea { get; set; }         // m²
    public double BathroomArea { get; set; }        // m²
    public double LandscapeArea { get; set; }       // m²

    // =====================================================
    // MALİYETLER
    // =====================================================

    public double MaterialCost { get; set; }

    public double LaborCost { get; set; }

    public double TotalCost { get; set; }
}