using System.Collections.ObjectModel;
using AkilliYapiHesaplama.Models;
using AkilliYapiHesaplama.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace AkilliYapiHesaplama.Views;

public partial class RaporPage : ContentPage
{
    private readonly ProjectCalculationData _projectData;

    private double _savedTotalCost;
    private double _savedEconomicCost;
    private double _savedStandardCost;
    private double _savedPremiumCost;
    private int _savedDurabilityScore;
    private string _savedEstimatedDuration = "";

    public ObservableCollection<MaliyetDagilimItem> MaliyetDagilimi { get; set; } = new();
    public ObservableCollection<KaliteKarsilastirmaItem> KaliteKarsilastirma { get; set; } = new();
    public ObservableCollection<MalzemeGrubuItem> MalzemeGruplari { get; set; } = new();
    public ObservableCollection<MalzemeOzetiItem> MalzemeOzeti { get; set; } = new();
    public ObservableCollection<AkilliAnalizItem> AkilliAnalizler { get; set; } = new();

    public List<Brush> ChartBrushes { get; set; } =
    [
        new SolidColorBrush(Color.FromArgb("#F97316")),
        new SolidColorBrush(Color.FromArgb("#22C55E")),
        new SolidColorBrush(Color.FromArgb("#3B82F6")),
        new SolidColorBrush(Color.FromArgb("#A855F7")),
        new SolidColorBrush(Color.FromArgb("#94A3B8"))
    ];

    public List<Brush> BarBrushes { get; set; } =
    [
        new SolidColorBrush(Color.FromArgb("#22C55E")),
        new SolidColorBrush(Color.FromArgb("#3B82F6")),
        new SolidColorBrush(Color.FromArgb("#F97316"))
    ];

    public List<Brush> MaterialBrushes { get; set; } =
    [
        new SolidColorBrush(Color.FromArgb("#F97316")),
        new SolidColorBrush(Color.FromArgb("#FDBA74")),
        new SolidColorBrush(Color.FromArgb("#22C55E")),
        new SolidColorBrush(Color.FromArgb("#3B82F6")),
        new SolidColorBrush(Color.FromArgb("#A855F7")),
        new SolidColorBrush(Color.FromArgb("#14B8A6"))
    ];

    public RaporPage(ProjectCalculationData projectData)
    {
        InitializeComponent();

        _projectData = projectData;
        BindingContext = this;

        RaporVerileriniHazirla();
    }

    private void RaporVerileriniHazirla()
    {
        string yapiTuru = string.IsNullOrWhiteSpace(_projectData.BuildingType)
            ? "Apartman"
            : _projectData.BuildingType;

        string kalite = string.IsNullOrWhiteSpace(_projectData.SelectedQuality)
            ? "Standart"
            : _projectData.SelectedQuality;

        double toplamAlan = _projectData.Area <= 0 ? 120 : _projectData.Area;
        int katSayisi = _projectData.FloorCount <= 0 ? 1 : _projectData.FloorCount;

        double secilenToplamMaliyet = HesaplaSecilenToplamMaliyet(toplamAlan, kalite);

        if (_projectData.TotalCost > 0)
            secilenToplamMaliyet = _projectData.TotalCost;

        double ekonomikMaliyet;
        double standartMaliyet;
        double premiumMaliyet;

        if (kalite == "Ekonomik")
        {
            ekonomikMaliyet = secilenToplamMaliyet;
            standartMaliyet = secilenToplamMaliyet * 1.18;
            premiumMaliyet = secilenToplamMaliyet * 1.39;
        }
        else if (kalite == "Premium")
        {
            premiumMaliyet = secilenToplamMaliyet;
            standartMaliyet = secilenToplamMaliyet * 0.85;
            ekonomikMaliyet = secilenToplamMaliyet * 0.72;
        }
        else
        {
            standartMaliyet = secilenToplamMaliyet;
            ekonomikMaliyet = secilenToplamMaliyet * 0.85;
            premiumMaliyet = secilenToplamMaliyet * 1.18;
        }

        _savedTotalCost = secilenToplamMaliyet;
        _savedEconomicCost = ekonomikMaliyet;
        _savedStandardCost = standartMaliyet;
        _savedPremiumCost = premiumMaliyet;
        _savedEstimatedDuration = TahminiSureHesapla(toplamAlan, katSayisi);

        ToplamMaliyetLabel.Text = FormatPrice(secilenToplamMaliyet);
        BirimMaliyetLabel.Text = $"{FormatPrice(secilenToplamMaliyet / toplamAlan)} / m²";
        KaliteLabel.Text = $"{kalite} kalite paketi";
        YapiTuruLabel.Text = yapiTuru;
        AlanLabel.Text = $"{toplamAlan:N0} m²";
        KatLabel.Text = $"{katSayisi} kat";
        OdaLabel.Text = $"{_projectData.TotalRoomCount} oda";
        SureLabel.Text = _savedEstimatedDuration;

        YapiImage.Source = yapiTuru switch
        {
            "Villa" => "villa.png",
            "Ticari Bina" => "commercial.png",
            "Ticari" => "commercial.png",
            "Apartman" => "apartments.png",
            _ => "apartments.png"
        };

        DayaniklilikHazirla(kalite, toplamAlan, katSayisi);

        MaliyetDagilimiHazirla(secilenToplamMaliyet);
        KaliteKarsilastirmaHazirla(kalite, ekonomikMaliyet, standartMaliyet, premiumMaliyet);
        MalzemeGruplariHazirla(secilenToplamMaliyet);
        MalzemeOzetiHazirla(kalite, secilenToplamMaliyet);
        AkilliAnalizHazirla(kalite, yapiTuru, toplamAlan, katSayisi, ekonomikMaliyet, standartMaliyet, premiumMaliyet);
    }

