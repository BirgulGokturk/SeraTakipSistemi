using System.Diagnostics;
using System.Globalization;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using SeraTakip.Business.Exceptions;
using SeraTakip.Business.Services;
using SeraTakip.Entities.Abstract;
using SeraTakip.UI.Kontroller;
using SeraTakip.UI.Moduller.Alanlar;
using SeraTakip.UI.Tema;
using static SeraTakip.UI.Tema.Olcek;
using Padding = System.Windows.Forms.Padding;

namespace SeraTakip.UI.Moduller;

/// <summary>
/// Bir tablonun kayıtlarını listeleyen ve seçili kaydı yan taraftaki formda düzenleten ekran.
/// Dokuz tablonun tamamı bu tek sınıfla, <see cref="ModulTanimi{T}"/>'deki ayarlara göre oluşturulur.
///
/// Ekran düzeni:
///   [Başlık]
///   [Araç çubuğu: Yeni · Sil | Yenile · Excel · Yazdır            Arama]
///   [Kayıt listesi kartı (hızlı filtreler + tablo)] [Form kartı (gruplu alanlar + Kaydet/Vazgeç)]
/// </summary>
internal sealed class KayitModulu<T> : ModulKontrolu where T : BaseEntity, new()
{
    private const string TumuFiltresi = "Tümü";
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly ModulTanimi<T> _tanim;
    private readonly KayitServisi<T> _servis;

    private readonly GridControl _tablo;
    private readonly GridView _gorunum;
    private readonly SearchControl _arama;
    private readonly KartPanel _listeKarti;
    private readonly KartPanel _formKarti;
    private readonly LayoutControl _form;
    private readonly Panel _hataAlani;
    private readonly LabelControl _hataEtiketi;
    private readonly SimpleButton _btnYeni;
    private readonly SimpleButton _btnSil;
    private readonly SimpleButton _btnKaydet;
    private readonly SimpleButton _btnVazgec;
    private readonly Dictionary<AlanTanimi, BaseEdit> _editorler = [];
    private readonly List<(HizliFiltre<T> Filtre, CheckButton Dugme)> _filtreler = [];
    private readonly List<(EkIslem<T> Islem, SimpleButton Dugme)> _ekIslemler = [];

    private List<T> _tumKayitlar = [];
    private HizliFiltre<T>? _aktifFiltre;

    /// <summary>Formda gösterilen kaydın kopyası (Id = 0 ise yeni kayıt).</summary>
    private T? _duzenlenen;

    private bool _degisti;
    private bool _formDolduruluyor;
    private bool _secimDegisiyor;
    private bool _listeYenilenmeli;
    private bool _sutunlarSigdirildi;

    public KayitModulu(ModulTanimi<T> tanim) : base(tanim.Baslik, tanim.Aciklama, tanim.Ikon)
    {
        _tanim = tanim;
        _servis = tanim.ServisOlustur();

        // --- Araç çubuğu ---
        _btnYeni = Dugmeler.Olustur($"Yeni {tanim.TekilAd}", Ikonlar.Ekle, "Yeni kayıt ekle (Ctrl+N)", birincil: true);
        _btnSil = Dugmeler.Olustur("Sil", Ikonlar.Sil, "Seçili kaydı sil (Delete)");
        var btnYenile = Dugmeler.Olustur("Yenile", Ikonlar.Yenile, "Listeyi veritabanından yeniden yükle (F5)");
        var btnExcel = Dugmeler.Olustur("Excel'e aktar", Ikonlar.Excel, "Listeyi Excel dosyası olarak kaydet");
        var btnYazdir = Dugmeler.Olustur("Yazdır", Ikonlar.Yazdir, "Listenin baskı önizlemesini aç");

        _btnYeni.Click += (_, _) => YeniKayit();
        _btnSil.Click += (_, _) => Sil();
        btnYenile.Click += (_, _) =>
        {
            if (DegisiklikleriSor())
                VeriyiYukle(SeciliSatir?.Id);
        };
        btnExcel.Click += (_, _) => ExceleAktar();
        btnYazdir.Click += (_, _) => _tablo!.ShowRibbonPrintPreview(); // tıklandığında tablo oluşturulmuş olur

        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, BackColor = YesilTema.Zemin, Padding = new Padding(0) };
        dugmeler.Controls.AddRange([_btnYeni, _btnSil, Ayirici(), btnYenile, btnExcel, btnYazdir]);

