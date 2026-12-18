namespace KitapDongu.Siniflar
{
    public abstract class Kullanici : IVarlik, IYetkili
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = "";
        public string KullaniciAdi { get; set; } = "";
        public string Sifre { get; set; } = "";

        public abstract string Rol { get; }
        public abstract bool YetkiVarMi(string islem);
        public abstract string KarsilamaMesaji();

        public virtual string OzetMetni()
        {
            return "Kullanıcı: " + AdSoyad + " (" + Rol + ")";
        }
    }
}