    private static double HesaplaSecilenToplamMaliyet(double alan, string kalite)
    {
        double birimFiyat = kalite switch
        {
            "Ekonomik" => 85000,
            "Premium" => 118000,
            _ => 100000
        };

        return alan * birimFiyat;
    }

    private void MaliyetDagilimiHazirla(double toplamMaliyet)
    {
        MaliyetDagilimi.Clear();

        MaliyetDagilimi.Add(new MaliyetDagilimItem("Malzeme", toplamMaliyet * 0.45, 45, Color.FromArgb("#F97316")));
        MaliyetDagilimi.Add(new MaliyetDagilimItem("İşçilik", toplamMaliyet * 0.25, 25, Color.FromArgb("#22C55E")));
        MaliyetDagilimi.Add(new MaliyetDagilimItem("Kaba İnşaat", toplamMaliyet * 0.18, 18, Color.FromArgb("#3B82F6")));
        MaliyetDagilimi.Add(new MaliyetDagilimItem("Tesisat", toplamMaliyet * 0.08, 8, Color.FromArgb("#A855F7")));
        MaliyetDagilimi.Add(new MaliyetDagilimItem("Diğer", toplamMaliyet * 0.04, 4, Color.FromArgb("#94A3B8")));
    }

    private void KaliteKarsilastirmaHazirla(string secilenKalite, double ekonomik, double standart, double premium)
    {
        KaliteKarsilastirma.Clear();

        double max = Math.Max(ekonomik, Math.Max(standart, premium));

        KaliteKarsilastirma.Add(new KaliteKarsilastirmaItem(
            secilenKalite == "Ekonomik" ? "Ekonomik ✓" : "Ekonomik",
            ekonomik,
            ekonomik / max,
            Color.FromArgb("#22C55E")));

        KaliteKarsilastirma.Add(new KaliteKarsilastirmaItem(
            secilenKalite == "Standart" ? "Standart ✓" : "Standart",
            standart,
            standart / max,
            Color.FromArgb("#3B82F6")));

        KaliteKarsilastirma.Add(new KaliteKarsilastirmaItem(
            secilenKalite == "Premium" ? "Premium ✓" : "Premium",
            premium,
            premium / max,
            Color.FromArgb("#F97316")));
    }

    private void MalzemeGruplariHazirla(double toplamMaliyet)
    {
        MalzemeGruplari.Clear();

        var items = new List<MalzemeGrubuItem>
        {
            new("Mutfak", toplamMaliyet * 0.09, Color.FromArgb("#F97316")),
            new("Banyo", toplamMaliyet * 0.07, Color.FromArgb("#FDBA74")),
            new("Dış Cephe", toplamMaliyet * 0.10, Color.FromArgb("#22C55E")),
            new("Çatı", toplamMaliyet * 0.07, Color.FromArgb("#3B82F6")),
            new("Elektrik", toplamMaliyet * 0.05, Color.FromArgb("#A855F7")),
            new("Akıllı Ev", toplamMaliyet * 0.04, Color.FromArgb("#14B8A6"))
        };

        double max = items.Max(x => x.Tutar);

        foreach (var item in items)
        {
            item.Progress = item.Tutar / max;
            MalzemeGruplari.Add(item);
        }
    }

