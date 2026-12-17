using System.Data;

namespace _534030_responsi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        insert_data. Click += new EventHandler(insert_data_Click);
        update_data.Click += new EventHandler(update_data_Click);
        delete_data.Click += new EventHandler(delete_data_Click);   

        }
        NpsqlConnection Koneksi()
        {
            var b = new NpsqlConnectionStringBuilder
            {
               Host = "localhost",
                Port = 5432,
                Database = "534030_responsi2",
                Username = "postgres",
                Password = "usti"
            };
            return new NpgsqlConnection(b.ConnectionString);
        }
        DataTable Baca (String sql) {             using (var co = Koneksi())
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dt = new DataTable();
                        dt.Load(reader);
                        return dt;
                    }
                Kinerja buat (String n, string j, int f, int b)
                    {
                        return j == "Tetap" ? new Tetap (n,f,b) : j == "Proyek" ? new Proyek(n, f, b) : new Kontrak(n, f, b);
                    }
        void Insert ()
                    {
                        cbP.DisplayMember = "Nama";
                        cbP.ValueMember = "Jenis";
                        cbP.DataSource = Baca ("SELECT * FROM st_developer");
                        var t = Baca(
                            "SELECT * FROM st_developer");
                        t.Columns.Add("FiturSelesai", typeof(decimal), "FiturSelesai()");
                        t.Columns.Add("JumlahBug", typeof(decimal), "JumlahBug()");
                        foreach (DataRow row in t.Rows)
                        {
                            var k = Buat(row["Nama"].ToString(), row["Jenis"].ToString(), Convert.ToInt32(row["Fitur"]), Convert.ToInt32(row["Bug"]));
                            row["FiturSelesai"] = k.FiturSelesai();
                            row["JumlahBug"] = k.JumlahBug();
                        }
                        GridItem.DataSource = t;
                        GridItem.Equals("Nama");
                        GridItem.Equals("Proyek");
                        GridItem.Equals("Kontrak");



                    }
                }
            }
        }
