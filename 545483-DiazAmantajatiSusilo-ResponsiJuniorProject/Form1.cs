using System.Data;
using Npgsql;

namespace _545483_DiazAmantajatiSusilo_ResponsiJuniorProject;

public partial class Form1 : Form
{
    private readonly Database database;
    private int? idPilihan;
    private bool sibuk;

    public Form1()
    {
        InitializeComponent();

        Text = new PengaturanAplikasi().Title;
        judul.Text = Text;
        kontrak.Items.Add(DeveloperFreelance.Status);
        kontrak.Items.Add(DeveloperFulltime.Status);
        proyek.DisplayMember = "nama_proyek";
        proyek.ValueMember = "id_proyek";

        string koneksi = Environment.GetEnvironmentVariable("RESPONSI_DB")
            ?? "Host=localhost;Database=responsi_developer;Username=postgres;Timeout=5";
        database = new Database(koneksi);
    }

    private void Form1_Shown(object? sender, EventArgs e)
    {
        Jalankan(MuatData);
    }

    private void MuatUlang_Click(object? sender, EventArgs e)
    {
        Jalankan(MuatData);
    }

    private void Tambah_Click(object? sender, EventArgs e)
    {
        if (!idPilihan.HasValue)
            Jalankan(SimpanDeveloper);
    }

    private void Ubah_Click(object? sender, EventArgs e)
    {
        if (idPilihan.HasValue)
            Jalankan(SimpanDeveloper);
    }

    private void Hapus_Click(object? sender, EventArgs e)
    {
        if (!idPilihan.HasValue || tabel.CurrentRow == null)
            return;

        int id = idPilihan.Value;
        string namaDeveloper = Convert.ToString(tabel.CurrentRow.Cells["kolomNamaDev"].Value) ?? "";
        DialogResult jawaban = MessageBox.Show(this, $"Hapus developer {namaDeveloper}?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
        if (jawaban == DialogResult.Yes)
            Jalankan(() => HapusDeveloper(id));
    }

    private void Tabel_CellEnter(object? sender, DataGridViewCellEventArgs e)
    {
        if (sibuk || e.RowIndex < 0)
            return;

        var baris = tabel.Rows[e.RowIndex];
        if (baris.Cells["kolomIdDev"].Value is not int id ||
            baris.Cells["kolomIdProyek"].Value is not int idProyek)
            return;

        idPilihan = id;
        nama.Text = Convert.ToString(baris.Cells["kolomNamaDev"].Value);
        kontrak.SelectedItem = Convert.ToString(baris.Cells["kolomKontrak"].Value);
        proyek.SelectedValue = idProyek;
        fitur.Value = Convert.ToInt32(baris.Cells["kolomFitur"].Value);
        bug.Value = Convert.ToInt32(baris.Cells["kolomBug"].Value);
        AturTombol();
        status.Text = $"Mengedit {nama.Text} (Esc untuk batal)";
    }

    private void MuatData()
    {
        DataTable daftarProyek = database.AmbilProyek();
        DataTable daftarDeveloper = database.AmbilDeveloper();
        proyek.DataSource = daftarProyek;
        tabel.DataSource = daftarDeveloper;
        KosongkanEditor();

        if (daftarProyek.Rows.Count == 0)
            status.Text = "Belum ada proyek di database.";
        else
            status.Text = $"{daftarDeveloper.Rows.Count} developer";
    }

    private void SimpanDeveloper()
    {
        string namaDeveloper = nama.Text.Trim();
        if (namaDeveloper == "")
            throw new ArgumentException("Isi nama developer.");

        if (proyek.SelectedValue is not int idProyek)
            throw new ArgumentException("Pilih proyek developer.");

        if (kontrak.SelectedIndex < 0)
            throw new ArgumentException("Pilih status kontrak developer.");

        int jumlahFitur = (int)fitur.Value;
        int jumlahBug = (int)bug.Value;
        Developer developer;
        if (kontrak.Text == DeveloperFreelance.Status)
            developer = new DeveloperFreelance(idProyek, namaDeveloper, jumlahFitur, jumlahBug);
        else
            developer = new DeveloperFulltime(idProyek, namaDeveloper, jumlahFitur, jumlahBug);

        int baris = database.SimpanDeveloper(idPilihan, developer);
        if (baris == 1)
            MuatSetelahPerubahan("Developer disimpan.");
        else
            MuatSetelahPerubahan("Developer sudah dihapus dari database.");
    }

    private void HapusDeveloper(int id)
    {
        int baris = database.HapusDeveloper(id);
        if (baris == 1)
            MuatSetelahPerubahan("Developer dihapus.");
        else
            MuatSetelahPerubahan("Developer sudah dihapus dari database.");
    }

    private void MuatSetelahPerubahan(string hasil)
    {
        tabel.DataSource = null;
        KosongkanEditor();
        status.Text = hasil;
        MuatData();
        status.Text = hasil;
    }

    private void KosongkanEditor()
    {
        idPilihan = null;
        tabel.CurrentCell = null;
        tabel.ClearSelection();
        nama.Clear();
        kontrak.SelectedIndex = -1;
        proyek.SelectedIndex = -1;
        fitur.Value = 0;
        bug.Value = 0;
        AturTombol();
        status.Text = "";

        if (!sibuk)
            nama.Focus();
    }

    private void AturTombol()
    {
        tambah.Enabled = !sibuk && !idPilihan.HasValue && proyek.Items.Count > 0;
        ubah.Enabled = !sibuk && idPilihan.HasValue;
        hapus.Enabled = ubah.Enabled;
    }

    private void Jalankan(Action tugas)
    {
        if (sibuk)
            return;

        sibuk = true;
        editor.Enabled = tabel.Enabled = muatUlang.Enabled = false;
        AturTombol();
        status.Text = "Memproses data...";
        try
        {
            tugas();
        }
        catch (ArgumentException ex)
        {
            status.Text = "Periksa isian atau konfigurasi koneksi.";
            MessageBox.Show(this, ex.ParamName == null ? ex.Message : status.Text,
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (NpgsqlException ex)
        {
            if (status.Text == "Memproses data...")
                status.Text = "Operasi PostgreSQL gagal.";
            else
                status.Text += " Gagal memuat ulang tabel.";

            MessageBox.Show(this, $"{status.Text}\n\n{ex.Message}\nPeriksa koneksi dan pastikan database.sql sudah dijalankan.",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            editor.Enabled = proyek.Items.Count > 0;
            tabel.Enabled = muatUlang.Enabled = true;
            sibuk = false;
            AturTombol();
        }
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape && editor.Enabled)
        {
            KosongkanEditor();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
}