    private void MalzemeOzetiHazirla(string kalite, double toplamMaliyet)
    {
        MalzemeOzeti.Clear();

        if (_projectData.SelectedMaterials.Count > 0)
        {
            int index = 0;

            double[] oranlar =
            {
                0.08, 0.05, 0.06, 0.07, 0.04,
                0.09, 0.07, 0.05, 0.06, 0.04
            };

            foreach (var item in _projectData.SelectedMaterials)
            {
                double oran = oranlar[index % oranlar.Length];

                MalzemeOzeti.Add(new MalzemeOzetiItem(
                    item.Key,
                    item.Value,
                    toplamMaliyet * oran,
                    oran / 0.10));

                index++;
            }

            return;
        }

        var varsayilanlar = new List<MalzemeOzetiItem>
        {
            new("Zemin", MalzemeSec(kalite, "Laminat parke", "Kaliteli laminat / LVT", "Masif ahşap parke"), toplamMaliyet * 0.08, 0.80),
            new("Kapılar", MalzemeSec(kalite, "Standart iç kapı", "Lake kapı", "Özel tasarım kapı"), toplamMaliyet * 0.05, 0.50),
            new("Mutfak", MalzemeSec(kalite, "Hazır mutfak", "Modüler mutfak", "Özel üretim mutfak"), toplamMaliyet * 0.09, 0.90),
            new("Banyo", MalzemeSec(kalite, "Standart seramik", "Kaliteli seramik", "Premium seramik ve vitrifiye"), toplamMaliyet * 0.07, 0.70),
            new("Elektrik", MalzemeSec(kalite, "Standart aydınlatma", "LED aydınlatma sistemi", "Akıllı aydınlatma sistemi"), toplamMaliyet * 0.05, 0.50),
            new("Tesisat", MalzemeSec(kalite, "Standart tesisat", "Kaliteli tesisat", "Premium armatür ve gizli rezervuar"), toplamMaliyet * 0.06, 0.60),
            new("Dış Cephe", MalzemeSec(kalite, "Standart dış cephe", "Mantolama ve boya", "Kompozit / taş kaplama cephe"), toplamMaliyet * 0.10, 1.00),
            new("Çatı", MalzemeSec(kalite, "Standart çatı", "Isı yalıtımlı çatı", "Premium çatı ve güneş paneli altyapısı"), toplamMaliyet * 0.07, 0.70)
        };

        foreach (var item in varsayilanlar)
            MalzemeOzeti.Add(item);
    }

    private void DayaniklilikHazirla(string kalite, double alan, int kat)
    {
        int skor = kalite switch
        {
            "Ekonomik" => 68,
            "Premium" => 91,
            _ => 80
        };

        if (kat >= 5)
            skor -= 3;

        if (alan >= 500)
            skor -= 2;

        skor = Math.Clamp(skor, 50, 100);

        _savedDurabilityScore = skor;

        DayaniklilikSkorLabel.Text = $"{skor}/100";
        DayaniklilikProgress.Progress = skor / 100.0;

        if (skor >= 85)
        {
            DayaniklilikDurumLabel.Text = "Yüksek dayanıklılık seviyesi";
            DayaniklilikProgress.ProgressColor = Color.FromArgb("#22C55E");
        }
        else if (skor >= 70)
        {
            DayaniklilikDurumLabel.Text = "Orta-üst dayanıklılık seviyesi";
            DayaniklilikProgress.ProgressColor = Color.FromArgb("#F97316");
        }
        else
        {
            DayaniklilikDurumLabel.Text = "Geliştirilebilir dayanıklılık seviyesi";
            DayaniklilikProgress.ProgressColor = Color.FromArgb("#EF4444");
        }

        DayaniklilikAciklamaLabel.Text =
            $"{kalite} kalite, {kat} kat ve {alan:N0} m² yapı alanı dikkate alınarak tahmini dayanıklılık skoru oluşturuldu.";
    }

    private void AkilliAnalizHazirla(
        string kalite,
        string yapiTuru,
        double alan,
        int kat,
        double ekonomik,
        double standart,
        double premium)
    {
        AkilliAnalizler.Clear();

        AkilliAnalizler.Add(new AkilliAnalizItem(
            $"{kalite} kalite seçimi, toplam maliyet üzerinde doğrudan belirleyici olmuştur."));

        AkilliAnalizler.Add(new AkilliAnalizItem(
            $"{alan:N0} m² yapı alanı nedeniyle malzeme maliyetleri toplam bütçenin en büyük kısmını oluşturmaktadır."));

        AkilliAnalizler.Add(new AkilliAnalizItem(
            $"{kat} katlı {yapiTuru.ToLower()} için tahmini yapım süresi {TahminiSureHesapla(alan, kat)} olarak hesaplanmıştır."));

        if (kalite == "Premium")
        {
            double fark = premium - standart;
            AkilliAnalizler.Add(new AkilliAnalizItem(
                $"Premium seçim, Standart pakete göre yaklaşık {FormatPrice(fark)} ek maliyet oluşturur ancak dayanıklılık ve konfor seviyesini artırır."));
        }
        else if (kalite == "Ekonomik")
        {
            double tasarruf = standart - ekonomik;
            AkilliAnalizler.Add(new AkilliAnalizItem(
                $"Ekonomik seçim, Standart pakete göre yaklaşık {FormatPrice(tasarruf)} tasarruf sağlar ancak malzeme kalitesi daha sınırlıdır."));
        }
        else
        {
            AkilliAnalizler.Add(new AkilliAnalizItem(
                "Standart kalite seçimi maliyet ve dayanıklılık arasında dengeli bir çözüm sunar."));
        }

        AkilliAnalizler.Add(new AkilliAnalizItem(
            "Akıllı ev, güvenlik ve enerji sistemleri uzun vadeli kullanım değerini artırabilecek ek kalemlerdir."));
    }

