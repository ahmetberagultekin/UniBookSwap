namespace KitapDongu.Siniflar
{
    public interface ITakasEdilebilir
    {
        bool Musait { get; }
        string IslemTuru { get; }
        string TalepMesaji();
        void TakasTamamlandi();
    }
}