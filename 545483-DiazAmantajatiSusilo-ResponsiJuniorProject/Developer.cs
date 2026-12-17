namespace _545483_DiazAmantajatiSusilo_ResponsiJuniorProject;

internal abstract class Developer
{
    private readonly string nama;

    public string Nama
    {
        get { return nama; }
    }

    public int IdProyek { get; }
    public int FiturSelesai { get; }
    public int JumlahBug { get; }

    protected Developer(int idProyek, string nama, int fiturSelesai, int jumlahBug)
    {
        nama = nama.Trim();
        if (nama.Length == 0 || nama.Length > 100)
            throw new ArgumentException("Nama developer harus berisi 1 sampai 100 karakter.");

        if (idProyek <= 0 || fiturSelesai < 0 || jumlahBug < 0)
            throw new ArgumentException("Pilih proyek dan masukkan jumlah fitur serta bug yang valid.");

        this.nama = nama;
        IdProyek = idProyek;
        FiturSelesai = fiturSelesai;
        JumlahBug = jumlahBug;
    }

    public abstract string AmbilStatusKontrak();
}

internal class DeveloperFreelance : Developer
{
    public const string Status = "freelance";

    public DeveloperFreelance(int idProyek, string nama, int fiturSelesai, int jumlahBug)
        : base(idProyek, nama, fiturSelesai, jumlahBug)
    {
    }

    public override string AmbilStatusKontrak()
    {
        return Status;
    }
}

internal class DeveloperFulltime : Developer
{
    public const string Status = "fulltime";

    public DeveloperFulltime(int idProyek, string nama, int fiturSelesai, int jumlahBug)
        : base(idProyek, nama, fiturSelesai, jumlahBug)
    {
    }

    public override string AmbilStatusKontrak()
    {
        return Status;
    }
}
