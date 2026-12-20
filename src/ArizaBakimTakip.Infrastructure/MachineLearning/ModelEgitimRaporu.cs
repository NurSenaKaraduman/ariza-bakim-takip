namespace ArizaBakimTakip.Infrastructure.MachineLearning;

public sealed class ModelEgitimRaporu
{
    public string ModelSurumu { get; set; } = string.Empty;
    public string ModelSha256 { get; set; } = string.Empty;
    public string VeriSha256 { get; set; } = string.Empty;
    public DateTimeOffset EgitimZamaniUtc { get; set; }
    public string Algoritma { get; set; } = "ML.NET FastTree Binary Classification";
    public string VeriKaynakDoi { get; set; } = "10.24432/C5HS5C";
    public string BolmeYontemi { get; set; } = "Sınıfa göre tabakalı, rastgele %80 eğitim / %20 test; seed 42";
    public int Tohum { get; set; } = 42;
    public int ToplamKayit { get; set; }
    public int ToplamArizali { get; set; }
    public int EgitimKaydi { get; set; }
    public int EgitimArizali { get; set; }
    public int TestKaydi { get; set; }
    public int TestArizali { get; set; }
    public double Accuracy { get; set; }
    public double Precision { get; set; }
    public double Recall { get; set; }
    public double F1 { get; set; }
    public double RocAuc { get; set; }
    public double HepArizaYokAccuracy { get; set; }
    public int DogruPozitif { get; set; }
    public int YanlisNegatif { get; set; }
    public int YanlisPozitif { get; set; }
    public int DogruNegatif { get; set; }
    public string[] Girdiler { get; set; } = ["Type", "Air temperature [K]", "Process temperature [K]",
        "Rotational speed [rpm]", "Torque [Nm]", "Tool wear [min]"];
    public string Sinir { get; set; } = "Sentetik veride rastgele ayrılmış test; gerçek fabrikaya, gelecekteki zamana veya arızaya kalan süreye ilişkin kanıt değildir.";
}
