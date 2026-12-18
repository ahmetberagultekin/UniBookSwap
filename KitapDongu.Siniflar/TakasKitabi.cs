namespace KitapDongu.Siniflar
{
    public class TakasKitabi : Kitap
    {
        public override string IslemTuru
        {
            get { return "Takas"; }
        }

        public override string TalepMesaji()
        {
            return "Bu bir TAKAS ilanıdır. Kitap sahibi onaylarsa kitaplarınızı karşılıklı değiştirirsiniz.";
        }
    }
}