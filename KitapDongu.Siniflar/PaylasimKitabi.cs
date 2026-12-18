namespace KitapDongu.Siniflar
{
    public class PaylasimKitabi : Kitap
    {
        public override string IslemTuru
        {
            get { return "Paylaşım"; }
        }

        public override string TalepMesaji()
        {
            return "Bu bir PAYLAŞIM ilanıdır. Kitap sahibi onaylarsa kitap karşılıksız olarak sana verilir.";
        }
    }
}