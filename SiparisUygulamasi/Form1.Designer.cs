namespace SiparisUygulamasi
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
            this.gbMusteri = new System.Windows.Forms.GroupBox();
            this.gbUrun = new System.Windows.Forms.GroupBox();
            this.gbKategori = new System.Windows.Forms.GroupBox();
            this.gbSiparis = new System.Windows.Forms.GroupBox();
            this.btnUrunEkle = new System.Windows.Forms.Button();
            this.btnMusteriEkle = new System.Windows.Forms.Button();
            this.btnKategoriEkle = new System.Windows.Forms.Button();
            this.btnSiparisVer = new System.Windows.Forms.Button();
            this.txtMusteriAd = new System.Windows.Forms.TextBox();
            this.txtMusteriSoyad = new System.Windows.Forms.TextBox();
            this.txtMusteriId = new System.Windows.Forms.TextBox();
            this.txtMusteriEmail = new System.Windows.Forms.TextBox();
            this.txtMusteriTelefon = new System.Windows.Forms.TextBox();
            this.txtMusteriBakiye = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtUrunAd = new System.Windows.Forms.TextBox();
            this.txtUrunId = new System.Windows.Forms.TextBox();
            this.txtUrunFiyat = new System.Windows.Forms.TextBox();
            this.txtUrunStokAdedi = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.txtKategoriAciklama = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtKategoriId = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtKategoriAd = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtKategoriUstId = new System.Windows.Forms.TextBox();
            this.txtSiparisId = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.cmbSiparisMusteriSec = new System.Windows.Forms.ComboBox();
            this.cmbSiparisUrunSec = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.dgvSiparis = new System.Windows.Forms.DataGridView();
            this.dgvKategori = new System.Windows.Forms.DataGridView();
            this.dgvUrun = new System.Windows.Forms.DataGridView();
            this.dgvMusteri = new System.Windows.Forms.DataGridView();
            this.dtpSiparisTarihi = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.cmbUrunKategori = new System.Windows.Forms.ComboBox();
            this.gbMusteri.SuspendLayout();
            this.gbUrun.SuspendLayout();
            this.gbKategori.SuspendLayout();
            this.gbSiparis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparis)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategori)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrun)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteri)).BeginInit();
            this.SuspendLayout();
            // 
            // gbMusteri
            // 
            this.gbMusteri.Controls.Add(this.label5);
            this.gbMusteri.Controls.Add(this.label4);
            this.gbMusteri.Controls.Add(this.label6);
            this.gbMusteri.Controls.Add(this.label3);
            this.gbMusteri.Controls.Add(this.label2);
            this.gbMusteri.Controls.Add(this.label1);
            this.gbMusteri.Controls.Add(this.txtMusteriBakiye);
            this.gbMusteri.Controls.Add(this.txtMusteriTelefon);
            this.gbMusteri.Controls.Add(this.txtMusteriEmail);
            this.gbMusteri.Controls.Add(this.txtMusteriId);
            this.gbMusteri.Controls.Add(this.txtMusteriSoyad);
            this.gbMusteri.Controls.Add(this.txtMusteriAd);
            this.gbMusteri.Controls.Add(this.btnMusteriEkle);
            this.gbMusteri.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbMusteri.Location = new System.Drawing.Point(93, 12);
            this.gbMusteri.Name = "gbMusteri";
            this.gbMusteri.Size = new System.Drawing.Size(285, 406);
            this.gbMusteri.TabIndex = 0;
            this.gbMusteri.TabStop = false;
            this.gbMusteri.Text = "MÜŞTERİ EKLE";
            // 
            // gbUrun
            // 
            this.gbUrun.Controls.Add(this.cmbUrunKategori);
            this.gbUrun.Controls.Add(this.btnUrunEkle);
            this.gbUrun.Controls.Add(this.txtUrunStokAdedi);
            this.gbUrun.Controls.Add(this.label10);
            this.gbUrun.Controls.Add(this.txtUrunAd);
            this.gbUrun.Controls.Add(this.label9);
            this.gbUrun.Controls.Add(this.txtUrunId);
            this.gbUrun.Controls.Add(this.label8);
            this.gbUrun.Controls.Add(this.txtUrunFiyat);
            this.gbUrun.Controls.Add(this.label17);
            this.gbUrun.Controls.Add(this.label7);
            this.gbUrun.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbUrun.Location = new System.Drawing.Point(838, 12);
            this.gbUrun.Name = "gbUrun";
            this.gbUrun.Size = new System.Drawing.Size(285, 406);
            this.gbUrun.TabIndex = 0;
            this.gbUrun.TabStop = false;
            this.gbUrun.Text = "ÜRÜN EKLE";
            // 
            // gbKategori
            // 
            this.gbKategori.Controls.Add(this.btnKategoriEkle);
            this.gbKategori.Controls.Add(this.txtKategoriUstId);
            this.gbKategori.Controls.Add(this.txtKategoriAd);
            this.gbKategori.Controls.Add(this.label14);
            this.gbKategori.Controls.Add(this.label11);
            this.gbKategori.Controls.Add(this.txtKategoriAciklama);
            this.gbKategori.Controls.Add(this.label13);
            this.gbKategori.Controls.Add(this.label12);
            this.gbKategori.Controls.Add(this.txtKategoriId);
            this.gbKategori.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbKategori.Location = new System.Drawing.Point(447, 12);
            this.gbKategori.Name = "gbKategori";
            this.gbKategori.Size = new System.Drawing.Size(285, 406);
            this.gbKategori.TabIndex = 0;
            this.gbKategori.TabStop = false;
            this.gbKategori.Text = "KATEGORİ EKLE";
            // 
            // gbSiparis
            // 
            this.gbSiparis.Controls.Add(this.dtpSiparisTarihi);
            this.gbSiparis.Controls.Add(this.cmbSiparisUrunSec);
            this.gbSiparis.Controls.Add(this.cmbSiparisMusteriSec);
            this.gbSiparis.Controls.Add(this.btnSiparisVer);
            this.gbSiparis.Controls.Add(this.txtSiparisId);
            this.gbSiparis.Controls.Add(this.label19);
            this.gbSiparis.Controls.Add(this.label15);
            this.gbSiparis.Controls.Add(this.label18);
            this.gbSiparis.Controls.Add(this.label16);
            this.gbSiparis.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.gbSiparis.Location = new System.Drawing.Point(1188, 12);
            this.gbSiparis.Name = "gbSiparis";
            this.gbSiparis.Size = new System.Drawing.Size(285, 406);
            this.gbSiparis.TabIndex = 0;
            this.gbSiparis.TabStop = false;
            this.gbSiparis.Text = "SİPARİŞ VER";
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnUrunEkle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnUrunEkle.Location = new System.Drawing.Point(83, 332);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(126, 35);
            this.btnUrunEkle.TabIndex = 0;
            this.btnUrunEkle.Text = "EKLE";
            this.btnUrunEkle.UseVisualStyleBackColor = false;
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            // 
            // btnMusteriEkle
            // 
            this.btnMusteriEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnMusteriEkle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnMusteriEkle.Location = new System.Drawing.Point(66, 332);
            this.btnMusteriEkle.Name = "btnMusteriEkle";
            this.btnMusteriEkle.Size = new System.Drawing.Size(126, 35);
            this.btnMusteriEkle.TabIndex = 0;
            this.btnMusteriEkle.Text = "EKLE";
            this.btnMusteriEkle.UseVisualStyleBackColor = false;
            this.btnMusteriEkle.Click += new System.EventHandler(this.btnMusteriEkle_Click);
            // 
            // btnKategoriEkle
            // 
            this.btnKategoriEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnKategoriEkle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnKategoriEkle.Location = new System.Drawing.Point(70, 332);
            this.btnKategoriEkle.Name = "btnKategoriEkle";
            this.btnKategoriEkle.Size = new System.Drawing.Size(126, 35);
            this.btnKategoriEkle.TabIndex = 0;
            this.btnKategoriEkle.Text = "EKLE";
            this.btnKategoriEkle.UseVisualStyleBackColor = false;
            this.btnKategoriEkle.Click += new System.EventHandler(this.btnKategoriEkle_Click);
            // 
            // btnSiparisVer
            // 
            this.btnSiparisVer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnSiparisVer.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSiparisVer.Location = new System.Drawing.Point(85, 332);
            this.btnSiparisVer.Name = "btnSiparisVer";
            this.btnSiparisVer.Size = new System.Drawing.Size(126, 35);
            this.btnSiparisVer.TabIndex = 0;
            this.btnSiparisVer.Text = "EKLE";
            this.btnSiparisVer.UseVisualStyleBackColor = false;
            this.btnSiparisVer.Click += new System.EventHandler(this.btnSiparisVer_Click);
            // 
            // txtMusteriAd
            // 
            this.txtMusteriAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriAd.Location = new System.Drawing.Point(122, 44);
            this.txtMusteriAd.Name = "txtMusteriAd";
            this.txtMusteriAd.Size = new System.Drawing.Size(140, 29);
            this.txtMusteriAd.TabIndex = 1;
            // 
            // txtMusteriSoyad
            // 
            this.txtMusteriSoyad.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriSoyad.Location = new System.Drawing.Point(122, 79);
            this.txtMusteriSoyad.Name = "txtMusteriSoyad";
            this.txtMusteriSoyad.Size = new System.Drawing.Size(140, 29);
            this.txtMusteriSoyad.TabIndex = 1;
            // 
            // txtMusteriId
            // 
            this.txtMusteriId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriId.Location = new System.Drawing.Point(122, 114);
            this.txtMusteriId.Name = "txtMusteriId";
            this.txtMusteriId.Size = new System.Drawing.Size(140, 29);
            this.txtMusteriId.TabIndex = 1;
            // 
            // txtMusteriEmail
            // 
            this.txtMusteriEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriEmail.Location = new System.Drawing.Point(122, 149);
            this.txtMusteriEmail.Name = "txtMusteriEmail";
            this.txtMusteriEmail.Size = new System.Drawing.Size(140, 29);
            this.txtMusteriEmail.TabIndex = 1;
            // 
            // txtMusteriTelefon
            // 
            this.txtMusteriTelefon.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriTelefon.Location = new System.Drawing.Point(122, 184);
            this.txtMusteriTelefon.Name = "txtMusteriTelefon";
            this.txtMusteriTelefon.Size = new System.Drawing.Size(140, 29);
            this.txtMusteriTelefon.TabIndex = 1;
            // 
            // txtMusteriBakiye
            // 
            this.txtMusteriBakiye.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtMusteriBakiye.Location = new System.Drawing.Point(122, 219);
            this.txtMusteriBakiye.Name = "txtMusteriBakiye";
            this.txtMusteriBakiye.Size = new System.Drawing.Size(140, 29);
            this.txtMusteriBakiye.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(6, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ad :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(6, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 24);
            this.label2.TabIndex = 2;
            this.label2.Text = "Soyad :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(6, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 24);
            this.label3.TabIndex = 2;
            this.label3.Text = "Email :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(6, 187);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 24);
            this.label4.TabIndex = 2;
            this.label4.Text = "Telefon :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(6, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 24);
            this.label5.TabIndex = 2;
            this.label5.Text = "Bakiye :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(6, 114);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 24);
            this.label6.TabIndex = 2;
            this.label6.Text = "Id :";
            // 
            // txtUrunAd
            // 
            this.txtUrunAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunAd.Location = new System.Drawing.Point(130, 88);
            this.txtUrunAd.Name = "txtUrunAd";
            this.txtUrunAd.Size = new System.Drawing.Size(140, 29);
            this.txtUrunAd.TabIndex = 1;
            // 
            // txtUrunId
            // 
            this.txtUrunId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunId.Location = new System.Drawing.Point(130, 123);
            this.txtUrunId.Name = "txtUrunId";
            this.txtUrunId.Size = new System.Drawing.Size(140, 29);
            this.txtUrunId.TabIndex = 1;
            // 
            // txtUrunFiyat
            // 
            this.txtUrunFiyat.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunFiyat.Location = new System.Drawing.Point(130, 158);
            this.txtUrunFiyat.Name = "txtUrunFiyat";
            this.txtUrunFiyat.Size = new System.Drawing.Size(140, 29);
            this.txtUrunFiyat.TabIndex = 1;
            // 
            // txtUrunStokAdedi
            // 
            this.txtUrunStokAdedi.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtUrunStokAdedi.Location = new System.Drawing.Point(130, 193);
            this.txtUrunStokAdedi.Name = "txtUrunStokAdedi";
            this.txtUrunStokAdedi.Size = new System.Drawing.Size(140, 29);
            this.txtUrunStokAdedi.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label7.Location = new System.Drawing.Point(9, 93);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 24);
            this.label7.TabIndex = 2;
            this.label7.Text = "Ad :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label8.Location = new System.Drawing.Point(9, 126);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 24);
            this.label8.TabIndex = 2;
            this.label8.Text = "Id :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label9.Location = new System.Drawing.Point(4, 194);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(111, 24);
            this.label9.TabIndex = 2;
            this.label9.Text = "Stok Adedi :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label10.Location = new System.Drawing.Point(9, 158);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 24);
            this.label10.TabIndex = 2;
            this.label10.Text = "Fiyat :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label11.Location = new System.Drawing.Point(18, 49);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(44, 24);
            this.label11.TabIndex = 2;
            this.label11.Text = "Ad :";
            // 
            // txtKategoriAciklama
            // 
            this.txtKategoriAciklama.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriAciklama.Location = new System.Drawing.Point(139, 114);
            this.txtKategoriAciklama.Name = "txtKategoriAciklama";
            this.txtKategoriAciklama.Size = new System.Drawing.Size(140, 29);
            this.txtKategoriAciklama.TabIndex = 1;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label12.Location = new System.Drawing.Point(18, 82);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(35, 24);
            this.label12.TabIndex = 2;
            this.label12.Text = "Id :";
            // 
            // txtKategoriId
            // 
            this.txtKategoriId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriId.Location = new System.Drawing.Point(139, 79);
            this.txtKategoriId.Name = "txtKategoriId";
            this.txtKategoriId.Size = new System.Drawing.Size(140, 29);
            this.txtKategoriId.TabIndex = 1;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label13.Location = new System.Drawing.Point(13, 150);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(102, 24);
            this.label13.TabIndex = 2;
            this.label13.Text = "Üst Kat. Id :";
            // 
            // txtKategoriAd
            // 
            this.txtKategoriAd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriAd.Location = new System.Drawing.Point(139, 44);
            this.txtKategoriAd.Name = "txtKategoriAd";
            this.txtKategoriAd.Size = new System.Drawing.Size(140, 29);
            this.txtKategoriAd.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label14.Location = new System.Drawing.Point(18, 114);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(96, 24);
            this.label14.TabIndex = 2;
            this.label14.Text = "Açıklama :";
            // 
            // txtKategoriUstId
            // 
            this.txtKategoriUstId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtKategoriUstId.Location = new System.Drawing.Point(139, 149);
            this.txtKategoriUstId.Name = "txtKategoriUstId";
            this.txtKategoriUstId.Size = new System.Drawing.Size(140, 29);
            this.txtKategoriUstId.TabIndex = 1;
            // 
            // txtSiparisId
            // 
            this.txtSiparisId.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisId.Location = new System.Drawing.Point(139, 138);
            this.txtSiparisId.Name = "txtSiparisId";
            this.txtSiparisId.Size = new System.Drawing.Size(140, 29);
            this.txtSiparisId.TabIndex = 1;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label15.Location = new System.Drawing.Point(18, 141);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(35, 24);
            this.label15.TabIndex = 2;
            this.label15.Text = "Id :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label16.Location = new System.Drawing.Point(18, 54);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(81, 24);
            this.label16.TabIndex = 2;
            this.label16.Text = "Müşteri :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label18.Location = new System.Drawing.Point(18, 105);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(61, 24);
            this.label18.TabIndex = 2;
            this.label18.Text = "Ürün :";
            // 
            // cmbSiparisMusteriSec
            // 
            this.cmbSiparisMusteriSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSiparisMusteriSec.FormattingEnabled = true;
            this.cmbSiparisMusteriSec.Location = new System.Drawing.Point(139, 54);
            this.cmbSiparisMusteriSec.Name = "cmbSiparisMusteriSec";
            this.cmbSiparisMusteriSec.Size = new System.Drawing.Size(139, 32);
            this.cmbSiparisMusteriSec.TabIndex = 3;
            // 
            // cmbSiparisUrunSec
            // 
            this.cmbSiparisUrunSec.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.cmbSiparisUrunSec.FormattingEnabled = true;
            this.cmbSiparisUrunSec.Location = new System.Drawing.Point(139, 97);
            this.cmbSiparisUrunSec.Name = "cmbSiparisUrunSec";
            this.cmbSiparisUrunSec.Size = new System.Drawing.Size(139, 32);
            this.cmbSiparisUrunSec.TabIndex = 3;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label19.Location = new System.Drawing.Point(18, 184);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(63, 24);
            this.label19.TabIndex = 2;
            this.label19.Text = "Tarih :";
            // 
            // dgvSiparis
            // 
            this.dgvSiparis.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvSiparis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiparis.Location = new System.Drawing.Point(1188, 550);
            this.dgvSiparis.Name = "dgvSiparis";
            this.dgvSiparis.Size = new System.Drawing.Size(345, 218);
            this.dgvSiparis.TabIndex = 1;
            // 
            // dgvKategori
            // 
            this.dgvKategori.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvKategori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKategori.Location = new System.Drawing.Point(447, 550);
            this.dgvKategori.Name = "dgvKategori";
            this.dgvKategori.Size = new System.Drawing.Size(345, 218);
            this.dgvKategori.TabIndex = 1;
            // 
            // dgvUrun
            // 
            this.dgvUrun.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvUrun.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUrun.Location = new System.Drawing.Point(809, 550);
            this.dgvUrun.Name = "dgvUrun";
            this.dgvUrun.Size = new System.Drawing.Size(345, 218);
            this.dgvUrun.TabIndex = 1;
            // 
            // dgvMusteri
            // 
            this.dgvMusteri.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvMusteri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMusteri.Location = new System.Drawing.Point(33, 550);
            this.dgvMusteri.Name = "dgvMusteri";
            this.dgvMusteri.Size = new System.Drawing.Size(345, 218);
            this.dgvMusteri.TabIndex = 1;
            // 
            // dtpSiparisTarihi
            // 
            this.dtpSiparisTarihi.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpSiparisTarihi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.dtpSiparisTarihi.Location = new System.Drawing.Point(140, 184);
            this.dtpSiparisTarihi.Name = "dtpSiparisTarihi";
            this.dtpSiparisTarihi.Size = new System.Drawing.Size(139, 22);
            this.dtpSiparisTarihi.TabIndex = 4;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label17.Location = new System.Drawing.Point(9, 49);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(89, 24);
            this.label17.TabIndex = 2;
            this.label17.Text = "Kategori :";
            // 
            // cmbUrunKategori
            // 
            this.cmbUrunKategori.FormattingEnabled = true;
            this.cmbUrunKategori.Location = new System.Drawing.Point(130, 41);
            this.cmbUrunKategori.Name = "cmbUrunKategori";
            this.cmbUrunKategori.Size = new System.Drawing.Size(140, 32);
            this.cmbUrunKategori.TabIndex = 3;
            this.cmbUrunKategori.SelectedIndexChanged += new System.EventHandler(this.cmbUrunKategori_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1611, 780);
            this.Controls.Add(this.dgvMusteri);
            this.Controls.Add(this.dgvUrun);
            this.Controls.Add(this.dgvKategori);
            this.Controls.Add(this.dgvSiparis);
            this.Controls.Add(this.gbSiparis);
            this.Controls.Add(this.gbKategori);
            this.Controls.Add(this.gbUrun);
            this.Controls.Add(this.gbMusteri);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sipariş Verme Uygulaması";
            this.gbMusteri.ResumeLayout(false);
            this.gbMusteri.PerformLayout();
            this.gbUrun.ResumeLayout(false);
            this.gbUrun.PerformLayout();
            this.gbKategori.ResumeLayout(false);
            this.gbKategori.PerformLayout();
            this.gbSiparis.ResumeLayout(false);
            this.gbSiparis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiparis)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategori)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrun)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteri)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbMusteri;
        private System.Windows.Forms.GroupBox gbUrun;
        private System.Windows.Forms.GroupBox gbKategori;
        private System.Windows.Forms.GroupBox gbSiparis;
        private System.Windows.Forms.TextBox txtMusteriAd;
        private System.Windows.Forms.Button btnMusteriEkle;
        private System.Windows.Forms.Button btnUrunEkle;
        private System.Windows.Forms.Button btnKategoriEkle;
        private System.Windows.Forms.Button btnSiparisVer;
        private System.Windows.Forms.TextBox txtMusteriId;
        private System.Windows.Forms.TextBox txtMusteriSoyad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMusteriBakiye;
        private System.Windows.Forms.TextBox txtMusteriTelefon;
        private System.Windows.Forms.TextBox txtMusteriEmail;
        private System.Windows.Forms.TextBox txtUrunStokAdedi;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtUrunAd;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtUrunId;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtUrunFiyat;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtKategoriUstId;
        private System.Windows.Forms.TextBox txtKategoriAd;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtKategoriAciklama;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtKategoriId;
        private System.Windows.Forms.TextBox txtSiparisId;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox cmbSiparisUrunSec;
        private System.Windows.Forms.ComboBox cmbSiparisMusteriSec;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.DataGridView dgvSiparis;
        private System.Windows.Forms.DataGridView dgvKategori;
        private System.Windows.Forms.DataGridView dgvUrun;
        private System.Windows.Forms.DataGridView dgvMusteri;
        private System.Windows.Forms.DateTimePicker dtpSiparisTarihi;
        private System.Windows.Forms.ComboBox cmbUrunKategori;
        private System.Windows.Forms.Label label17;
    }
}

