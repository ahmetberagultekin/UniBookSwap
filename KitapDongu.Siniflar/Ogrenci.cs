namespace KitapDongu.Siniflar
{
    public class Ogrenci : Kullanici
    {
        public string OgrenciNo { get; set; } = "";
        public string Bolum { get; set; } = "";

        public override string Rol
        {
            get { return "Öğrenci"; }
        }

        public override bool YetkiVarMi(string islem)
        {
            return islem == Islemler.KitapEkle
                || islem == Islemler.TalepGonder
                || islem == Islemler.TalepKarar;
        }

        public override string KarsilamaMesaji()
        {
            string ilkAd = AdSoyad.Split(' ')[0];
            return "Merhaba " + ilkAd + "! " + Bolum + " öğrencilerinin paylaştığı kitapları keşfet.";
        }

        public override string OzetMetni()
        {
            return "Öğrenci: " + AdSoyad + " - " + Bolum + " (" + OgrenciNo + ")";
        }
    }
}