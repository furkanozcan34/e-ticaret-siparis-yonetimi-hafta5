using System;
using System.Data;
using System.Data.SqlClient;
using ETicaretSiparisYonetimi.Models;

namespace ETicaretSiparisYonetimi.Data
{
    public class VeriTabani
    {
        private readonly string _baglantiCumlesi;

        public VeriTabani(string baglantiCumlesi)
        {
            if (string.IsNullOrWhiteSpace(baglantiCumlesi))
                throw new ArgumentException("Bağlantı cümlesi boş olamaz.", nameof(baglantiCumlesi));

            _baglantiCumlesi = baglantiCumlesi;
        }

        public decimal IndirimliSiparisKaydet(int siparisId, decimal hamTutar, IndirimKodu kod)
        {
            if (siparisId <= 0)
                throw new ArgumentException("Geçerli bir sipariş ID girilmelidir.", nameof(siparisId));
            if (kod == null)
                throw new ArgumentNullException(nameof(kod));

            decimal indirimliTutar = kod.IndirimliTutarHesapla(hamTutar);
            kod.KullanimHakkiDus();

            using (var baglanti = new SqlConnection(_baglantiCumlesi))
            {
                baglanti.Open();
                using (var islem = baglanti.BeginTransaction())
                {
                    try
                    {
                        const string indirimGuncelleSql = @"
                            UPDATE IndirimKodlari
                            SET KalanKullanimHakki = KalanKullanimHakki - 1,
                                AktifMi = CASE WHEN KalanKullanimHakki - 1 <= 0 THEN 0 ELSE AktifMi END
                            WHERE Kod = @Kod AND AktifMi = 1 AND KalanKullanimHakki > 0;";

                        using (var cmdIndirim = new SqlCommand(indirimGuncelleSql, baglanti, islem))
                        {
                            cmdIndirim.Parameters.Add("@Kod", SqlDbType.NVarChar, 50).Value = kod.Kod;
                            int etkilenen = cmdIndirim.ExecuteNonQuery();
                            if (etkilenen == 0)
                                throw new InvalidOperationException("İndirim kodu veritabanında geçersiz veya tükenmiş.");
                        }

                        const string siparisGuncelleSql = @"
                            UPDATE Siparisler
                            SET IndirimKodu = @Kod,
                                ToplamTutar = @IndirimliTutar
                            WHERE SiparisId = @SiparisId;";

                        using (var cmdSiparis = new SqlCommand(siparisGuncelleSql, baglanti, islem))
                        {
                            cmdSiparis.Parameters.Add("@Kod", SqlDbType.NVarChar, 50).Value = kod.Kod;
                            cmdSiparis.Parameters.Add("@IndirimliTutar", SqlDbType.Decimal).Value = indirimliTutar;
                            cmdSiparis.Parameters.Add("@SiparisId", SqlDbType.Int).Value = siparisId;
                            int etkilenenSiparis = cmdSiparis.ExecuteNonQuery();
                            if (etkilenenSiparis == 0)
                                throw new InvalidOperationException("İlgili sipariş bulunamadı.");
                        }

                        islem.Commit();
                        return indirimliTutar;
                    }
                    catch
                    {
                        islem.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
