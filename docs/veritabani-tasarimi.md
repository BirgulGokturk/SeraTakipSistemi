# Veritabanı Tasarımı

Veritabanı: **SQLite**, erişim: **Entity Framework Core (Code First)**.
Tablolar C# sınıflarından (`src/SeraTakip.Entities/Concrete`) üretilir; ilişkiler ve kısıtlar `src/SeraTakip.DataAccess/Configurations` içinde tanımlıdır.

## ER şeması

```mermaid
erDiagram
    Seralar ||--o{ Ekimler : "içerir"
    BitkiTurleri ||--o{ Ekimler : "ekilir"
    Ekimler ||--o{ BakimKayitlari : "bakım görür"
    BakimTurleri ||--o{ BakimKayitlari : "türüdür"
    Personeller |o--o{ BakimKayitlari : "yapar"
    Malzemeler |o--o{ BakimKayitlari : "kullanılır"
    Seralar ||--o{ OrtamOlcumleri : "ölçülür"
    Ekimler ||--o{ Hasatlar : "verir"

    Seralar {
        int Id PK
        string Ad UK
        string Konum
        real AlanM2
        string Tip
        bool Aktif
    }
    BitkiTurleri {
        int Id PK
        string Ad UK
        string Kategori
        real MinSicaklik
        real MaxSicaklik
        int MinNem
        int MaxNem
        int SulamaAraligiGun
        int HasatSuresiGun
    }
    Ekimler {
        int Id PK
        int SeraId FK
        int BitkiTuruId FK
        datetime EkimTarihi
        int FideSayisi
        datetime TahminiHasatTarihi
        string Durum
        string Notlar
    }
    BakimTurleri {
        int Id PK
        string Ad UK
        string Aciklama
        int VarsayilanTekrarGun
        string RenkKodu
    }
    BakimKayitlari {
        int Id PK
        int EkimId FK
        int BakimTuruId FK
        int PersonelId FK "boş olabilir"
        int MalzemeId FK "boş olabilir"
        real KullanilanMiktar
        datetime PlanlananTarih
        datetime YapilmaTarihi
        string Durum
        string Aciklama
    }
    Personeller {
        int Id PK
        string AdSoyad
        string Gorev
        string Telefon
        bool Aktif
    }
    Malzemeler {
        int Id PK
        string Ad UK
        string Tur
        string Birim
        real StokMiktari
        real KritikStokSeviyesi
    }
    OrtamOlcumleri {
        int Id PK
        int SeraId FK
        datetime OlcumZamani
        real Sicaklik
        int Nem
        int ToprakNemi
    }
    Hasatlar {
        int Id PK
        int EkimId FK
        datetime HasatTarihi
        real MiktarKg
        string Kalite
        string Notlar
    }
```

Her tabloda ayrıca kaydın ne zaman oluşturulduğunu tutan `OlusturmaTarihi` sütunu vardır.

## İlişkiler ve silme kuralları

| İlişki | Tür | Silme kuralı | Anlamı |
|---|---|---|---|
| Sera → Ekim | 1 – N | Kısıtla (Restrict) | Ekimi olan sera silinemez |
| BitkiTuru → Ekim | 1 – N | Kısıtla | Ekimde kullanılan bitki türü silinemez |
| Ekim → BakimKaydi | 1 – N | Zincirleme (Cascade) | Ekim silinince bakım kayıtları da silinir |
| BakimTuru → BakimKaydi | 1 – N | Kısıtla | Kullanılan bakım türü silinemez |
| Personel → BakimKaydi | 0..1 – N | Boşalt (SetNull) | Personel silinirse kayıt kalır, personel alanı boşalır |
| Malzeme → BakimKaydi | 0..1 – N | Boşalt (SetNull) | Malzeme silinirse kayıt kalır, malzeme alanı boşalır |
| Sera → OrtamOlcumu | 1 – N | Zincirleme | Sera silinince ölçümleri de silinir |
| Ekim → Hasat | 1 – N | Zincirleme | Ekim silinince hasat kayıtları da silinir |

## Tasarım kararları

- **Enum alanlar metin olarak saklanır** (ör. `Durum = "Planlandi"`). Veritabanı dışarıdan incelendiğinde okunabilir olur.
- **Ondalık sayılar `REAL` olarak saklanır.** SQLite'ta `decimal` türü olmadığı için, sıralama ve toplama yapılabilsin diye `double`'a çevrilir.
- **Benzersiz adlar:** Sera, bitki türü, bakım türü ve malzeme adları tekrar edemez (unique index).
- **Hesaplanan alanlar veritabanına yazılmaz:** `Ekim.GecenGun`, `BakimKaydi.GecikmisMi` ve `Malzeme.StokKritikMi` her seferinde koddan hesaplanır.
- **İndeksler:** `Ekimler.EkimTarihi`, `BakimKayitlari.PlanlananTarih` ve `Durum`, `OrtamOlcumleri(SeraId, OlcumZamani)`. Takvim ve grafik sorgularını hızlandırır.
