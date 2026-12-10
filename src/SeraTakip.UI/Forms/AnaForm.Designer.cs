#nullable disable

namespace SeraTakip.UI.Forms
{
    partial class AnaForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ribbonControl = new DevExpress.XtraBars.Ribbon.RibbonControl();
            btnSeralar = new DevExpress.XtraBars.BarButtonItem();
            btnBitkiTurleri = new DevExpress.XtraBars.BarButtonItem();
            btnEkimler = new DevExpress.XtraBars.BarButtonItem();
            btnHasatlar = new DevExpress.XtraBars.BarButtonItem();
            btnBakimKayitlari = new DevExpress.XtraBars.BarButtonItem();
            btnBakimTurleri = new DevExpress.XtraBars.BarButtonItem();
            btnOrtamOlcumleri = new DevExpress.XtraBars.BarButtonItem();
            btnPersonel = new DevExpress.XtraBars.BarButtonItem();
            btnMalzemeler = new DevExpress.XtraBars.BarButtonItem();
            btnYenile = new DevExpress.XtraBars.BarButtonItem();
            lblKayitSayisi = new DevExpress.XtraBars.BarStaticItem();
            lblVeritabani = new DevExpress.XtraBars.BarStaticItem();
            ribbonPageAnaSayfa = new DevExpress.XtraBars.Ribbon.RibbonPage();
            grpUretim = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpBakim = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpTanimlar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            grpIslemler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            ribbonStatusBar = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            gridControl = new DevExpress.XtraGrid.GridControl();
            gridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)ribbonControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            //
            // ribbonControl
            //
            ribbonControl.ExpandCollapseItem.Id = 0;
            ribbonControl.Items.AddRange(new DevExpress.XtraBars.BarItem[] { ribbonControl.ExpandCollapseItem, btnSeralar, btnBitkiTurleri, btnEkimler, btnHasatlar, btnBakimKayitlari, btnBakimTurleri, btnOrtamOlcumleri, btnPersonel, btnMalzemeler, btnYenile, lblKayitSayisi, lblVeritabani });
            ribbonControl.Location = new System.Drawing.Point(0, 0);
            ribbonControl.MaxItemId = 13;
            ribbonControl.Name = "ribbonControl";
            ribbonControl.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] { ribbonPageAnaSayfa });
            ribbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            ribbonControl.Size = new System.Drawing.Size(1200, 158);
            ribbonControl.StatusBar = ribbonStatusBar;
            //
            // btnSeralar
            //
            btnSeralar.Caption = "Seralar";
            btnSeralar.Id = 1;
            btnSeralar.Name = "btnSeralar";
            btnSeralar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnSeralar.ItemClick += btnSeralar_ItemClick;
            //
            // btnBitkiTurleri
            //
            btnBitkiTurleri.Caption = "Bitki Türleri";
            btnBitkiTurleri.Id = 2;
            btnBitkiTurleri.Name = "btnBitkiTurleri";
            btnBitkiTurleri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnBitkiTurleri.ItemClick += btnBitkiTurleri_ItemClick;
            //
            // btnEkimler
            //
            btnEkimler.Caption = "Ekimler";
            btnEkimler.Id = 3;
            btnEkimler.Name = "btnEkimler";
            btnEkimler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnEkimler.ItemClick += btnEkimler_ItemClick;
            //
            // btnHasatlar
            //
            btnHasatlar.Caption = "Hasatlar";
            btnHasatlar.Id = 4;
            btnHasatlar.Name = "btnHasatlar";
            btnHasatlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnHasatlar.ItemClick += btnHasatlar_ItemClick;
            //
            // btnBakimKayitlari
            //
            btnBakimKayitlari.Caption = "Bakım Kayıtları";
            btnBakimKayitlari.Id = 5;
            btnBakimKayitlari.Name = "btnBakimKayitlari";
            btnBakimKayitlari.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnBakimKayitlari.ItemClick += btnBakimKayitlari_ItemClick;
            //
            // btnBakimTurleri
            //
            btnBakimTurleri.Caption = "Bakım Türleri";
            btnBakimTurleri.Id = 6;
            btnBakimTurleri.Name = "btnBakimTurleri";
            btnBakimTurleri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnBakimTurleri.ItemClick += btnBakimTurleri_ItemClick;
            //
            // btnOrtamOlcumleri
            //
            btnOrtamOlcumleri.Caption = "Ortam Ölçümleri";
            btnOrtamOlcumleri.Id = 7;
            btnOrtamOlcumleri.Name = "btnOrtamOlcumleri";
            btnOrtamOlcumleri.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnOrtamOlcumleri.ItemClick += btnOrtamOlcumleri_ItemClick;
            //
            // btnPersonel
            //
            btnPersonel.Caption = "Personel";
            btnPersonel.Id = 8;
            btnPersonel.Name = "btnPersonel";
            btnPersonel.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnPersonel.ItemClick += btnPersonel_ItemClick;
            //
            // btnMalzemeler
            //
            btnMalzemeler.Caption = "Malzemeler";
            btnMalzemeler.Id = 9;
            btnMalzemeler.Name = "btnMalzemeler";
            btnMalzemeler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnMalzemeler.ItemClick += btnMalzemeler_ItemClick;
            //
            // btnYenile
            //
            btnYenile.Caption = "Yenile";
            btnYenile.Id = 10;
            btnYenile.Name = "btnYenile";
            btnYenile.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            btnYenile.ItemClick += btnYenile_ItemClick;
            //
            // lblKayitSayisi
            //
            lblKayitSayisi.Caption = "Hazır";
            lblKayitSayisi.Id = 11;
            lblKayitSayisi.Name = "lblKayitSayisi";
            //
            // lblVeritabani
            //
            lblVeritabani.Caption = "Veritabanı";
            lblVeritabani.Id = 12;
            lblVeritabani.Name = "lblVeritabani";
            //
            // ribbonPageAnaSayfa
            //
            ribbonPageAnaSayfa.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] { grpUretim, grpBakim, grpTanimlar, grpIslemler });
            ribbonPageAnaSayfa.Name = "ribbonPageAnaSayfa";
            ribbonPageAnaSayfa.Text = "Ana Sayfa";
            //
            // grpUretim
            //
            grpUretim.ItemLinks.Add(btnSeralar);
            grpUretim.ItemLinks.Add(btnBitkiTurleri);
            grpUretim.ItemLinks.Add(btnEkimler);
            grpUretim.ItemLinks.Add(btnHasatlar);
            grpUretim.Name = "grpUretim";
            grpUretim.Text = "Üretim";
            //
            // grpBakim
            //
            grpBakim.ItemLinks.Add(btnBakimKayitlari);
            grpBakim.ItemLinks.Add(btnBakimTurleri);
            grpBakim.ItemLinks.Add(btnOrtamOlcumleri);
            grpBakim.Name = "grpBakim";
            grpBakim.Text = "Bakım ve Ortam";
            //
            // grpTanimlar
            //
            grpTanimlar.ItemLinks.Add(btnPersonel);
            grpTanimlar.ItemLinks.Add(btnMalzemeler);
            grpTanimlar.Name = "grpTanimlar";
            grpTanimlar.Text = "Tanımlar";
            //
            // grpIslemler
            //
            grpIslemler.ItemLinks.Add(btnYenile);
            grpIslemler.Name = "grpIslemler";
            grpIslemler.Text = "İşlemler";
            //
            // ribbonStatusBar
            //
            ribbonStatusBar.ItemLinks.Add(lblKayitSayisi);
            ribbonStatusBar.ItemLinks.Add(lblVeritabani);
            ribbonStatusBar.Location = new System.Drawing.Point(0, 726);
            ribbonStatusBar.Name = "ribbonStatusBar";
            ribbonStatusBar.Ribbon = ribbonControl;
            ribbonStatusBar.Size = new System.Drawing.Size(1200, 24);
            //
            // gridControl
            //
            gridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            gridControl.Location = new System.Drawing.Point(0, 158);
            gridControl.MainView = gridView;
            gridControl.MenuManager = ribbonControl;
            gridControl.Name = "gridControl";
            gridControl.Size = new System.Drawing.Size(1200, 568);
            gridControl.TabIndex = 2;
            gridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView });
            //
            // gridView
            //
            gridView.GridControl = gridControl;
            gridView.Name = "gridView";
            gridView.OptionsBehavior.Editable = false;
            gridView.OptionsFind.AlwaysVisible = true;
            gridView.OptionsView.ColumnAutoWidth = false;
            gridView.OptionsView.ShowAutoFilterRow = true;
            gridView.RowStyle += gridView_RowStyle;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1200, 750);
            Controls.Add(gridControl);
            Controls.Add(ribbonStatusBar);
            Controls.Add(ribbonControl);
            Name = "AnaForm";
            Ribbon = ribbonControl;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            StatusBar = ribbonStatusBar;
            Text = "Sera Ekim ve Bakım Takip Sistemi";
            ((System.ComponentModel.ISupportInitialize)ribbonControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridControl).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageAnaSayfa;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpUretim;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpBakim;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpTanimlar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup grpIslemler;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar;
        private DevExpress.XtraBars.BarButtonItem btnSeralar;
        private DevExpress.XtraBars.BarButtonItem btnBitkiTurleri;
        private DevExpress.XtraBars.BarButtonItem btnEkimler;
        private DevExpress.XtraBars.BarButtonItem btnHasatlar;
        private DevExpress.XtraBars.BarButtonItem btnBakimKayitlari;
        private DevExpress.XtraBars.BarButtonItem btnBakimTurleri;
        private DevExpress.XtraBars.BarButtonItem btnOrtamOlcumleri;
        private DevExpress.XtraBars.BarButtonItem btnPersonel;
        private DevExpress.XtraBars.BarButtonItem btnMalzemeler;
        private DevExpress.XtraBars.BarButtonItem btnYenile;
        private DevExpress.XtraBars.BarStaticItem lblKayitSayisi;
        private DevExpress.XtraBars.BarStaticItem lblVeritabani;
        private DevExpress.XtraGrid.GridControl gridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView;
    }
}
