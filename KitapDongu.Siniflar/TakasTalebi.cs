using System;
using System.Net.ServerSentEvents;

namespace KitapDongu.Siniflar
{
    public class TakasTalebi : IVarlik
    {
        public int Id { get; set; }
        public int KitapId { get; set; }
        public int TalepEdenId { get; set; }
        public string Durum { get; set; } = "Beklemede";   // Beklemede, Onaylandı, Reddedildi
        public DateTime Tarih { get; set; } = DateTime.Now;

        public string OzetMetni()
        {
            string kitapAdi = Sistem.KitapBul(KitapId)?.Ad ?? "-";
            return "Talep: " + Sistem.KullaniciAdiGetir(TalepEdenId) + " -> " + kitapAdi + " (" + Durum + ")";
        }
    }
}