        _arama = new SearchControl { Dock = DockStyle.Right, Width = Px(300) };
        _arama.Properties.AutoHeight = false;
        _arama.Properties.NullValuePrompt = $"{tanim.Baslik} içinde ara...";
        _arama.Properties.ShowDefaultButtonsMode = DevExpress.XtraEditors.Repository.ShowDefaultButtonsMode.AutoShowClear;

        var aracCubugu = new Panel { Height = Px(48), BackColor = YesilTema.Zemin, Padding = Bosluk(0, 0, 0, 12) };
        aracCubugu.Controls.Add(dugmeler);
        aracCubugu.Controls.Add(_arama);

        // --- Kayıt listesi kartı ---
        (_tablo, _gorunum) = Tablolar.Olustur("Gösterilecek kayıt yok",
            $"Yeni bir {tanim.TekilAd} eklemek için “Yeni {tanim.TekilAd}” düğmesini kullanın.");
        _arama.Client = _tablo;
        KolonlariOlustur();

        _listeKarti = new KartPanel("Kayıt listesi", " ");
        _listeKarti.Icerik.Controls.Add(_tablo);
        if (tanim.Filtreler.Count > 0)
            _listeKarti.Icerik.Controls.Add(FiltreleriOlustur());

        // --- Form kartı ---
        _formKarti = new KartPanel($"{BuyukHarfle(tanim.TekilAd)} bilgileri", " ");
        _form = FormuOlustur();

        _hataEtiketi = new LabelControl
        {
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            AllowHtmlString = true
        };
        _hataEtiketi.Appearance.ForeColor = YesilTema.Kritik;
        _hataEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        _hataAlani = new Panel { Dock = DockStyle.Top, Visible = false, BackColor = YesilTema.KritikZemin, Padding = Bosluk(10, 8, 10, 8) };
        _hataAlani.Controls.Add(_hataEtiketi);

        _btnKaydet = Dugmeler.Olustur("Kaydet", Ikonlar.Kaydet, "Değişiklikleri kaydet (Ctrl+S)", birincil: true);
        _btnVazgec = Dugmeler.Olustur("Vazgeç", Ikonlar.Vazgec, "Değişiklikleri geri al (Esc)");
        _btnKaydet.Click += (_, _) => Kaydet();
        _btnVazgec.Click += (_, _) => Vazgec();

