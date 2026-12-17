namespace _545483_DiazAmantajatiSusilo_ResponsiJuniorProject
{
    partial class Form1
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelUtama = new Panel();
            logo = new Label();
            judul = new Label();
            subjudul = new Label();
            editor = new Panel();
            grupDeveloper = new GroupBox();
            labelNama = new Label();
            nama = new TextBox();
            labelProyek = new Label();
            proyek = new ComboBox();
            labelKontrak = new Label();
            kontrak = new ComboBox();
            grupKinerja = new GroupBox();
            labelFitur = new Label();
            fitur = new NumericUpDown();
            petunjukFitur = new Label();
            labelBug = new Label();
            bug = new NumericUpDown();
            petunjukBug = new Label();
            tambah = new Button();
            ubah = new Button();
            hapus = new Button();
            judulTabel = new Label();
            tabel = new DataGridView();
            kolomNamaDev = new DataGridViewTextBoxColumn();
            kolomKontrak = new DataGridViewTextBoxColumn();
            kolomProyekDev = new DataGridViewTextBoxColumn();
            kolomFitur = new DataGridViewTextBoxColumn();
            kolomBug = new DataGridViewTextBoxColumn();
            kolomIdDev = new DataGridViewTextBoxColumn();
            kolomIdProyek = new DataGridViewTextBoxColumn();
            status = new Label();
            muatUlang = new Button();

            panelUtama.SuspendLayout();
            editor.SuspendLayout();
            grupDeveloper.SuspendLayout();
            grupKinerja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fitur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bug).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tabel).BeginInit();
            SuspendLayout();

            // panelUtama
            panelUtama.BackColor = Color.FromArgb(212, 208, 200);
            panelUtama.Dock = DockStyle.Fill;
            panelUtama.Size = new Size(802, 657);
            panelUtama.Name = "panelUtama";
            panelUtama.Controls.Add(logo);
            panelUtama.Controls.Add(judul);
            panelUtama.Controls.Add(subjudul);
            panelUtama.Controls.Add(editor);
            panelUtama.Controls.Add(tambah);
            panelUtama.Controls.Add(ubah);
            panelUtama.Controls.Add(hapus);
            panelUtama.Controls.Add(judulTabel);
            panelUtama.Controls.Add(tabel);
            panelUtama.Controls.Add(status);
            panelUtama.Controls.Add(muatUlang);

            // logo
            logo.AutoSize = false;
            logo.Location = new Point(15, 15);
            logo.Text = "LOGO";
            logo.BorderStyle = BorderStyle.Fixed3D;
            logo.Size = new Size(56, 51);
            logo.TextAlign = ContentAlignment.MiddleCenter;
            logo.Name = "logo";

            // judul
            judul.AutoSize = true;
            judul.Location = new Point(86, 18);
            judul.Text = "Responsi Junior Project";
            judul.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            judul.Name = "judul";

            // subjudul
            subjudul.AutoSize = true;
            subjudul.Location = new Point(86, 45);
            subjudul.Text = "Developer team performance tracker";
            subjudul.Name = "subjudul";

            // editor
            editor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            editor.Enabled = false;
            editor.Location = new Point(18, 82);
            editor.Size = new Size(766, 236);
            editor.TabIndex = 0;
            editor.Name = "editor";
            editor.Controls.Add(grupDeveloper);
            editor.Controls.Add(grupKinerja);

            // grupDeveloper
            grupDeveloper.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grupDeveloper.Location = new Point(0, 0);
            grupDeveloper.Size = new Size(766, 132);
            grupDeveloper.TabIndex = 0;
            grupDeveloper.TabStop = false;
            grupDeveloper.Text = "Data Developer";
            grupDeveloper.Name = "grupDeveloper";
            grupDeveloper.Controls.Add(labelNama);
            grupDeveloper.Controls.Add(nama);
            grupDeveloper.Controls.Add(labelProyek);
            grupDeveloper.Controls.Add(proyek);
            grupDeveloper.Controls.Add(labelKontrak);
            grupDeveloper.Controls.Add(kontrak);

            // labelNama
            labelNama.AutoSize = true;
            labelNama.Location = new Point(15, 31);
            labelNama.Text = "Nama developer:";
            labelNama.TabIndex = 0;
            labelNama.Name = "labelNama";

            // nama
            nama.AccessibleName = "Nama developer";
            nama.Location = new Point(172, 26);
            nama.Size = new Size(198, 27);
            nama.MaxLength = 100;
            nama.TabIndex = 1;
            nama.Name = "nama";

            // labelProyek
            labelProyek.AutoSize = true;
            labelProyek.Location = new Point(15, 64);
            labelProyek.Text = "Pilih proyek:";
            labelProyek.TabIndex = 2;
            labelProyek.Name = "labelProyek";

            // proyek
            proyek.AccessibleName = "Proyek";
            proyek.DropDownStyle = ComboBoxStyle.DropDownList;
            proyek.FormattingEnabled = true;
            proyek.Location = new Point(172, 59);
            proyek.Size = new Size(198, 28);
            proyek.TabIndex = 3;
            proyek.Name = "proyek";

            // labelKontrak
            labelKontrak.AutoSize = true;
            labelKontrak.Location = new Point(15, 98);
            labelKontrak.Text = "Status kontrak:";
            labelKontrak.TabIndex = 4;
            labelKontrak.Name = "labelKontrak";

            // kontrak
            kontrak.AccessibleName = "Status kontrak";
            kontrak.DropDownStyle = ComboBoxStyle.DropDownList;
            kontrak.FormattingEnabled = true;
            kontrak.Location = new Point(172, 93);
            kontrak.Size = new Size(198, 28);
            kontrak.TabIndex = 5;
            kontrak.Name = "kontrak";

            // grupKinerja
            grupKinerja.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grupKinerja.Location = new Point(0, 140);
            grupKinerja.Size = new Size(766, 96);
            grupKinerja.TabIndex = 1;
            grupKinerja.TabStop = false;
            grupKinerja.Text = "Data Kinerja";
            grupKinerja.Name = "grupKinerja";
            grupKinerja.Controls.Add(labelFitur);
            grupKinerja.Controls.Add(fitur);
            grupKinerja.Controls.Add(petunjukFitur);
            grupKinerja.Controls.Add(labelBug);
            grupKinerja.Controls.Add(bug);
            grupKinerja.Controls.Add(petunjukBug);

            // labelFitur
            labelFitur.AutoSize = true;
            labelFitur.Location = new Point(15, 30);
            labelFitur.Text = "Fitur selesai:";
            labelFitur.TabIndex = 0;
            labelFitur.Name = "labelFitur";

            // fitur
            fitur.AccessibleName = "Fitur selesai";
            fitur.Location = new Point(172, 25);
            fitur.Size = new Size(198, 27);
            fitur.Maximum = 2147483647M;
            fitur.TabIndex = 1;
            fitur.Name = "fitur";

            // petunjukFitur
            petunjukFitur.AutoSize = true;
            petunjukFitur.Location = new Point(381, 30);
            petunjukFitur.Text = "(Jumlah fitur yg dikerjakan)";
            petunjukFitur.Name = "petunjukFitur";

            // labelBug
            labelBug.AutoSize = true;
            labelBug.Location = new Point(15, 64);
            labelBug.Text = "Jumlah bug:";
            labelBug.TabIndex = 2;
            labelBug.Name = "labelBug";

            // bug
            bug.AccessibleName = "Jumlah bug";
            bug.Location = new Point(172, 59);
            bug.Size = new Size(198, 27);
            bug.Maximum = 2147483647M;
            bug.TabIndex = 3;
            bug.Name = "bug";

            // petunjukBug
            petunjukBug.AutoSize = true;
            petunjukBug.Location = new Point(381, 64);
            petunjukBug.Text = "(Jumlah bug yg ditemukan)";
            petunjukBug.Name = "petunjukBug";

            // tambah
            tambah.Location = new Point(20, 332);
            tambah.Size = new Size(70, 27);
            tambah.TabIndex = 1;
            tambah.Text = "&INSERT";
            tambah.UseVisualStyleBackColor = true;
            tambah.Enabled = false;
            tambah.Name = "tambah";
            tambah.Click += Tambah_Click;

            // ubah
            ubah.Location = new Point(100, 332);
            ubah.Size = new Size(73, 27);
            ubah.TabIndex = 2;
            ubah.Text = "&UPDATE";
            ubah.UseVisualStyleBackColor = true;
            ubah.Enabled = false;
            ubah.Name = "ubah";
            ubah.Click += Ubah_Click;

            // hapus
            hapus.Location = new Point(183, 332);
            hapus.Size = new Size(73, 27);
            hapus.TabIndex = 3;
            hapus.Text = "&DELETE";
            hapus.UseVisualStyleBackColor = true;
            hapus.Enabled = false;
            hapus.Name = "hapus";
            hapus.Click += Hapus_Click;

            // judulTabel
            judulTabel.AutoSize = true;
            judulTabel.Location = new Point(19, 373);
            judulTabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            judulTabel.Text = "DAFTAR PERFORMA TIM";
            judulTabel.Name = "judulTabel";

            // tabel
            tabel.AccessibleName = "Daftar developer";
            tabel.AllowUserToAddRows = false;
            tabel.AllowUserToDeleteRows = false;
            tabel.AllowUserToResizeRows = false;
            tabel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabel.BackgroundColor = SystemColors.Window;
            tabel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabel.Location = new Point(18, 398);
            tabel.Size = new Size(766, 199);
            tabel.MultiSelect = false;
            tabel.ReadOnly = true;
            tabel.RowHeadersVisible = false;
            tabel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabel.TabIndex = 4;
            tabel.Name = "tabel";
            tabel.AutoGenerateColumns = false;
            tabel.Columns.AddRange(new DataGridViewColumn[] { kolomNamaDev, kolomKontrak, kolomProyekDev, kolomFitur, kolomBug, kolomIdDev, kolomIdProyek });
            tabel.CellEnter += Tabel_CellEnter;

            // kolomNamaDev
            kolomNamaDev.HeaderText = "Nama developer";
            kolomNamaDev.DataPropertyName = "nama_dev";
            kolomNamaDev.ReadOnly = true;
            kolomNamaDev.FillWeight = 135;
            kolomNamaDev.Name = "kolomNamaDev";

            // kolomKontrak
            kolomKontrak.HeaderText = "Status kontrak";
            kolomKontrak.DataPropertyName = "status_kontrak";
            kolomKontrak.ReadOnly = true;
            kolomKontrak.Name = "kolomKontrak";

            // kolomProyekDev
            kolomProyekDev.HeaderText = "Nama proyek";
            kolomProyekDev.DataPropertyName = "nama_proyek";
            kolomProyekDev.ReadOnly = true;
            kolomProyekDev.FillWeight = 135;
            kolomProyekDev.Name = "kolomProyekDev";

            // kolomFitur
            kolomFitur.HeaderText = "Fitur selesai";
            kolomFitur.DataPropertyName = "fitur_selesai";
            kolomFitur.ReadOnly = true;
            kolomFitur.FillWeight = 65;
            kolomFitur.Name = "kolomFitur";

            // kolomBug
            kolomBug.HeaderText = "Jumlah bug";
            kolomBug.DataPropertyName = "jumlah_bug";
            kolomBug.ReadOnly = true;
            kolomBug.FillWeight = 65;
            kolomBug.Name = "kolomBug";

            // kolomIdDev
            kolomIdDev.DataPropertyName = "id_dev";
            kolomIdDev.Name = "kolomIdDev";
            kolomIdDev.Visible = false;

            // kolomIdProyek
            kolomIdProyek.DataPropertyName = "id_proyek";
            kolomIdProyek.Name = "kolomIdProyek";
            kolomIdProyek.Visible = false;

            // status
            status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            status.AutoEllipsis = true;
            status.Location = new Point(20, 610);
            status.Size = new Size(660, 28);
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.Name = "status";

            // muatUlang
            muatUlang.Location = new Point(692, 611);
            muatUlang.Size = new Size(92, 27);
            muatUlang.TabIndex = 5;
            muatUlang.Text = "&Muat ulang";
            muatUlang.UseVisualStyleBackColor = true;
            muatUlang.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            muatUlang.Name = "muatUlang";
            muatUlang.Click += MuatUlang_Click;

            // Form1
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 675);
            Controls.Add(panelUtama);
            MinimumSize = new Size(665, 570);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Responsi Junior Project";
            Shown += Form1_Shown;

            ((System.ComponentModel.ISupportInitialize)fitur).EndInit();
            ((System.ComponentModel.ISupportInitialize)bug).EndInit();
            ((System.ComponentModel.ISupportInitialize)tabel).EndInit();
            grupKinerja.ResumeLayout(false);
            grupKinerja.PerformLayout();
            grupDeveloper.ResumeLayout(false);
            grupDeveloper.PerformLayout();
            editor.ResumeLayout(false);
            panelUtama.ResumeLayout(false);
            panelUtama.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUtama;
        private Label logo;
        private Label judul;
        private Label subjudul;
        private Panel editor;
        private GroupBox grupDeveloper;
        private Label labelNama;
        private TextBox nama;
        private Label labelProyek;
        private ComboBox proyek;
        private Label labelKontrak;
        private ComboBox kontrak;
        private GroupBox grupKinerja;
        private Label labelFitur;
        private NumericUpDown fitur;
        private Label petunjukFitur;
        private Label labelBug;
        private NumericUpDown bug;
        private Label petunjukBug;
        private Button tambah;
        private Button ubah;
        private Button hapus;
        private Label judulTabel;
        private DataGridView tabel;
        private DataGridViewTextBoxColumn kolomNamaDev;
        private DataGridViewTextBoxColumn kolomKontrak;
        private DataGridViewTextBoxColumn kolomProyekDev;
        private DataGridViewTextBoxColumn kolomFitur;
        private DataGridViewTextBoxColumn kolomBug;
        private DataGridViewTextBoxColumn kolomIdDev;
        private DataGridViewTextBoxColumn kolomIdProyek;
        private Label status;
        private Button muatUlang;
    }
}
