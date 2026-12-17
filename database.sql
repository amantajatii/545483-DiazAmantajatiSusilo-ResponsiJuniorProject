BEGIN;

CREATE TABLE proyek (
    id_proyek SERIAL PRIMARY KEY,
    nama_proyek varchar(100) NOT NULL,
    client varchar(100) NOT NULL,
    budget numeric(15, 2) NOT NULL CHECK (budget >= 0)
);

CREATE TABLE developer (
    id_dev SERIAL PRIMARY KEY,
    id_proyek integer NOT NULL REFERENCES proyek (id_proyek),
    nama_dev varchar(100) NOT NULL CHECK (btrim(nama_dev) <> ''),
    status_kontrak varchar(9) NOT NULL CHECK (status_kontrak IN ('freelance', 'fulltime')),
    fitur_selesai integer NOT NULL CHECK (fitur_selesai >= 0),
    jumlah_bug integer NOT NULL CHECK (jumlah_bug >= 0)
);

INSERT INTO proyek (nama_proyek, client, budget) VALUES
    ('Web Company Profile', 'CV Sejahtera', 8000000),
    ('Sistem Parkir QR', 'Dinas Perhubungan', 15000000),
    ('IoT Agriulture App', 'Tani Maju Indonesia', 25000000),
    ('E-Commerce Startup', 'PT Maju Mundur', 100000000),
    ('AI Fraud Detection', 'Unicorn Fintech', 150000000);

INSERT INTO developer (id_proyek, nama_dev, status_kontrak, fitur_selesai, jumlah_bug)
SELECT proyek.id_proyek, contoh.nama, contoh.status, contoh.fitur, contoh.bug
FROM (VALUES
    ('Web Company Profile', 'Alya Prameswari', 'fulltime', 12, 2),
    ('Web Company Profile', 'Bagas Wicaksono', 'freelance', 7, 1),
    ('Sistem Parkir QR', 'Citra Maharani', 'fulltime', 10, 3),
    ('IoT Agriulture App', 'Dimas Saputra', 'freelance', 6, 0),
    ('IoT Agriulture App', 'Farah Ramadhani', 'fulltime', 9, 1)
) AS contoh(nama_proyek, nama, status, fitur, bug)
JOIN proyek ON proyek.nama_proyek = contoh.nama_proyek;

COMMIT;
