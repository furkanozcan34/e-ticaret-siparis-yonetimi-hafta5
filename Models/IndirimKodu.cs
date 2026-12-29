using System;

namespace ETicaretSiparisYonetimi.Models
{
    public class IndirimKodu
    {
        public string Kod { get; }
        public decimal IndirimOraniYuzde { get; }
        public decimal MinimumSiparisTutari { get; }
        public DateTime SonKullanmaTarihi { get; }
        public int KalanKullanimHakki { get; private set; }
        public bool AktifMi { get; private set; }

        public IndirimKodu(
            string kod,
            decimal indirimOraniYuzde,
            decimal minimumSiparisTutari,
            DateTime sonKullanmaTarihi,
            int kalanKullanimHakki)
        {
            if (string.IsNullOrWhiteSpace(kod))
                throw new ArgumentException("İndirim kodu boş olamaz.", nameof(kod));
            if (indirimOraniYuzde <= 0 || indirimOraniYuzde > 70)
                throw new ArgumentException("İndirim oranı 0 ile 70 arasında olmalıdır.", nameof(indirimOraniYuzde));
            if (minimumSiparisTutari < 0)
                throw new ArgumentException("Minimum sipariş tutarı negatif olamaz.", nameof(minimumSiparisTutari));
            if (kalanKullanimHakki <= 0)
                throw new ArgumentException("Kullanım hakkı sıfırdan büyük olmalıdır.", nameof(kalanKullanimHakki));

            Kod = kod.Trim().ToUpperInvariant();
            IndirimOraniYuzde = indirimOraniYuzde;
            MinimumSiparisTutari = minimumSiparisTutari;
            SonKullanmaTarihi = sonKullanmaTarihi;
            KalanKullanimHakki = kalanKullanimHakki;
            AktifMi = true;
        }

        public decimal IndirimliTutarHesapla(decimal hamTutar)
        {
            if (hamTutar <= 0)
                throw new ArgumentException("Sipariş tutarı sıfırdan büyük olmalıdır.", nameof(hamTutar));
            if (!AktifMi || KalanKullanimHakki <= 0)
                throw new InvalidOperationException("İndirim kodu aktif değil veya kullanım hakkı bitti.");
            if (DateTime.UtcNow > SonKullanmaTarihi)
                throw new InvalidOperationException("İndirim kodunun süresi dolmuş.");
            if (hamTutar < MinimumSiparisTutari)
                throw new InvalidOperationException("Sipariş tutarı minimum limitin altında.");

            decimal indirimPayi = hamTutar * (IndirimOraniYuzde / 100m);
            return Math.Round(hamTutar - indirimPayi, 2);
        }

        public void KullanimHakkiDus()
        {
            if (!AktifMi || KalanKullanimHakki <= 0)
                throw new InvalidOperationException("Kullanım hakkı düşürülemez.");

            KalanKullanimHakki--;
            if (KalanKullanimHakki == 0)
                AktifMi = false;
        }
    }
}