        var altAlan = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = Px(50), ColumnCount = 2, RowCount = 1, BackColor = YesilTema.Kart, Padding = Bosluk(0, 12, 0, 0) };
        altAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        altAlan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        _btnKaydet.Dock = DockStyle.Fill;
        _btnVazgec.Dock = DockStyle.Fill;
        _btnKaydet.Margin = Bosluk(0, 0, 8, 0);
        _btnVazgec.Margin = new Padding(0);
        altAlan.Controls.Add(_btnKaydet, 0, 0);
        altAlan.Controls.Add(_btnVazgec, 1, 0);

        _formKarti.Icerik.Controls.Add(_form);
        _formKarti.Icerik.Controls.Add(_hataAlani);
        EkIslemleriEkle();
        _formKarti.Icerik.Controls.Add(altAlan);

        var formKabi = new Panel { Dock = DockStyle.Right, Width = Px(420), Padding = Bosluk(14, 0, 0, 0), BackColor = YesilTema.Zemin };
        _formKarti.Dock = DockStyle.Fill;
        formKabi.Controls.Add(_formKarti);

        var govde = new Panel { BackColor = YesilTema.Zemin };
        _listeKarti.Dock = DockStyle.Fill;
        govde.Controls.Add(_listeKarti);
        govde.Controls.Add(formKabi);

        UstAlanEkle(aracCubugu);
        IcerikEkle(govde);

        // --- Olaylar ---
        _gorunum.FocusedRowChanged += (_, _) => OdakDegisti();
        _gorunum.BeforeLeaveRow += (_, e) =>
        {
            if (!_secimDegisiyor && _degisti)
                e.Allow = DegisiklikleriSor(listeyiYenile: false);
        };
        _gorunum.RowClick += (_, e) =>
        {
            // Yeni kayıt girerken listede zaten odaklı olan satıra tıklanırsa o kayda dönülür.
            if (_duzenlenen is { Id: 0 } && e.RowHandle == _gorunum.FocusedRowHandle && DegisiklikleriSor())
                KaydiGoster(SeciliSatir);
        };

        DurumuGuncelle();
    }

    private T? SeciliSatir => _gorunum.GetFocusedRow() as T;

    public override void Yenile() => VeriyiYukle(_duzenlenen is { Id: > 0 } d ? d.Id : SeciliSatir?.Id);

    public override void FiltreSec(string filtreAdi)
    {
        var bulunan = _filtreler.FirstOrDefault(f => f.Filtre.Ad == filtreAdi);
        if (bulunan.Dugme is not null)
            bulunan.Dugme.Checked = true;
    }

    public override bool AyrilabilirMi() => DegisiklikleriSor();

    public override void KaydaGit(int kayitId) => VeriyiYukle(kayitId);

    public override void YeniKayitBaslat(IReadOnlyDictionary<string, object?> degerler)
    {
        YeniKayit();
        if (_duzenlenen is not { Id: 0 } yeni)
            return;

        foreach (var (ozellik, deger) in degerler)
            typeof(T).GetProperty(ozellik)?.SetValue(yeni, deger);
        FormuDoldur(yeni);
        DurumuGuncelle();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.N:
                YeniKayit();
                return true;
            case Keys.Control | Keys.S:
                if (_btnKaydet.Enabled)
                    Kaydet();
                return true;
            case Keys.F5:
                if (DegisiklikleriSor())
                    VeriyiYukle(SeciliSatir?.Id);
                return true;
            case Keys.Delete when _tablo.ContainsFocus:
                Sil();
                return true;
            case Keys.Escape when _btnVazgec.Enabled:
                Vazgec();
                return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    // ------------------------------------------------------------------ Liste

    private void KolonlariOlustur()
    {
        foreach (var tanim in _tanim.Kolonlar)
        {
            if (tanim.Alan == KolonTanimi.RozetAlani)
            {
                var rozet = _gorunum.Columns.AddVisible(KolonTanimi.RozetAlani, tanim.Baslik ?? "Durum");
                rozet.UnboundDataType = typeof(string);
                rozet.OptionsColumn.AllowEdit = false;
                rozet.Width = Px(tanim.Genislik ?? 130);
                rozet.MinWidth = Px(tanim.Genislik ?? 130);
                continue;
            }

            Tablolar.KolonEkle(_gorunum, typeof(T), tanim.Alan, tanim.Baslik, tanim.Genislik);
        }

        if (_tanim.Toplam is { } toplam && _gorunum.Columns[toplam.Alan] is { } toplamKolonu)
        {
            _gorunum.OptionsView.ShowFooter = true;
            toplamKolonu.Summary.Add(SummaryItemType.Sum, toplam.Alan, toplam.Bicim);
        }

        if (_tanim.Siralama is { } siralama && _gorunum.Columns[siralama.Alan] is { } siraKolonu)
            siraKolonu.SortOrder = siralama.Azalan ? ColumnSortOrder.Descending : ColumnSortOrder.Ascending;

        _gorunum.CustomUnboundColumnData += (_, e) =>
        {
            if (e.IsGetData && e.Column.FieldName == KolonTanimi.RozetAlani && _tanim.Rozet is not null && e.Row is T satir)
                e.Value = _tanim.Rozet(satir).Metin;
        };
        _gorunum.CustomDrawCell += HucreCiz;
        _gorunum.RowStyle += SatirRengi;
    }

    private void HucreCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (_gorunum.GetRow(e.RowHandle) is not T satir)
            return;

        if (e.Column.FieldName == KolonTanimi.RozetAlani && _tanim.Rozet is not null)
        {
            e.DisplayText = string.Empty;
            e.DefaultDraw();
            DurumCizimi.RozetCiz(e.Cache, e.Bounds, _tanim.Rozet(satir), e.Appearance.Font);
            e.Handled = true;
        }
        else if (_tanim.RenkNoktasi is { } nokta && e.Column.FieldName == nokta.Alan)
        {
            string metin = _gorunum.GetRowCellDisplayText(e.RowHandle, e.Column);
            e.DisplayText = string.Empty;
            e.DefaultDraw();
            var renk = YesilTema.RenkOku(nokta.RenkKodu(satir), YesilTema.Ana);
            DurumCizimi.NoktaliMetinCiz(e.Cache, e.Bounds, metin, renk, e.Appearance.ForeColor, e.Appearance.Font);
            e.Handled = true;
        }
    }

    private void SatirRengi(object? sender, RowStyleEventArgs e)
    {
        if (_tanim.Rozet is null || e.RowHandle < 0 || _gorunum.GetRow(e.RowHandle) is not T satir)
            return;

        switch (_tanim.Rozet(satir).Durum)
        {
            case Durum.Kritik:
                e.Appearance.BackColor = YesilTema.KritikZemin;
                break;
            case Durum.Pasif:
                e.Appearance.ForeColor = YesilTema.Pasif;
                break;
        }
    }

    private FlowLayoutPanel FiltreleriOlustur()
    {
        var alan = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = Px(42),
            WrapContents = false,
            BackColor = YesilTema.Kart,
            Padding = Bosluk(0, 0, 0, 8)
        };

        foreach (var filtre in _tanim.Filtreler)
        {
            var dugme = Dugmeler.Filtre(filtre.Ad);
            dugme.CheckedChanged += (_, _) =>
            {
                if (dugme.Checked && _aktifFiltre != filtre)
                {
                    _aktifFiltre = filtre;
                    ListeyiGoster(_duzenlenen is { Id: > 0 } d ? d.Id : SeciliSatir?.Id);
                }
            };
            _filtreler.Add((filtre, dugme));
            alan.Controls.Add(dugme);
        }

        _aktifFiltre = _filtreler[0].Filtre;
        _filtreler[0].Dugme.Checked = true;
        return alan;
    }

    private void VeriyiYukle(int? secilecekId = null)
    {
        try
        {
            UseWaitCursor = true;
            _tumKayitlar = _servis.Listele();
            foreach (var (alan, editor) in _editorler)
                alan.SecenekleriYukle(editor);

            foreach (var (filtre, dugme) in _filtreler)
                Dugmeler.MetniAyarla(dugme, $"{filtre.Ad}  {_tumKayitlar.Count(filtre.Kosul)}");

            _listeYenilenmeli = false;
            YenilenmeliMi = false;
            ListeyiGoster(secilecekId);
        }
        catch (Exception ex)
        {
            HataGoster("Liste yüklenemedi", ex);
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void ListeyiGoster(int? secilecekId)
    {
        // Seçilecek kayıt etkin filtrede yoksa (ör. az önce "Yapıldı" yapılan bakım) "Tümü" filtresine geçilir.
        if (secilecekId is int arananId && _aktifFiltre is not null && _aktifFiltre.Ad != TumuFiltresi &&
            _tumKayitlar.Any(k => k.Id == arananId) && !_tumKayitlar.Any(k => k.Id == arananId && _aktifFiltre.Kosul(k)))
        {
            var tumu = _filtreler.FirstOrDefault(f => f.Filtre.Ad == TumuFiltresi);
            if (tumu.Dugme is not null)
            {
                _aktifFiltre = tumu.Filtre;
                tumu.Dugme.Checked = true;
            }
        }

        var liste = _aktifFiltre is null ? _tumKayitlar : _tumKayitlar.Where(_aktifFiltre.Kosul).ToList();

        _secimDegisiyor = true;
        try
        {
            _tablo.DataSource = liste;
            if (!_sutunlarSigdirildi && liste.Count > 0)
            {
                // Sütun genişlikleri ilk yüklemede içeriğe göre ayarlanır; sonra kullanıcının ayarı korunur.
                Tablolar.SutunlariSigdir(_gorunum);
                _sutunlarSigdirildi = true;
            }
            int satir = GridControl.InvalidRowHandle;
            if (secilecekId is int id && liste.FindIndex(k => k.Id == id) is var sira and >= 0)
                satir = _gorunum.GetRowHandle(sira);
            if (satir == GridControl.InvalidRowHandle && _gorunum.RowCount > 0)
                satir = _gorunum.GetVisibleRowHandle(0);
            _gorunum.FocusedRowHandle = satir;
            _gorunum.MakeRowVisible(satir);
        }
        finally
        {
            _secimDegisiyor = false;
        }

        int toplam = _tumKayitlar.Count;
        _listeKarti.Aciklama = liste.Count == toplam
            ? $"{toplam} kayıt"
            : $"{liste.Count} kayıt gösteriliyor (toplam {toplam})";

        if (!_degisti)
            KaydiGoster(SeciliSatir);
    }

    private void OdakDegisti()
    {
        if (_secimDegisiyor)
            return;

        if (_listeYenilenmeli)
        {
            // Bir önceki kayıt kaydedildi; listedeki değerlerin güncellenmesi için yeniden yüklenir.
            int? hedef = SeciliSatir?.Id;
            BeginInvoke(() => VeriyiYukle(hedef));
            return;
        }

        KaydiGoster(SeciliSatir);
    }

    // ------------------------------------------------------------------ Form

    private LayoutControl FormuOlustur()
    {
        var form = new LayoutControl { Dock = DockStyle.Fill, BackColor = YesilTema.Kart };
        form.BeginUpdate();
        try
        {
            form.AllowCustomization = false;
            form.Root.GroupBordersVisible = false;
            form.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(0, Px(6), 0, 0);

            LayoutControlGroup? grup = null;
            LayoutControlItem? onceki = null;
            foreach (var alan in _tanim.Alanlar)
            {
                if (grup is null || grup.Text != alan.Grup)
                {
                    grup = form.Root.AddGroup(alan.Grup);
                    grup.GroupStyle = GroupStyle.Title;
                    grup.AppearanceGroup.Font = new Font("Segoe UI Semibold", 10f);
                    grup.AppearanceGroup.ForeColor = YesilTema.Ana;
                    // Temanın varsayılan grup boşlukları dizüstü ekranlarda formu kaydırmaya zorluyordu.
                    grup.Padding = new DevExpress.XtraLayout.Utils.Padding(Px(4), Px(4), Px(2), Px(4));
                    grup.Spacing = new DevExpress.XtraLayout.Utils.Padding(0);
                    onceki = null;
                }

                var editor = alan.Olustur();
                editor.Name = "alan" + alan.Ozellik;
                var oge = alan.YaninaEkle && onceki is not null
                    ? grup.AddItem(alan.Etiket, editor, onceki, InsertType.Right)
                    : grup.AddItem(alan.Etiket, editor);

                oge.TextLocation = Locations.Top;
                oge.Padding = new DevExpress.XtraLayout.Utils.Padding(Px(5), Px(5), Px(3), Px(3));
                oge.AllowHtmlStringInCaption = true;
                oge.Text = alan.Zorunlu ? $"{alan.Etiket} <color=#C62828>*</color>" : alan.Etiket;
                oge.AppearanceItemCaption.ForeColor = YesilTema.Yazi;

                if (alan.Yukseklik is int yukseklik)
                {
                    oge.SizeConstraintsType = SizeConstraintsType.Custom;
                    oge.MinSize = new Size(Px(120), Px(yukseklik + 24));
                    oge.MaxSize = new Size(0, Px(yukseklik + 24));
                }

                if (alan.Ipucu is not null)
                {
                    // Etiket metne göre genişlemesin diye sabit yükseklikte, satır kaydırmalı bir etiket kullanılır.
                    var ipucuEtiketi = new LabelControl { Text = alan.Ipucu, AutoSizeMode = LabelAutoSizeMode.None };
                    ipucuEtiketi.Appearance.ForeColor = YesilTema.SolukYazi;
                    ipucuEtiketi.Appearance.Font = new Font("Segoe UI", 8.5f);
                    ipucuEtiketi.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
                    ipucuEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Top;
                    var ipucu = grup.AddItem(string.Empty, ipucuEtiketi, oge, InsertType.Bottom);
                    ipucu.TextVisible = false;
                    ipucu.SizeConstraintsType = SizeConstraintsType.Custom;
                    ipucu.MinSize = new Size(Px(60), Px(24));
                    ipucu.MaxSize = new Size(0, Px(24));
                }

                editor.EditValueChanged += (_, _) => AlanDegisti(alan);
                _editorler[alan] = editor;
                onceki = oge;
            }

            form.Root.AddItem(new EmptySpaceItem());
        }
        finally
        {
            form.EndUpdate();
        }

        return form;
    }

    /// <summary>
    /// Kayda özel işlemler (ör. "Yapıldı olarak işaretle") form kartının başlığına konur;
    /// böylece formun yüksekliğinden yer yemez ve gösterge panelindeki kartlarla aynı düzende durur.
    /// </summary>
    private void EkIslemleriEkle()
    {
        foreach (var islem in _tanim.EkIslemler)
        {
            var dugme = Dugmeler.Olustur(islem.Metin, islem.Ikon);
            dugme.Margin = Bosluk(8, 0, 0, 0);
            dugme.Click += (_, _) => EkIslemCalistir(islem);
            _ekIslemler.Add((islem, dugme));
            _formKarti.SagAlan!.Controls.Add(dugme);
        }
    }

    private void KaydiGoster(T? satir)
    {
        HatalariGizle();
        _gorunum.OptionsSelection.EnableAppearanceFocusedRow = true;

        if (satir is null)
        {
            _duzenlenen = null;
            FormuDoldur(null);
        }
        else
        {
            try
            {
                // Formda veritabanındaki güncel kopya düzenlenir; "Vazgeç" deyince liste etkilenmemiş olur.
                _duzenlenen = _servis.Getir(satir.Id) ?? satir;
            }
            catch (Exception)
            {
                _duzenlenen = satir;
            }

            FormuDoldur(_duzenlenen);
        }

        _degisti = false;
        DurumuGuncelle();
    }

    private void FormuDoldur(T? kayit)
    {
        _formDolduruluyor = true;
        try
        {
            foreach (var (alan, editor) in _editorler)
            {
                if (kayit is null)
                {
                    editor.EditValue = null;
                    continue;
                }

                var ozellik = typeof(T).GetProperty(alan.Ozellik)!;
                alan.DegerYaz(editor, ozellik.GetValue(kayit));
            }
        }
        finally
        {
            _formDolduruluyor = false;
        }
    }

    private void FormuOku(T kayit)
    {
        foreach (var (alan, editor) in _editorler)
        {
            var ozellik = typeof(T).GetProperty(alan.Ozellik)!;
            ozellik.SetValue(kayit, Donustur(alan.DegerOku(editor), ozellik.PropertyType));
        }
    }

    /// <summary>Düzenleyiciden gelen değeri (ör. SpinEdit'in decimal değeri) özelliğin tipine çevirir.</summary>
    private static object? Donustur(object? deger, Type hedef)
    {
        var altTip = Nullable.GetUnderlyingType(hedef);
        if (deger is null)
            return altTip is null && hedef.IsValueType ? Activator.CreateInstance(hedef) : null;

        var tip = altTip ?? hedef;
        if (tip.IsInstanceOfType(deger))
            return deger;
        if (tip.IsEnum)
            return Enum.ToObject(tip, deger);
        return Convert.ChangeType(deger, tip, Turkce);
    }

    private void AlanDegisti(AlanTanimi alan)
    {
        if (_formDolduruluyor || _duzenlenen is null)
            return;

        _degisti = true;
        if (_tanim.AlanDegistiginde is { } kural)
        {
            try
            {
                FormuOku(_duzenlenen);
                if (kural(_duzenlenen, alan.Ozellik))
                    FormuDoldur(_duzenlenen);
            }
            catch (Exception)
            {
                // Otomatik doldurma başarısız olursa kullanıcı alanı kendisi doldurabilir.
            }
        }

        DurumuGuncelle();
    }

    /// <summary>Form başlığını, açıklamasını ve düğmelerin etkinliğini o anki duruma göre ayarlar.</summary>
    private void DurumuGuncelle()
    {
        string tekil = BuyukHarfle(_tanim.TekilAd);

        if (_duzenlenen is null)
        {
            _formKarti.Baslik = $"{tekil} bilgileri";
            _formKarti.Aciklama = "Listeden bir kayıt seçin ya da yeni kayıt ekleyin.";
            _formKarti.AciklamaRengi = YesilTema.SolukYazi;
        }
        else if (_duzenlenen.Id == 0)
        {
            _formKarti.Baslik = $"Yeni {_tanim.TekilAd}";
            _formKarti.Aciklama = "Bilgileri doldurup “Kaydet”e basın.";
            _formKarti.AciklamaRengi = YesilTema.Bilgi;
        }
        else
        {
            _formKarti.Baslik = $"{tekil} bilgileri";
            _formKarti.Aciklama = _degisti ? "● Kaydedilmemiş değişiklikler var" : $"Kayıt no: {_duzenlenen.Id}";
            _formKarti.AciklamaRengi = _degisti ? YesilTema.Uyari : YesilTema.SolukYazi;
        }

        bool kayitVar = _duzenlenen is not null;
        bool yeni = _duzenlenen is { Id: 0 };
        _form.Enabled = kayitVar;
        _btnKaydet.Enabled = kayitVar && (_degisti || yeni);
        _btnVazgec.Enabled = kayitVar && (_degisti || yeni);
        _btnSil.Enabled = !yeni && SeciliSatir is not null;

        var secili = SeciliSatir;
        foreach (var (islem, dugme) in _ekIslemler)
        {
            dugme.Visible = kayitVar && !yeni;
            dugme.Enabled = !_degisti && secili is not null && islem.UygunMu(secili);
        }
    }

    // ------------------------------------------------------------------ İşlemler

    private void YeniKayit()
    {
        if (!DegisiklikleriSor())
            return;

        HatalariGizle();
        _duzenlenen = new T();
        FormuDoldur(_duzenlenen);
        _degisti = false;
        _gorunum.OptionsSelection.EnableAppearanceFocusedRow = false;
        DurumuGuncelle();
        _form.Select();
        _editorler.Values.FirstOrDefault()?.Focus();
    }

    private bool Kaydet(bool listeyiYenile = true)
    {
        if (_duzenlenen is null)
            return false;

        try
        {
            FormuOku(_duzenlenen);
            bool yeni = _duzenlenen.Id == 0;
            _servis.Kaydet(_duzenlenen);

            _degisti = false;
            HatalariGizle();
            string mesaj = yeni ? $"Yeni {_tanim.TekilAd} eklendi." : "Değişiklikler kaydedildi.";
            BildirimGonder(_servis.SonKayitNotu is null ? mesaj : $"{mesaj} {_servis.SonKayitNotu}");
            VeriDegistiBildir();

            if (listeyiYenile)
                VeriyiYukle(_duzenlenen.Id);
            else
                _listeYenilenmeli = true;
            return true;
        }
        catch (GecersizVeriException ex)
        {
            HatalariGoster(ex.Hatalar);
        }
        catch (IsKuraliException ex)
        {
            HatalariGoster([ex.Message]);
        }
        catch (Exception ex)
        {
            HatalariGoster([$"Beklenmeyen bir hata oluştu: {ex.Message}"]);
        }

        return false;
    }

    private void Vazgec()
    {
        _degisti = false;
        if (_duzenlenen is { Id: 0 } && SeciliSatir is null && _gorunum.RowCount > 0)
        {
            _secimDegisiyor = true;
            _gorunum.FocusedRowHandle = _gorunum.GetVisibleRowHandle(0);
            _secimDegisiyor = false;
        }

        KaydiGoster(SeciliSatir);
    }

    private void Sil()
    {
        if (SeciliSatir is not { } satir || _duzenlenen is { Id: 0 })
            return;

        string metin = _tanim.KayitMetni?.Invoke(satir) ?? satir.ToString() ?? string.Empty;
        string mesaj = $"“{metin}” kaydı silinsin mi?";
        if (_tanim.SilmeUyarisi is not null)
            mesaj += Environment.NewLine + Environment.NewLine + _tanim.SilmeUyarisi;
        mesaj += Environment.NewLine + Environment.NewLine + "Bu işlem geri alınamaz.";

        if (XtraMessageBox.Show(FindForm(), mesaj, "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;

        try
        {
            _servis.Sil(satir.Id);
            _degisti = false;
            BildirimGonder($"{BuyukHarfle(_tanim.TekilAd)} silindi.");
            VeriDegistiBildir();
            VeriyiYukle();
        }
        catch (IsKuraliException ex)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, "Silinemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            HataGoster("Silinemedi", ex);
        }
    }

    private void EkIslemCalistir(EkIslem<T> islem)
    {
        if (SeciliSatir is not { } satir || !DegisiklikleriSor())
            return;

        try
        {
            string? mesaj = islem.Calistir(satir, FindForm()!);
            if (mesaj is null)
                return;

            BildirimGonder(mesaj);
            VeriDegistiBildir();
            VeriyiYukle(satir.Id);
        }
        catch (Exception ex) when (ex is IsKuraliException or GecersizVeriException)
        {
            XtraMessageBox.Show(FindForm(), ex.Message, islem.Metin, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            HataGoster(islem.Metin, ex);
        }
    }

    private void ExceleAktar()
    {
        using var pencere = new XtraSaveFileDialog
        {
            Title = "Excel'e aktar",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{_tanim.Baslik} {DateTime.Now:yyyy-MM-dd}.xlsx"
        };

        if (pencere.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            _tablo.ExportToXlsx(pencere.FileName);
            if (XtraMessageBox.Show(FindForm(), "Liste Excel dosyasına aktarıldı. Dosya açılsın mı?", "Excel'e aktar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            HataGoster("Dışa aktarılamadı", ex);
        }
    }

    /// <summary>
    /// Kaydedilmemiş değişiklik varsa ne yapılacağını sorar.
    /// Devam edilebilecekse true döner (kaydedildi ya da değişikliklerden vazgeçildi).
    /// </summary>
    private bool DegisiklikleriSor(bool listeyiYenile = true)
    {
        if (!_degisti)
            return true;

        var cevap = XtraMessageBox.Show(FindForm(),
            "Formda kaydedilmemiş değişiklikler var. Kaydetmek ister misiniz?",
            Baslik, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

        if (cevap == DialogResult.Cancel)
            return false;
        if (cevap == DialogResult.Yes)
            return Kaydet(listeyiYenile);

        _degisti = false;
        HatalariGizle();
        return true;
    }

    private void HatalariGoster(IEnumerable<string> hatalar)
    {
        _hataEtiketi.Text = "<b>Kayıt yapılamadı, lütfen kontrol edin:</b><br>" +
                            string.Join("<br>", hatalar.Select(h => "• " + h));
        _hataAlani.Visible = true;
        _hataAlani.PerformLayout();
        _hataAlani.Height = _hataEtiketi.Height + _hataAlani.Padding.Vertical;
    }

    private void HatalariGizle() => _hataAlani.Visible = false;

    private static Control Ayirici() => new Panel { Width = Px(1), Height = Px(36), BackColor = YesilTema.Cizgi, Margin = Bosluk(4, 0, 12, 0) };

    private static string BuyukHarfle(string metin) =>
        string.IsNullOrEmpty(metin) ? metin : char.ToUpper(metin[0], Turkce) + metin[1..];
}