    private static string MalzemeSec(string kalite, string ekonomik, string standart, string premium)
    {
        return kalite switch
        {
            "Ekonomik" => ekonomik,
            "Premium" => premium,
            _ => standart
        };
    }

    private static string TahminiSureHesapla(double alan, int kat)
    {
        int ay = (int)Math.Ceiling((alan / 120) + (kat * 0.8));

        if (ay < 3)
            ay = 3;

        return $"{ay} ay";
    }

    private static string FormatPrice(double value)
    {
        return $"₺{value:N0}";
    }

    private async void Geri_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void RaporuKaydet_Clicked(object sender, EventArgs e)
    {
        var report = new SavedReport
        {
            Id = Guid.NewGuid().ToString(),
            CreatedAt = DateTime.Now,

            BuildingType = string.IsNullOrWhiteSpace(_projectData.BuildingType)
                ? "Apartman"
                : _projectData.BuildingType,

            SelectedQuality = string.IsNullOrWhiteSpace(_projectData.SelectedQuality)
                ? "Standart"
                : _projectData.SelectedQuality,

            Area = _projectData.Area <= 0 ? 120 : _projectData.Area,
            FloorCount = _projectData.FloorCount <= 0 ? 1 : _projectData.FloorCount,

            BedroomCount = _projectData.BedroomCount,
            LivingRoomCount = _projectData.LivingRoomCount,
            KitchenCount = _projectData.KitchenCount,
            BathroomCount = _projectData.BathroomCount,

            MaterialCost = _projectData.MaterialCost > 0
                ? _projectData.MaterialCost
                : _savedTotalCost * 0.45,

            LaborCost = _projectData.LaborCost > 0
                ? _projectData.LaborCost
                : _savedTotalCost * 0.25,

            TotalCost = _savedTotalCost > 0
                ? _savedTotalCost
                : _projectData.TotalCost,

            EconomicCost = _savedEconomicCost,
            StandardCost = _savedStandardCost,
            PremiumCost = _savedPremiumCost,

            EstimatedDuration = _savedEstimatedDuration,
            DurabilityScore = _savedDurabilityScore
        };

        await ReportStorageService.SaveReportAsync(report);

        await DisplayAlert("Başarılı", "Rapor kaydedildi.", "Tamam");

        await Navigation.PushAsync(new RaporlarPage());
    }
}

public class MaliyetDagilimItem
{
    public string Kategori { get; set; }
    public double Tutar { get; set; }
    public double Yuzde { get; set; }
    public Color Renk { get; set; }

    public string TutarText => $"₺{Tutar:N0}";
    public string KategoriYuzdeText => $"{Kategori} %{Yuzde:N0}";

    public MaliyetDagilimItem(string kategori, double tutar, double yuzde, Color renk)
    {
        Kategori = kategori;
        Tutar = tutar;
        Yuzde = yuzde;
        Renk = renk;
    }
}

public class KaliteKarsilastirmaItem
{
    public string Paket { get; set; }
    public double Tutar { get; set; }
    public double Progress { get; set; }
    public Color Renk { get; set; }

    public string TutarText => $"₺{Tutar:N0}";

    public KaliteKarsilastirmaItem(string paket, double tutar, double progress, Color renk)
    {
        Paket = paket;
        Tutar = tutar;
        Progress = progress;
        Renk = renk;
    }
}

public class MalzemeGrubuItem
{
    public string Grup { get; set; }
    public double Tutar { get; set; }
    public double Progress { get; set; }
    public Color Renk { get; set; }

    public string TutarText => $"₺{Tutar:N0}";

    public MalzemeGrubuItem(string grup, double tutar, Color renk)
    {
        Grup = grup;
        Tutar = tutar;
        Renk = renk;
    }
}

public class MalzemeOzetiItem
{
    public string Kategori { get; set; }
    public string Secim { get; set; }
    public double Tutar { get; set; }
    public double Progress { get; set; }

    public string TutarText => $"₺{Tutar:N0}";

    public MalzemeOzetiItem(string kategori, string secim, double tutar, double progress)
    {
        Kategori = kategori;
        Secim = secim;
        Tutar = tutar;
        Progress = progress;
    }
}

public class AkilliAnalizItem
{
    public string Metin { get; set; }

    public AkilliAnalizItem(string metin)
    {
        Metin = metin;
    }
}