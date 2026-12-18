namespace KitapDongu.Siniflar
{
    public abstract class Kitap : IVarlik, ITakasEdilebilir
    {
        public int Id { get; set; }
        public string Ad { get; set; } = "";
        public string Yazar { get; set; } = "";
        public string Kategori { get; set; } = "";
        public string Durum { get; set; } = "İyi";     // Yeni, İyi, Orta, Eski
        public int SahipId { get; set; }

        public bool Musait { get; private set; } = true;

        public abstract string IslemTuru { get; }
        public abstract string TalepMesaji();

        public void TakasTamamlandi()
        {
            Musait = false;
        }

        public virtual string OzetMetni()
        {
            return "Kitap: " + Ad + " - " + Yazar + " [" + IslemTuru + "]";
        }
    }
}