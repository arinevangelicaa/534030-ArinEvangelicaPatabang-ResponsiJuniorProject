using _534030_responsi;
using System;
using System.Security.Permissions;
namespace _534030_responsi;
Public abstract class Kinerja
{
    private string nama_developer;
    public string Nama = > nama;
    protected string Nama_developer
    {
        get { return nama_developer; }
        set { nama_developer = value; }
    }
}
public abstract decimal fitur_selesai();
public absract decimal jumlah_bug();
}
public class  proyek : Kinerja
{
    public proyek (string n, int f, int b)
        : base (n, f, b) { }
    public override decimal fitur_selesai()
    {
        return 100
    public override decimal jumlah_bug()
    {
        return 0;
    }
public class kontrak : Kinerja
    {
        public kontrak (string n, int f, int b)
            : base (n, f, b) { }
        public override decimal fitur_selesai()
        {
            return 100;
        }
        public override decimal jumlah_bug()
        {
            return 0;
        }
    }

  
