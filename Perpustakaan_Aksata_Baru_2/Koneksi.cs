using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Perpustakaan_Aksata_Baru_2
{
    class Koneksi
    {
        // Ganti Data Source Sesuai Server Anda, dan gunakan user/pass SQL yang baru
        public static string conn = "Data Source=localhost\\MSSQLSERVER01; Initial Catalog=Perpus; Integrated Security = True";
    }

    // Class ini berfungsi sebagai session untuk menyimpan data pengguna yang login
    public class Model
    {
        // Properti static untuk menyimpan nama pengguna
        public static string name { get; set; }
    }
}