using System.Globalization;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraScheduler;
using DevExpress.XtraScheduler.Views;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Concrete;
using SeraTakip.Entities.Enums;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;

namespace SeraTakip.UI.Moduller;

/// <summary>
/// Bakım kayıtlarını aylık, haftalık ya da liste görünümünde gösterir.
/// Planlanmış bir bakım sürüklenip başka bir güne bırakılınca planlanan tarihi güncellenir;
/// çift tıklanan bakım "Bakım planı" ekranında açılır, boş bir güne çift tıklanınca o güne yeni bakım planlanır.
/// </summary>
internal sealed class BakimTakvimi : ModulKontrolu
{
    private enum Gorunum
    {
        Ay,
        Hafta,
        Liste
    }

    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly Font RandevuFontu = new("Segoe UI", 8.75f);
    private static readonly Font BakimliGunFontu = new("Segoe UI", 9.75f, FontStyle.Bold);

    /// <summary>Liste görünümünde bir sayfada gösterilen gün sayısı.</summary>
    private const int ListeGunSayisi = 30;

    // Takvimdeki durum şeridinin anahtarları
    private const int DurumPlanlandi = 0;
    private const int DurumGecikmis = 1;
    private const int DurumYapildi = 2;
    private const int DurumIptal = 3;

    private readonly BakimKaydiServisi _servis = new();
    private readonly SchedulerDataStorage _depo = new();
    private readonly SchedulerControl _takvim;
    private readonly CalendarControl _kucukTakvim;
    private readonly HashSet<DateTime> _bakimliGunler = [];
    private readonly LabelControl _aralikEtiketi;
    private readonly CheckButton _btnAy;
    private readonly CheckButton _btnHafta;
    private readonly CheckButton _btnListe;
    private readonly CheckEdit _tamamlananlar;
    private readonly Lejant _turLejanti;
    private readonly Dictionary<Appointment, BakimKaydi> _kayitlar = [];
    private List<BakimKaydi> _tumKayitlar = [];
    private Gorunum _gorunum = Gorunum.Ay;
    private bool _gorunumUygulaniyor;

    public BakimTakvimi()
        : base("Bakım takvimi",
            "Bakımları takvimde görün; planlanmış bir bakımı sürükleyip başka bir güne bırakarak tarihini değiştirin.",
            Ikonlar.Takvim)
    {
        _takvim = TakvimiOlustur();

        // --- Araç çubuğu: dönemler arasında gezinme, görünüm ve seçenekler ---
        var btnOnceki = IkonDugmesi(Ikonlar.Onceki, "Önceki dönem (Ctrl+Sol ok)");
        var btnBugun = Dugmeler.Olustur("Bugün", null, "Bugünün bulunduğu döneme git");
        var btnSonraki = IkonDugmesi(Ikonlar.Sonraki, "Sonraki dönem (Ctrl+Sağ ok)");
        btnOnceki.Click += (_, _) => DonemKaydir(-1);
        btnSonraki.Click += (_, _) => DonemKaydir(1);
        btnBugun.Click += (_, _) => GorunumuUygula(_gorunum, DateTime.Today);

        _aralikEtiketi = new LabelControl { AutoSizeMode = LabelAutoSizeMode.Horizontal, Margin = Bosluk(10, 4, 0, 0) };
        _aralikEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 14f);
        _aralikEtiketi.Appearance.ForeColor = YesilTema.Yazi;

