using System;
using ETicaretSiparisYonetimi.Data;
using ETicaretSiparisYonetimi.Models;

namespace ETicaretSiparisYonetimi.Forms
{
    public class KampanyaForm
    {
        private readonly VeriTabani _veriTabani;
        private IndirimKodu _aktifKod;

        public int Width { get; set; } = 640;

        public KampanyaForm(VeriTabani veriTabani)
        {
            _veriTabani = veriTabani ?? throw new ArgumentNullException(nameof(veriTabani));
        }

        public void KampanyaTanimla(
            string kod,
            decimal indirimOraniYuzde,
            decimal minimumSiparisTutari,
            DateTime sonKullanmaTarihi,
            int kalanKullanimHakki)
        {
            _aktifKod = new IndirimKodu(
                kod,
                indirimOraniYuzde,
                minimumSiparisTutari,
                sonKullanmaTarihi,
                kalanKullanimHakki);
        }

        public decimal SipariseIndirimUygulaVeKaydet(int siparisId, decimal hamTutar)
        {
            if (_aktifKod == null)
                throw new InvalidOperationException("Önce bir indirim kodu tanımlanmalıdır.");

            return _veriTabani.IndirimliSiparisKaydet(siparisId, hamTutar, _aktifKod);
        }
    }
}
