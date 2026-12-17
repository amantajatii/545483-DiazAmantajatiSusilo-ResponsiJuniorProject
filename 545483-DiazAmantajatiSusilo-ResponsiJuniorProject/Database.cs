using System.Data;
using Npgsql;

namespace _545483_DiazAmantajatiSusilo_ResponsiJuniorProject;

internal class Database
{
    private readonly string connectionString;

    public Database(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public DataTable AmbilProyek()
    {
        return BacaTabel("SELECT id_proyek, nama_proyek FROM proyek ORDER BY nama_proyek, id_proyek");
    }

    public DataTable AmbilDeveloper()
    {
        string sql = """
            SELECT d.id_dev, d.id_proyek, d.nama_dev, d.status_kontrak,
                   p.nama_proyek, d.fitur_selesai, d.jumlah_bug
            FROM developer d
            JOIN proyek p ON d.id_proyek = p.id_proyek
            ORDER BY d.nama_dev, d.id_dev
            """;

        return BacaTabel(sql);
    }

    private DataTable BacaTabel(string sql)
    {
        using var koneksi = new NpgsqlConnection(connectionString);
        koneksi.Open();

        using var perintah = new NpgsqlCommand(sql, koneksi);
        using var pembaca = perintah.ExecuteReader();
        var tabel = new DataTable();
        tabel.Load(pembaca);
        return tabel;
    }

    public int SimpanDeveloper(int? id, Developer developer)
    {
        string sql;
        if (id.HasValue)
        {
            sql = """
                UPDATE developer
                SET id_proyek = @proyek, nama_dev = @nama, status_kontrak = @status,
                    fitur_selesai = @fitur, jumlah_bug = @bug
                WHERE id_dev = @id
                """;
        }
        else
        {
            sql = """
                INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
                VALUES (@proyek, @nama, @status, @fitur, @bug)
                """;
        }

        using var koneksi = new NpgsqlConnection(connectionString);
        koneksi.Open();

        using var perintah = new NpgsqlCommand(sql, koneksi);
        perintah.Parameters.AddWithValue("proyek", developer.IdProyek);
        perintah.Parameters.AddWithValue("nama", developer.Nama);
        perintah.Parameters.AddWithValue("status", developer.AmbilStatusKontrak());
        perintah.Parameters.AddWithValue("fitur", developer.FiturSelesai);
        perintah.Parameters.AddWithValue("bug", developer.JumlahBug);
        if (id.HasValue)
            perintah.Parameters.AddWithValue("id", id.Value);

        return perintah.ExecuteNonQuery();
    }

    public int HapusDeveloper(int id)
    {
        string sql = "DELETE FROM developer WHERE id_dev = @id";
        using var koneksi = new NpgsqlConnection(connectionString);
        koneksi.Open();

        using var perintah = new NpgsqlCommand(sql, koneksi);
        perintah.Parameters.AddWithValue("id", id);
        return perintah.ExecuteNonQuery();
    }
}