        var sol = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false, BackColor = YesilTema.Zemin };
        sol.Controls.AddRange([btnOnceki, btnBugun, btnSonraki, _aralikEtiketi]);

        _btnAy = Dugmeler.Filtre("Ay");
        _btnHafta = Dugmeler.Filtre("Hafta");
        _btnListe = Dugmeler.Filtre("Liste");
        _btnAy.ToolTip = "Ayın tamamını göster";
        _btnHafta.ToolTip = "Bir haftayı, her günün bakımlarını alt alta göstererek aç";
        _btnListe.ToolTip = $"Önümüzdeki {ListeGunSayisi} günün bakımlarını ayrıntılı liste olarak göster";
        _btnAy.Checked = true;
        _btnAy.CheckedChanged += (_, _) => GorunumSecildi(_btnAy, Gorunum.Ay);
        _btnHafta.CheckedChanged += (_, _) => GorunumSecildi(_btnHafta, Gorunum.Hafta);
        _btnListe.CheckedChanged += (_, _) => GorunumSecildi(_btnListe, Gorunum.Liste);

        _tamamlananlar = new CheckEdit { Text = "Yapılan ve iptal edilenleri göster", Checked = true };
        _tamamlananlar.Properties.AutoWidth = true;
        _tamamlananlar.CheckedChanged += (_, _) => RandevulariOlustur();

        var btnYazdir = Dugmeler.Olustur("Yazdır", Ikonlar.Yazdir, "Takvimin baskı önizlemesini aç");
        btnYazdir.Click += (_, _) => _takvim.ShowPrintPreview();
        btnYazdir.Margin = new Padding(0);

        var sag = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            WrapContents = false,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor = YesilTema.Zemin
        };
        _btnListe.Margin = Bosluk(0, 3, 16, 0);
        _btnHafta.Margin = Bosluk(0, 3, 6, 0);
        _btnAy.Margin = Bosluk(0, 3, 6, 0);
        _tamamlananlar.Margin = Bosluk(0, 8, 20, 0);
        sag.Controls.AddRange([btnYazdir, _btnListe, _btnHafta, _btnAy, _tamamlananlar]);

        var aracCubugu = new Panel { Height = Px(48), BackColor = YesilTema.Zemin, Padding = Bosluk(0, 0, 0, 12) };
        aracCubugu.Controls.Add(sol);
        aracCubugu.Controls.Add(sag);

        // --- Sol kart: küçük ay takvimi ve renk açıklamaları ---
        // Küçük takvim büyük takvime bağlanmaz: bir güne tıklanınca o gün seçili görünümde (ay/hafta/liste) açılır.
        // Bakım olan günler kalın, gösterilen dönem vurgulu yazılır.
        _kucukTakvim = new CalendarControl
        {
            Dock = DockStyle.Top,
            Height = Px(260),
            ShowTodayButton = false,
            ShowClearButton = false,
            ShowWeekNumbers = false,
            FirstDayOfWeek = DayOfWeek.Monday,
            SelectionMode = DevExpress.XtraEditors.Repository.CalendarSelectionMode.Multiple,
            HighlightSelection = true,
            SyncSelectionWithEditValue = false,
            UpdateSelectionWhenNavigating = false,
            UpdateDateTimeWhenNavigating = false
        };
        _kucukTakvim.CustomDrawDayNumberCell += (_, e) =>
        {
            if (!e.Inactive && _bakimliGunler.Contains(e.Date.Date))
                e.Style.Font = BakimliGunFontu;
        };
        _kucukTakvim.DateTimeChanged += (_, _) =>
        {
            if (!_gorunumUygulaniyor)
                GorunumuUygula(_gorunum, _kucukTakvim.DateTime);
        };

        _turLejanti = new Lejant("Bu dönemdeki bakımlar");
        var durumLejanti = new Lejant("Sol şerit: bakımın durumu", seritli: true);
        durumLejanti.Doldur(
        [
            new LejantOgesi(YesilTema.Bilgi, "Planlandı"),
            new LejantOgesi(YesilTema.Kritik, "Gecikti (! ile işaretli)"),
            new LejantOgesi(YesilTema.Basarili, "Yapıldı (✓ ile işaretli)"),
            new LejantOgesi(YesilTema.Pasif, "İptal edildi")
        ]);

        var bosluk1 = new Panel { Dock = DockStyle.Top, Height = Px(12), BackColor = YesilTema.Kart };
        var bosluk2 = new Panel { Dock = DockStyle.Top, Height = Px(4), BackColor = YesilTema.Kart };

        var solKart = new KartPanel();
        // Dock=Top kontroller ters sırada üst üste dizilir; bu yüzden alttan üste eklenir.
        solKart.Icerik.Controls.AddRange([durumLejanti, bosluk2, _turLejanti, bosluk1, _kucukTakvim]);

        // --- Sağ kart: takvim ---
        var takvimKarti = new KartPanel("Bakımlar",
            "Sürükle-bırak: tarihi değiştir · Bakıma çift tıkla: aç · Boş güne çift tıkla: yeni bakım · Sağ tık: işlemler");
        takvimKarti.Icerik.Controls.Add(_takvim);

        var govde = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, BackColor = YesilTema.Zemin };
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, Px(290)));
        govde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        govde.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        solKart.Dock = DockStyle.Fill;
        takvimKarti.Dock = DockStyle.Fill;
        solKart.Margin = Bosluk(0, 0, 14, 0);
        takvimKarti.Margin = new Padding(0);
        govde.Controls.Add(solKart, 0, 0);
        govde.Controls.Add(takvimKarti, 1, 0);

        UstAlanEkle(aracCubugu);
        IcerikEkle(govde);

        GorunumuUygula(Gorunum.Ay, DateTime.Today);
    }

    public override void Yenile()
    {
        try
        {
            UseWaitCursor = true;
            _tumKayitlar = _servis.Listele();
            RandevulariOlustur();
            YenilenmeliMi = false;
        }
        catch (Exception ex)
        {
            HataGoster("Takvim yüklenemedi", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.F5:
                Yenile();
                return true;
            case Keys.Control | Keys.Left:
                DonemKaydir(-1);
                return true;
            case Keys.Control | Keys.Right:
                DonemKaydir(1);
                return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ------------------------------------------------------------------ Takvim

    private SchedulerControl TakvimiOlustur()
    {
        // Etiket (renk) = bakım türü; durum şeridi = planlandı / gecikti / yapıldı / iptal
        _depo.Appointments.Statuses.Clear();
        _depo.Appointments.Statuses.Add(DurumPlanlandi, AppointmentStatusType.Custom, "Planlandı", "Planlandı", new SolidBrush(YesilTema.Bilgi));
        _depo.Appointments.Statuses.Add(DurumGecikmis, AppointmentStatusType.Custom, "Gecikti", "Gecikti", new SolidBrush(YesilTema.Kritik));
        _depo.Appointments.Statuses.Add(DurumYapildi, AppointmentStatusType.Custom, "Yapıldı", "Yapıldı", new SolidBrush(YesilTema.Basarili));
        _depo.Appointments.Statuses.Add(DurumIptal, AppointmentStatusType.Custom, "İptal", "İptal", new SolidBrush(YesilTema.Pasif));

        var takvim = new SchedulerControl
        {
            DataStorage = _depo,
            Dock = DockStyle.Fill,
            ActiveViewType = SchedulerViewType.Month
        };

        // Bakımlar gün bazında planlandığı için yalnızca ay (haftalık için tek satırlık ay) ve liste görünümleri kullanılır.
        // Saat cetvelli görünümler kapatılır; küçük takvimde bir güne tıklamak da görünümü değiştirmez.
        takvim.DayView.Enabled = false;
        takvim.WorkWeekView.Enabled = false;
        takvim.FullWeekView.Enabled = false;
        takvim.WeekView.Enabled = false;
        takvim.TimelineView.Enabled = false;
        takvim.YearView.Enabled = false;
        takvim.GanttView.Enabled = false;
        takvim.DateNavigationBar.Visible = false; // dönem gezinmesi araç çubuğunda
        takvim.OptionsView.NavigationButtons.Visibility = NavigationButtonVisibility.Never;

        var izinler = takvim.OptionsCustomization;
        izinler.AllowAppointmentCreate = UsedAppointmentType.None;
        izinler.AllowAppointmentDelete = UsedAppointmentType.None;
        izinler.AllowAppointmentResize = UsedAppointmentType.None;
        izinler.AllowAppointmentCopy = UsedAppointmentType.None;
        izinler.AllowInplaceEditor = UsedAppointmentType.None;
        izinler.AllowAppointmentDrag = UsedAppointmentType.Custom;
        izinler.AllowAppointmentMultiSelect = false;
        izinler.AllowDisplayAppointmentFlyout = true;

        takvim.MonthView.ShowWeekend = true;
        takvim.MonthView.CompressWeekend = false;
        takvim.MonthView.AppointmentDisplayOptions.AppointmentInterspacing = Px(2);
        takvim.MonthView.Appearance.Appointment.Font = RandevuFontu; // ayda bir hücreye daha çok bakım sığsın

        // Seçili gün yalnızca takvim odaktayken gösterilir; aksi hâlde bugünün hücresi koyu yeşille kaplanıyordu.
        takvim.OptionsView.HideSelection = true;
        takvim.AgendaView.DayCount = ListeGunSayisi;
        takvim.OptionsView.ToolTipVisibility = ToolTipVisibility.Standard;

        // Yalnızca planlanmış bakımlar sürüklenebilir.
        takvim.AllowAppointmentDrag += (_, e) =>
            e.Allow = _kayitlar.TryGetValue(e.Appointment, out var kayit) && kayit.Durum == BakimDurumu.Planlandi;
        takvim.AppointmentDrop += RandevuBirakildi;
        takvim.EditAppointmentFormShowing += (_, e) =>
        {
            // Hazır randevu formu yerine bakım "Bakım planı" ekranında açılır.
            e.Handled = true;
            if (_kayitlar.TryGetValue(e.Appointment, out var kayit))
                GitIste(ModulAnahtari.BakimPlani, kayitId: kayit.Id);
        };
        takvim.MouseDoubleClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left && _gorunum != Gorunum.Liste && takvim.SelectedAppointments.Count == 0)
                YeniBakimPlanla(takvim.SelectedInterval.Start.Date);
        };
        takvim.PopupMenuShowing += MenuyuHazirla;
        takvim.AppointmentViewInfoCustomizing += (_, e) =>
        {
            if (!_kayitlar.TryGetValue(e.ViewInfo.Appointment, out var kayit))
                return;
            if (kayit.Durum != BakimDurumu.Planlandi)
                e.ViewInfo.Appearance.ForeColor = YesilTema.SolukYazi;
            else if (kayit.GecikmisMi)
                e.ViewInfo.Appearance.ForeColor = YesilTema.Kritik;
        };
        takvim.CustomizeAppointmentFlyout += (_, e) =>
        {
            // Tüm gün süren kayıtta bitiş ertesi gün göründüğü için gizlenir; durum (planlandı/gecikti...) gösterilir.
            e.ShowEndDate = false;
            e.ShowReminder = false;
            e.ShowStatus = true;
        };

        takvim.VisibleIntervalChanged += (_, _) => DonemBilgisiniGuncelle();
        takvim.ActiveViewChanged += (_, _) => DonemBilgisiniGuncelle();
        return takvim;
    }

    /// <summary>Takvimdeki randevuları, yüklenmiş bakım kayıtlarından yeniden oluşturur.</summary>
    private void RandevulariOlustur()
    {
        bool tamamlananlarGorunsun = _tamamlananlar.Checked;

        _takvim.BeginUpdate();
        try
        {
            _depo.Appointments.Clear();
            _kayitlar.Clear();

            // Her bakım türü bir etiket; rengi türün renginin açık tonu (yazı okunaklı kalsın diye).
            _depo.Appointments.Labels.Clear();
            foreach (var tur in _tumKayitlar.Select(k => k.BakimTuru).DistinctBy(t => t.Id).OrderBy(t => t.Ad))
            {
                var renk = AcikTon(YesilTema.RenkOku(tur.RenkKodu, YesilTema.Ana), 0.72);
                _depo.Appointments.Labels.Add(tur.Id, tur.Ad, tur.Ad, renk);
            }

            foreach (var kayit in _tumKayitlar)
            {
                if (!tamamlananlarGorunsun && kayit.Durum != BakimDurumu.Planlandi)
                    continue;

                var randevu = _depo.CreateAppointment(AppointmentType.Normal);
                randevu.AllDay = true;
                randevu.Start = kayit.PlanlananTarih.Date;
                randevu.End = kayit.PlanlananTarih.Date.AddDays(1);
                randevu.Subject = Konu(kayit);
                randevu.Location = kayit.Ekim.Sera.Ad;
                randevu.Description = Ayrinti(kayit);
                randevu.LabelKey = kayit.BakimTuruId;
                randevu.StatusKey = kayit.Durum switch
                {
                    BakimDurumu.Yapildi => DurumYapildi,
                    BakimDurumu.Iptal => DurumIptal,
                    _ => kayit.GecikmisMi ? DurumGecikmis : DurumPlanlandi
                };
                _depo.Appointments.Add(randevu);
                _kayitlar[randevu] = kayit;
            }
        }
        finally
        {
            _takvim.EndUpdate();
        }

        _bakimliGunler.Clear();
        _bakimliGunler.UnionWith(_kayitlar.Values.Select(k => k.PlanlananTarih.Date));
        _kucukTakvim.Refresh();
        DonemBilgisiniGuncelle();
    }

    private static string Konu(BakimKaydi kayit)
    {
        string isaret = kayit.Durum switch
        {
            BakimDurumu.Yapildi => "✓ ",
            BakimDurumu.Iptal => "✕ ",
            _ => kayit.GecikmisMi ? "! " : string.Empty
        };
        return $"{isaret}{kayit.BakimTuru.Ad} · {kayit.Ekim.BitkiTuru.Ad}";
    }

    private static string Ayrinti(BakimKaydi kayit)
    {
        var satirlar = new List<string>
        {
            $"Sorumlu: {kayit.Personel?.AdSoyad ?? "atanmadı"}",
            $"Durum: {EnumMetni.Al(kayit.Durum)}" + (kayit.YapilmaTarihi is DateTime yapilma ? $" ({yapilma:dd.MM.yyyy})" : string.Empty)
        };
        if (kayit.Malzeme is not null)
            satirlar.Add($"Malzeme: {kayit.Malzeme.Ad} {kayit.KullanilanMiktar:#,##0.##} {kayit.Malzeme.Birim}");
        if (!string.IsNullOrWhiteSpace(kayit.Aciklama))
            satirlar.Add(kayit.Aciklama);
        return string.Join(Environment.NewLine, satirlar);
    }

    private static Color AcikTon(Color renk, double oran) => Color.FromArgb(
        (int)(renk.R + (255 - renk.R) * oran),
        (int)(renk.G + (255 - renk.G) * oran),
        (int)(renk.B + (255 - renk.B) * oran));

    // ------------------------------------------------------------------ Gezinme ve görünüm

    private void GorunumSecildi(CheckButton dugme, Gorunum gorunum)
    {
        if (!dugme.Checked || _gorunumUygulaniyor)
            return;

        // Bugün şu an gösterilen dönemdeyse yeni görünüm bugünü içeren dönemle açılır.
        var aralik = _takvim.ActiveView.GetVisibleIntervals();
        bool bugunGorunuyor = aralik.Count > 0 && aralik.Start <= DateTime.Today && DateTime.Today < aralik.End;
        GorunumuUygula(gorunum, bugunGorunuyor ? DateTime.Today : OdakTarihi());
    }

    /// <summary>
    /// Görünümü değiştirir ve verilen tarihi içeren dönemi açar:
    /// ay → tarihin ayı, hafta → tarihin haftası, liste → tarihten başlayan günler.
    /// </summary>
    private void GorunumuUygula(Gorunum gorunum, DateTime tarih)
    {
        _gorunum = gorunum;
        _gorunumUygulaniyor = true;
        _takvim.BeginUpdate();
        try
        {
            tarih = tarih.Date;
            switch (gorunum)
            {
                case Gorunum.Ay:
                    var ayBasi = new DateTime(tarih.Year, tarih.Month, 1);
                    _takvim.MonthView.WeekCount = AydakiHaftaSayisi(ayBasi);
                    _takvim.ActiveViewType = SchedulerViewType.Month;
                    _takvim.Start = ayBasi;
                    break;
                case Gorunum.Hafta:
                    _takvim.MonthView.WeekCount = 1;
                    _takvim.ActiveViewType = SchedulerViewType.Month;
                    _takvim.Start = HaftaBasi(tarih);
                    break;
                default:
                    _takvim.AgendaView.DayCount = ListeGunSayisi;
                    _takvim.ActiveViewType = SchedulerViewType.Agenda;
                    _takvim.Start = tarih;
                    break;
            }

            _btnAy.Checked = gorunum == Gorunum.Ay;
            _btnHafta.Checked = gorunum == Gorunum.Hafta;
            _btnListe.Checked = gorunum == Gorunum.Liste;
            _kucukTakvim.DateTime = tarih;
        }
        finally
        {
            _takvim.EndUpdate();
            _gorunumUygulaniyor = false;
        }

        DonemBilgisiniGuncelle();
    }

    private void DonemKaydir(int yon)
    {
        var odak = OdakTarihi();
        GorunumuUygula(_gorunum, _gorunum switch
        {
            Gorunum.Ay => odak.AddMonths(yon),
            Gorunum.Hafta => odak.AddDays(7 * yon),
            _ => _takvim.Start.AddDays(ListeGunSayisi * yon)
        });
    }

    /// <summary>Şu an gösterilen dönemi temsil eden tarih (ay görünümünde ayın ortası, diğerlerinde ilk gün).</summary>
    private DateTime OdakTarihi()
    {
        var aralik = _takvim.ActiveView.GetVisibleIntervals();
        if (aralik.Count == 0)
            return _takvim.Start.Date;
        return _gorunum == Gorunum.Ay
            ? aralik.Start.AddDays((aralik.End - aralik.Start).TotalDays / 2).Date
            : aralik.Start.Date;
    }

    private static DateTime HaftaBasi(DateTime tarih) => tarih.AddDays(-(((int)tarih.DayOfWeek + 6) % 7));

    private static int AydakiHaftaSayisi(DateTime ayBasi)
    {
        int bosGun = (ayBasi - HaftaBasi(ayBasi)).Days;
        return (bosGun + DateTime.DaysInMonth(ayBasi.Year, ayBasi.Month) + 6) / 7;
    }

    /// <summary>Araç çubuğundaki dönem başlığını ve soldaki bakım türü sayılarını günceller.</summary>
    private void DonemBilgisiniGuncelle()
    {
        if (_gorunumUygulaniyor)
            return;
        var aralik = _takvim.ActiveView.GetVisibleIntervals();
        if (aralik.Count == 0)
            return;

        var bas = aralik.Start.Date;
        var bit = aralik.End.Date.AddDays(-1);
        if (_gorunum == Gorunum.Ay)
        {
            // Ay görünümünde önceki/sonraki aydan taşan günler sayılmaz.
            var odak = OdakTarihi();
            bas = new DateTime(odak.Year, odak.Month, 1);
            bit = bas.AddMonths(1).AddDays(-1);
            _aralikEtiketi.Text = bas.ToString("MMMM yyyy", Turkce);
        }
        else
        {
            _aralikEtiketi.Text = bas.Year != bit.Year
                ? $"{bas.ToString("d MMMM yyyy", Turkce)} – {bit.ToString("d MMMM yyyy", Turkce)}"
                : bas.Month == bit.Month
                    ? $"{bas.Day} – {bit.ToString("d MMMM yyyy", Turkce)}"
                    : $"{bas.ToString("d MMMM", Turkce)} – {bit.ToString("d MMMM yyyy", Turkce)}";
        }

        _kucukTakvim.SelectedRanges.Clear();
        _kucukTakvim.SelectedRanges.Add(new DateRange(bas, bit.AddDays(1)));

        var donemdekiler = _kayitlar.Values.Where(k => k.PlanlananTarih.Date >= bas && k.PlanlananTarih.Date <= bit).ToList();
        _turLejanti.Doldur(donemdekiler
            .GroupBy(k => k.BakimTuru.Id)
            .Select(g => (Tur: g.First().BakimTuru, Sayi: g.Count()))
            .OrderByDescending(x => x.Sayi)
            .Select(x => new LejantOgesi(YesilTema.RenkOku(x.Tur.RenkKodu, YesilTema.Ana), x.Tur.Ad, x.Sayi.ToString(Turkce))));
    }

    // ------------------------------------------------------------------ İşlemler

    private void RandevuBirakildi(object? sender, AppointmentDragEventArgs e)
    {
        if (!_kayitlar.TryGetValue(e.SourceAppointment, out var kayit))
        {
            e.Allow = false;
            return;
        }

        var yeniTarih = e.EditedAppointment.Start.Date;
        if (yeniTarih == kayit.PlanlananTarih.Date)
            return;

        try
        {
            _servis.TarihiDegistir(kayit.Id, yeniTarih);
        }
        catch (Exception ex)
        {
            e.Allow = false;
            XtraMessageBox.Show(FindForm(), ex.Message, "Bakım taşınamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        BildirimGonder($"{kayit.BakimTuru.Ad} ({kayit.Ekim.BitkiTuru.Ad}) {yeniTarih.ToString("d MMMM", Turkce)} tarihine taşındı.");
        VeriDegistiBildir();

        // Gecikme durumu ve renkler yeni tarihe göre yeniden hesaplansın.
        BeginInvoke(Yenile);
    }

    private void MenuyuHazirla(object? sender, PopupMenuShowingEventArgs e)
    {
        e.Menu.Items.Clear();

        if (e.MenuType == SchedulerMenuType.AppointmentMenu &&
            _takvim.SelectedAppointments.Count == 1 &&
            _kayitlar.TryGetValue(_takvim.SelectedAppointments[0], out var kayit))
        {
            e.Menu.Items.Add(MenuOgesi("Bakım planında aç", Ikonlar.Ac, () => GitIste(ModulAnahtari.BakimPlani, kayitId: kayit.Id)));
            if (kayit.Durum == BakimDurumu.Planlandi)
                e.Menu.Items.Add(MenuOgesi("Yapıldı olarak işaretle", Ikonlar.Tamamla, () => Tamamla(kayit)));
            return;
        }

        if (e.MenuType == SchedulerMenuType.DefaultMenu && _gorunum != Gorunum.Liste)
        {
            var gun = _takvim.SelectedInterval.Start.Date;
            e.Menu.Items.Add(MenuOgesi($"{gun.ToString("d MMMM", Turkce)} için bakım planla", Ikonlar.Ekle, () => YeniBakimPlanla(gun)));
            e.Menu.Items.Add(MenuOgesi("Bugüne git", Ikonlar.Takvim, () => GorunumuUygula(_gorunum, DateTime.Today)));
            return;
        }

        e.Allow = false;
    }

    private static SchedulerMenuItem MenuOgesi(string metin, SvgImage ikon, Action islem)
    {
        var oge = new SchedulerMenuItem(metin, (_, _) => islem());
        oge.ImageOptions.SvgImage = ikon;
        oge.ImageOptions.SvgImageSize = new Size(Px(16), Px(16));
        return oge;
    }

    private void Tamamla(BakimKaydi kayit)
    {
        try
        {
            _servis.Tamamla(kayit.Id);
            BildirimGonder($"{kayit.BakimTuru.Ad} ({kayit.Ekim.BitkiTuru.Ad}) yapıldı olarak işaretlendi.");
            VeriDegistiBildir();
            Yenile();
        }
        catch (Exception ex)
        {
            HataGoster("Bakım güncellenemedi", ex);
        }
    }

    private void YeniBakimPlanla(DateTime gun) =>
        GitIste(ModulAnahtari.BakimPlani, yeniKayitDegerleri: new Dictionary<string, object?>
        {
            [nameof(BakimKaydi.PlanlananTarih)] = gun.Date
        });

    private static SimpleButton IkonDugmesi(SvgImage ikon, string ipucu)
    {
        var dugme = Dugmeler.Olustur(string.Empty, ikon, ipucu);
        dugme.Width = Px(40);
        dugme.Margin = Bosluk(0, 0, 6, 0);
        dugme.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
        return dugme;
    }
}
