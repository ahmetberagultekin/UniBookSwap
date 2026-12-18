namespace KitapDongu.Siniflar
{
    public class Yonetici : Kullanici
    {
        public override string Rol
        {
            get { return "Yönetici"; }
        }

        public override bool YetkiVarMi(string islem)
        {
            return islem == Islemler.KullaniciSil
                || islem == Islemler.IlanSil;
        }

        public override string KarsilamaMesaji()
        {
            return "Kullanıcıları, kitap ilanlarını ve takas süreçlerini buradan yönetebilirsin.";
        }

        public override string OzetMetni()
        {
            return "Yönetici: " + AdSoyad;
        }
    }
}