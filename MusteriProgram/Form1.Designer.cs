namespace MusteriProgram
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtAd = new System.Windows.Forms.TextBox();
            this.gbMusteri = new System.Windows.Forms.GroupBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBakiye = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtSoyad = new System.Windows.Forms.TextBox();
            this.dgvMusteri = new System.Windows.Forms.DataGridView();
            this.gbKategori = new System.Windows.Forms.GroupBox();
            this.btnKategoriEkle = new System.Windows.Forms.Button();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtKategoriUstKategoriId = new System.Windows.Forms.TextBox();
            this.txtKategoriId = new System.Windows.Forms.TextBox();
            this.txtKategoriAciklama = new System.Windows.Forms.TextBox();
            this.txtKategoriAd = new System.Windows.Forms.TextBox();
            this.dgvKategori = new System.Windows.Forms.DataGridView();
            this.dgvUrun = new System.Windows.Forms.DataGridView();
            this.dgvSiparis = new System.Windows.Forms.DataGridView();
            this.gbUrun = new System.Windows.Forms.GroupBox();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.gbSiparis = new System.Windows.Forms.GroupBox();
            this.dtpSiparisTarihi = new System.Windows.Forms.DateTimePicker();
            this.cmbSiparisMusteriSec = new System.Windows.Forms.ComboBox();
            this.cmbSiparisUrunSec = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbSiparisKategoriSec = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.btnSiparisVer = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.cmbKategoriAktifMi = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.txtUrunStokAdedi = new System.Windows.Forms.TextBox();
            this.txtUrunFiyat = new System.Windows.Forms.TextBox();
            this.txtUrunId = new System.Windows.Forms.TextBox();
            this.txtUrunAd = new System.Windows.Forms.TextBox();
            this.txtSiparisId = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.gbMusteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteri)).BeginInit();
            this.gbKategori.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparis)).BeginInit();
            this.gbUrun.SuspendLayout();
            this.gbSiparis.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtAd
            // 
            this.txtAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAd.Location = new System.Drawing.Point(97, 19);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(164, 22);
            this.txtAd.TabIndex = 0;
            // 
            // gbMusteri
            // 
            this.gbMusteri.Controls.Add(this.btnKaydet);
            this.gbMusteri.Controls.Add(this.label6);
            this.gbMusteri.Controls.Add(this.label4);
            this.gbMusteri.Controls.Add(this.label2);
            this.gbMusteri.Controls.Add(this.label5);
            this.gbMusteri.Controls.Add(this.label3);
            this.gbMusteri.Controls.Add(this.label1);
            this.gbMusteri.Controls.Add(this.txtBakiye);
            this.gbMusteri.Controls.Add(this.txtTelefon);
            this.gbMusteri.Controls.Add(this.txtEmail);
            this.gbMusteri.Controls.Add(this.txtId);
            this.gbMusteri.Controls.Add(this.txtSoyad);
            this.gbMusteri.Controls.Add(this.txtAd);
            this.gbMusteri.Location = new System.Drawing.Point(83, 35);
            this.gbMusteri.Name = "gbMusteri";
            this.gbMusteri.Size = new System.Drawing.Size(279, 352);
            this.gbMusteri.TabIndex = 2;
            this.gbMusteri.TabStop = false;
            this.gbMusteri.Text = "MÜŞTERİ EKLE";
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnKaydet.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnKaydet.Location = new System.Drawing.Point(97, 288);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(164, 31);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(19, 230);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 18);
            this.label6.TabIndex = 3;
            this.label6.Text = "Bakiye :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(31, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 18);
            this.label4.TabIndex = 3;
            this.label4.Text = "Email :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(19, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Soyad :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(19, 179);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 18);
            this.label5.TabIndex = 3;
            this.label5.Text = "Telefon :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(52, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(27, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Id :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(46, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ad :";
            // 
            // txtBakiye
            // 
            this.txtBakiye.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtBakiye.Location = new System.Drawing.Point(97, 226);
            this.txtBakiye.Name = "txtBakiye";
            this.txtBakiye.Size = new System.Drawing.Size(164, 22);
            this.txtBakiye.TabIndex = 0;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTelefon.Location = new System.Drawing.Point(97, 179);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(164, 22);
            this.txtTelefon.TabIndex = 0;
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtEmail.Location = new System.Drawing.Point(97, 136);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(164, 22);
            this.txtEmail.TabIndex = 0;
            // 
            // txtId
            // 
            this.txtId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtId.Location = new System.Drawing.Point(97, 96);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(164, 22);
            this.txtId.TabIndex = 0;
            // 
            // txtSoyad
            // 
            this.txtSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSoyad.Location = new System.Drawing.Point(97, 59);
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.Size = new System.Drawing.Size(164, 22);
            this.txtSoyad.TabIndex = 0;
            // 
            // dgvMusteri
            // 
            this.dgvMusteri.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvMusteri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMusteri.Location = new System.Drawing.Point(12, 442);
            this.dgvMusteri.Name = "dgvMusteri";
            this.dgvMusteri.Size = new System.Drawing.Size(402, 134);
            this.dgvMusteri.TabIndex = 3;
            // 
            // gbKategori
            // 
            this.gbKategori.Controls.Add(this.cmbKategoriAktifMi);
            this.gbKategori.Controls.Add(this.btnKategoriEkle);
            this.gbKategori.Controls.Add(this.label14);
            this.gbKategori.Controls.Add(this.label15);
            this.gbKategori.Controls.Add(this.label16);
            this.gbKategori.Controls.Add(this.label17);
            this.gbKategori.Controls.Add(this.label18);
            this.gbKategori.Controls.Add(this.txtKategoriUstKategoriId);
            this.gbKategori.Controls.Add(this.txtKategoriId);
            this.gbKategori.Controls.Add(this.txtKategoriAciklama);
            this.gbKategori.Controls.Add(this.txtKategoriAd);
            this.gbKategori.Location = new System.Drawing.Point(514, 35);
            this.gbKategori.Name = "gbKategori";
            this.gbKategori.Size = new System.Drawing.Size(279, 352);
            this.gbKategori.TabIndex = 2;
            this.gbKategori.TabStop = false;
            this.gbKategori.Text = "KATEGORİ EKLE";
            // 
            // btnKategoriEkle
            // 
            this.btnKategoriEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnKategoriEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKategoriEkle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnKategoriEkle.Location = new System.Drawing.Point(96, 244);
            this.btnKategoriEkle.Name = "btnKategoriEkle";
            this.btnKategoriEkle.Size = new System.Drawing.Size(164, 31);
            this.btnKategoriEkle.TabIndex = 10;
            this.btnKategoriEkle.Text = "EKLE";
            this.btnKategoriEkle.UseVisualStyleBackColor = false;
            this.btnKategoriEkle.Click += new System.EventHandler(this.btnKategoriEkle_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label14.Location = new System.Drawing.Point(30, 138);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(64, 18);
            this.label14.TabIndex = 12;
            this.label14.Text = "Aktif Mi :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label15.Location = new System.Drawing.Point(18, 67);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(76, 18);
            this.label15.TabIndex = 13;
            this.label15.Text = "Açıklama :";
            // 
            // label16
            // 
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label16.Location = new System.Drawing.Point(18, 169);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(72, 54);
            this.label16.TabIndex = 14;
            this.label16.Text = "Üst Kategori Id :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label17.Location = new System.Drawing.Point(51, 103);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(27, 18);
            this.label17.TabIndex = 15;
            this.label17.Text = "Id :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label18.Location = new System.Drawing.Point(45, 30);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(33, 18);
            this.label18.TabIndex = 16;
            this.label18.Text = "Ad :";
            // 
            // txtKategoriUstKategoriId
            // 
            this.txtKategoriUstKategoriId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriUstKategoriId.Location = new System.Drawing.Point(96, 191);
            this.txtKategoriUstKategoriId.Name = "txtKategoriUstKategoriId";
            this.txtKategoriUstKategoriId.Size = new System.Drawing.Size(164, 22);
            this.txtKategoriUstKategoriId.TabIndex = 6;
            // 
            // txtKategoriId
            // 
            this.txtKategoriId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriId.Location = new System.Drawing.Point(96, 103);
            this.txtKategoriId.Name = "txtKategoriId";
            this.txtKategoriId.Size = new System.Drawing.Size(164, 22);
            this.txtKategoriId.TabIndex = 7;
            // 
            // txtKategoriAciklama
            // 
            this.txtKategoriAciklama.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriAciklama.Location = new System.Drawing.Point(96, 66);
            this.txtKategoriAciklama.Name = "txtKategoriAciklama";
            this.txtKategoriAciklama.Size = new System.Drawing.Size(164, 22);
            this.txtKategoriAciklama.TabIndex = 8;
            // 
            // txtKategoriAd
            // 
            this.txtKategoriAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriAd.Location = new System.Drawing.Point(96, 26);
            this.txtKategoriAd.Name = "txtKategoriAd";
            this.txtKategoriAd.Size = new System.Drawing.Size(164, 22);
            this.txtKategoriAd.TabIndex = 9;
            // 
            // dgvKategori
            // 
            this.dgvKategori.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvKategori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKategori.Location = new System.Drawing.Point(445, 442);
            this.dgvKategori.Name = "dgvKategori";
            this.dgvKategori.Size = new System.Drawing.Size(402, 134);
            this.dgvKategori.TabIndex = 3;
            // 
            // dgvUrun
            // 
            this.dgvUrun.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvUrun.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrun.Location = new System.Drawing.Point(876, 442);
            this.dgvUrun.Name = "dgvUrun";
            this.dgvUrun.Size = new System.Drawing.Size(402, 134);
            this.dgvUrun.TabIndex = 3;
            // 
            // dgvSiparis
            // 
            this.dgvSiparis.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.dgvSiparis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparis.Location = new System.Drawing.Point(1308, 442);
            this.dgvSiparis.Name = "dgvSiparis";
            this.dgvSiparis.Size = new System.Drawing.Size(402, 134);
            this.dgvSiparis.TabIndex = 3;
            // 
            // gbUrun
            // 
            this.gbUrun.Controls.Add(this.label7);
            this.gbUrun.Controls.Add(this.label8);
            this.gbUrun.Controls.Add(this.label19);
            this.gbUrun.Controls.Add(this.label20);
            this.gbUrun.Controls.Add(this.txtUrunStokAdedi);
            this.gbUrun.Controls.Add(this.txtUrunFiyat);
            this.gbUrun.Controls.Add(this.txtUrunId);
            this.gbUrun.Controls.Add(this.txtUrunAd);
            this.gbUrun.Controls.Add(this.btnUrunEkle);
            this.gbUrun.Location = new System.Drawing.Point(941, 35);
            this.gbUrun.Name = "gbUrun";
            this.gbUrun.Size = new System.Drawing.Size(279, 352);
            this.gbUrun.TabIndex = 2;
            this.gbUrun.TabStop = false;
            this.gbUrun.Text = "ÜRÜN EKLE";
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnUrunEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnUrunEkle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnUrunEkle.Location = new System.Drawing.Point(95, 217);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(164, 31);
            this.btnUrunEkle.TabIndex = 3;
            this.btnUrunEkle.Text = "EKLE";
            this.btnUrunEkle.UseVisualStyleBackColor = false;
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            // 
            // gbSiparis
            // 
            this.gbSiparis.Controls.Add(this.dtpSiparisTarihi);
            this.gbSiparis.Controls.Add(this.cmbSiparisMusteriSec);
            this.gbSiparis.Controls.Add(this.cmbSiparisUrunSec);
            this.gbSiparis.Controls.Add(this.label13);
            this.gbSiparis.Controls.Add(this.label11);
            this.gbSiparis.Controls.Add(this.label12);
            this.gbSiparis.Controls.Add(this.cmbSiparisKategoriSec);
            this.gbSiparis.Controls.Add(this.label9);
            this.gbSiparis.Controls.Add(this.btnSiparisVer);
            this.gbSiparis.Controls.Add(this.txtSiparisId);
            this.gbSiparis.Controls.Add(this.label10);
            this.gbSiparis.Location = new System.Drawing.Point(1375, 35);
            this.gbSiparis.Name = "gbSiparis";
            this.gbSiparis.Size = new System.Drawing.Size(279, 352);
            this.gbSiparis.TabIndex = 2;
            this.gbSiparis.TabStop = false;
            this.gbSiparis.Text = "SİPARİŞ VER";
            // 
            // dtpSiparisTarihi
            // 
            this.dtpSiparisTarihi.Location = new System.Drawing.Point(106, 180);
            this.dtpSiparisTarihi.Name = "dtpSiparisTarihi";
            this.dtpSiparisTarihi.Size = new System.Drawing.Size(167, 20);
            this.dtpSiparisTarihi.TabIndex = 5;
            // 
            // cmbSiparisMusteriSec
            // 
            this.cmbSiparisMusteriSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSiparisMusteriSec.FormattingEnabled = true;
            this.cmbSiparisMusteriSec.Location = new System.Drawing.Point(106, 134);
            this.cmbSiparisMusteriSec.Name = "cmbSiparisMusteriSec";
            this.cmbSiparisMusteriSec.Size = new System.Drawing.Size(167, 26);
            this.cmbSiparisMusteriSec.TabIndex = 4;
            // 
            // cmbSiparisUrunSec
            // 
            this.cmbSiparisUrunSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSiparisUrunSec.FormattingEnabled = true;
            this.cmbSiparisUrunSec.Location = new System.Drawing.Point(106, 92);
            this.cmbSiparisUrunSec.Name = "cmbSiparisUrunSec";
            this.cmbSiparisUrunSec.Size = new System.Drawing.Size(167, 26);
            this.cmbSiparisUrunSec.TabIndex = 4;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label13.Location = new System.Drawing.Point(6, 180);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(101, 18);
            this.label13.TabIndex = 3;
            this.label13.Text = "Sipariş Tarihi :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.Location = new System.Drawing.Point(6, 137);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(95, 18);
            this.label11.TabIndex = 3;
            this.label11.Text = "Müşteri Seç :";
            // 
            // cmbSiparisKategoriSec
            // 
            this.cmbSiparisKategoriSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSiparisKategoriSec.FormattingEnabled = true;
            this.cmbSiparisKategoriSec.Location = new System.Drawing.Point(106, 44);
            this.cmbSiparisKategoriSec.Name = "cmbSiparisKategoriSec";
            this.cmbSiparisKategoriSec.Size = new System.Drawing.Size(167, 26);
            this.cmbSiparisKategoriSec.TabIndex = 4;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(22, 97);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 18);
            this.label9.TabIndex = 3;
            this.label9.Text = "Ürün Seç :";
            // 
            // btnSiparisVer
            // 
            this.btnSiparisVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSiparisVer.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSiparisVer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSiparisVer.Location = new System.Drawing.Point(65, 288);
            this.btnSiparisVer.Name = "btnSiparisVer";
            this.btnSiparisVer.Size = new System.Drawing.Size(164, 31);
            this.btnSiparisVer.TabIndex = 3;
            this.btnSiparisVer.Text = "SİPARİŞ VER";
            this.btnSiparisVer.UseVisualStyleBackColor = false;
            this.btnSiparisVer.Click += new System.EventHandler(this.btnSiparisVer_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(6, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 18);
            this.label10.TabIndex = 3;
            this.label10.Text = "Kategori Seç :";
            // 
            // cmbKategoriAktifMi
            // 
            this.cmbKategoriAktifMi.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbKategoriAktifMi.FormattingEnabled = true;
            this.cmbKategoriAktifMi.Items.AddRange(new object[] {
            "True",
            "False"});
            this.cmbKategoriAktifMi.Location = new System.Drawing.Point(96, 138);
            this.cmbKategoriAktifMi.Name = "cmbKategoriAktifMi";
            this.cmbKategoriAktifMi.Size = new System.Drawing.Size(167, 26);
            this.cmbKategoriAktifMi.TabIndex = 17;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(2, 141);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 18);
            this.label7.TabIndex = 22;
            this.label7.Text = "Stok Adedi :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(62, 67);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(27, 18);
            this.label8.TabIndex = 23;
            this.label8.Text = "Id :";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label19.Location = new System.Drawing.Point(42, 101);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(47, 18);
            this.label19.TabIndex = 25;
            this.label19.Text = "Fiyat :";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label20.Location = new System.Drawing.Point(56, 30);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(33, 18);
            this.label20.TabIndex = 26;
            this.label20.Text = "Ad :";
            // 
            // txtUrunStokAdedi
            // 
            this.txtUrunStokAdedi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunStokAdedi.Location = new System.Drawing.Point(95, 142);
            this.txtUrunStokAdedi.Name = "txtUrunStokAdedi";
            this.txtUrunStokAdedi.Size = new System.Drawing.Size(164, 22);
            this.txtUrunStokAdedi.TabIndex = 18;
            // 
            // txtUrunFiyat
            // 
            this.txtUrunFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunFiyat.Location = new System.Drawing.Point(95, 100);
            this.txtUrunFiyat.Name = "txtUrunFiyat";
            this.txtUrunFiyat.Size = new System.Drawing.Size(164, 22);
            this.txtUrunFiyat.TabIndex = 19;
            // 
            // txtUrunId
            // 
            this.txtUrunId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunId.Location = new System.Drawing.Point(95, 63);
            this.txtUrunId.Name = "txtUrunId";
            this.txtUrunId.Size = new System.Drawing.Size(164, 22);
            this.txtUrunId.TabIndex = 20;
            // 
            // txtUrunAd
            // 
            this.txtUrunAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunAd.Location = new System.Drawing.Point(95, 23);
            this.txtUrunAd.Name = "txtUrunAd";
            this.txtUrunAd.Size = new System.Drawing.Size(164, 22);
            this.txtUrunAd.TabIndex = 21;
            // 
            // txtSiparisId
            // 
            this.txtSiparisId.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisId.Location = new System.Drawing.Point(106, 217);
            this.txtSiparisId.Name = "txtSiparisId";
            this.txtSiparisId.Size = new System.Drawing.Size(164, 22);
            this.txtSiparisId.TabIndex = 7;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label12.Location = new System.Drawing.Point(61, 217);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(27, 18);
            this.label12.TabIndex = 15;
            this.label12.Text = "Id :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1734, 588);
            this.Controls.Add(this.dgvSiparis);
            this.Controls.Add(this.dgvUrun);
            this.Controls.Add(this.dgvKategori);
            this.Controls.Add(this.dgvMusteri);
            this.Controls.Add(this.gbSiparis);
            this.Controls.Add(this.gbUrun);
            this.Controls.Add(this.gbKategori);
            this.Controls.Add(this.gbMusteri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MEGA FORM";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbMusteri.ResumeLayout(false);
            this.gbMusteri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteri)).EndInit();
            this.gbKategori.ResumeLayout(false);
            this.gbKategori.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparis)).EndInit();
            this.gbUrun.ResumeLayout(false);
            this.gbUrun.PerformLayout();
            this.gbSiparis.ResumeLayout(false);
            this.gbSiparis.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.GroupBox gbMusteri;
        private System.Windows.Forms.TextBox txtBakiye;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.DataGridView dgvMusteri;
        private System.Windows.Forms.GroupBox gbKategori;
        private System.Windows.Forms.DataGridView dgvKategori;
        private System.Windows.Forms.DataGridView dgvUrun;
        private System.Windows.Forms.DataGridView dgvSiparis;
        private System.Windows.Forms.GroupBox gbUrun;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.GroupBox gbSiparis;
        private System.Windows.Forms.ComboBox cmbSiparisMusteriSec;
        private System.Windows.Forms.ComboBox cmbSiparisUrunSec;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmbSiparisKategoriSec;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnSiparisVer;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpSiparisTarihi;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnKategoriEkle;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtKategoriUstKategoriId;
        private System.Windows.Forms.TextBox txtKategoriId;
        private System.Windows.Forms.TextBox txtKategoriAciklama;
        private System.Windows.Forms.TextBox txtKategoriAd;
        private System.Windows.Forms.ComboBox cmbKategoriAktifMi;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtUrunStokAdedi;
        private System.Windows.Forms.TextBox txtUrunFiyat;
        private System.Windows.Forms.TextBox txtUrunId;
        private System.Windows.Forms.TextBox txtUrunAd;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSiparisId;
    }
}

