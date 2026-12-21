#nullable disable

namespace SeraTakip.UI.Forms
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            icerikAlani = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer();
            menu = new DevExpress.XtraBars.Navigation.AccordionControl();
            aceGostergePaneli = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceRaporlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceSeraAsistani = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceUretim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceSeralar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceEkimler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceHasatlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceBakim = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceBakimPlani = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceBakimTakvimi = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceOrtamOlcumleri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceTanimlar = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceBitkiTurleri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceBakimTurleri = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            acePersonel = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            aceMalzemeler = new DevExpress.XtraBars.Navigation.AccordionControlElement();
            baslikCubugu = new DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl();
            cubukYoneticisi = new DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager(components);
            ((System.ComponentModel.ISupportInitialize)menu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)baslikCubugu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cubukYoneticisi).BeginInit();
            SuspendLayout();
            //
            // icerikAlani
            //
            icerikAlani.Dock = System.Windows.Forms.DockStyle.Fill;
            icerikAlani.Location = new System.Drawing.Point(250, 31);
            icerikAlani.Name = "icerikAlani";
            icerikAlani.Size = new System.Drawing.Size(1030, 729);
            icerikAlani.TabIndex = 0;
            //
            // menu
            //
            menu.Dock = System.Windows.Forms.DockStyle.Left;
            menu.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceGostergePaneli, aceRaporlar, aceSeraAsistani, aceUretim, aceBakim, aceTanimlar });
            menu.Location = new System.Drawing.Point(0, 31);
            menu.Name = "menu";
            menu.ScrollBarMode = DevExpress.XtraBars.Navigation.ScrollBarMode.Touch;
            menu.Size = new System.Drawing.Size(250, 729);
            menu.TabIndex = 1;
            menu.ViewType = DevExpress.XtraBars.Navigation.AccordionControlViewType.HamburgerMenu;
            menu.ElementClick += menu_ElementClick;
            //
            // aceGostergePaneli
            //
            aceGostergePaneli.Name = "aceGostergePaneli";
            aceGostergePaneli.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceGostergePaneli.Text = "Gösterge paneli";
            //
            // aceRaporlar
            //
            aceRaporlar.Name = "aceRaporlar";
            aceRaporlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceRaporlar.Text = "Raporlar";
            //
            // aceSeraAsistani
            //
            aceSeraAsistani.Name = "aceSeraAsistani";
            aceSeraAsistani.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceSeraAsistani.Text = "Sera Asistanı";
            //
            // aceUretim
            //
            aceUretim.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceSeralar, aceEkimler, aceHasatlar });
            aceUretim.Expanded = true;
            aceUretim.Name = "aceUretim";
            aceUretim.Text = "Üretim";
            //
            // aceSeralar
            //
            aceSeralar.Name = "aceSeralar";
            aceSeralar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceSeralar.Text = "Seralar";
            //
            // aceEkimler
            //
            aceEkimler.Name = "aceEkimler";
            aceEkimler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceEkimler.Text = "Ekimler";
            //
            // aceHasatlar
            //
            aceHasatlar.Name = "aceHasatlar";
            aceHasatlar.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceHasatlar.Text = "Hasatlar";
            //
            // aceBakim
            //
            aceBakim.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceBakimPlani, aceBakimTakvimi, aceOrtamOlcumleri });
            aceBakim.Expanded = true;
            aceBakim.Name = "aceBakim";
            aceBakim.Text = "Bakım ve ortam";
            //
            // aceBakimPlani
            //
            aceBakimPlani.Name = "aceBakimPlani";
            aceBakimPlani.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceBakimPlani.Text = "Bakım planı";
            //
            // aceBakimTakvimi
            //
            aceBakimTakvimi.Name = "aceBakimTakvimi";
            aceBakimTakvimi.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceBakimTakvimi.Text = "Bakım takvimi";
            //
            // aceOrtamOlcumleri
            //
            aceOrtamOlcumleri.Name = "aceOrtamOlcumleri";
            aceOrtamOlcumleri.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceOrtamOlcumleri.Text = "Ortam ölçümleri";
            //
            // aceTanimlar
            //
            aceTanimlar.Elements.AddRange(new DevExpress.XtraBars.Navigation.AccordionControlElement[] { aceBitkiTurleri, aceBakimTurleri, acePersonel, aceMalzemeler });
            aceTanimlar.Expanded = true;
            aceTanimlar.Name = "aceTanimlar";
            aceTanimlar.Text = "Tanımlar";
            //
            // aceBitkiTurleri
            //
            aceBitkiTurleri.Name = "aceBitkiTurleri";
            aceBitkiTurleri.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceBitkiTurleri.Text = "Bitki türleri";
            //
            // aceBakimTurleri
            //
            aceBakimTurleri.Name = "aceBakimTurleri";
            aceBakimTurleri.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceBakimTurleri.Text = "Bakım türleri";
            //
            // acePersonel
            //
            acePersonel.Name = "acePersonel";
            acePersonel.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            acePersonel.Text = "Personel";
            //
            // aceMalzemeler
            //
            aceMalzemeler.Name = "aceMalzemeler";
            aceMalzemeler.Style = DevExpress.XtraBars.Navigation.ElementStyle.Item;
            aceMalzemeler.Text = "Malzemeler";
            //
            // baslikCubugu
            //
            baslikCubugu.FluentDesignForm = this;
            baslikCubugu.Location = new System.Drawing.Point(0, 0);
            baslikCubugu.Manager = cubukYoneticisi;
            baslikCubugu.Name = "baslikCubugu";
            baslikCubugu.Size = new System.Drawing.Size(1280, 31);
            baslikCubugu.TabIndex = 2;
            baslikCubugu.TabStop = false;
            //
            // cubukYoneticisi
            //
            cubukYoneticisi.Form = this;
            //
            // AnaForm
            //
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1280, 760);
            ControlContainer = icerikAlani;
            Controls.Add(icerikAlani);
            Controls.Add(menu);
            Controls.Add(baslikCubugu);
            FluentDesignFormControl = baslikCubugu;
            MinimumSize = new System.Drawing.Size(1100, 680);
            Name = "AnaForm";
            NavigationControl = menu;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Sera Ekim ve Bakım Takip Sistemi";
            ((System.ComponentModel.ISupportInitialize)menu).EndInit();
            ((System.ComponentModel.ISupportInitialize)baslikCubugu).EndInit();
            ((System.ComponentModel.ISupportInitialize)cubukYoneticisi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormContainer icerikAlani;
        private DevExpress.XtraBars.Navigation.AccordionControl menu;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceGostergePaneli;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceRaporlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSeraAsistani;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceUretim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceSeralar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceEkimler;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceHasatlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceBakim;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceBakimPlani;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceBakimTakvimi;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceOrtamOlcumleri;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceTanimlar;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceBitkiTurleri;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceBakimTurleri;
        private DevExpress.XtraBars.Navigation.AccordionControlElement acePersonel;
        private DevExpress.XtraBars.Navigation.AccordionControlElement aceMalzemeler;
        private DevExpress.XtraBars.FluentDesignSystem.FluentDesignFormControl baslikCubugu;
        private DevExpress.XtraBars.FluentDesignSystem.FluentFormDefaultManager cubukYoneticisi;
    }
}
