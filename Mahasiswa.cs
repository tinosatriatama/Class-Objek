using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_ObjectMahasiswa6581
{
    public class Mahasiswa
    {
        // properties
        
        public string NIM { get; set; }

        public string Nama { get; set; }

        public float Ipk { get; set; }

        // method

        public void Registrasi()
        {
            Console.WriteLine("Nama: {0}", Nama);
            Console.WriteLine("NIM: {0}", NIM);
            Console.WriteLine("Ipk: {0}", Ipk);
            Console.WriteLine("\nTelah melakukan registrasi");
        }
        public void IsiKrs()
        {
            Console.WriteLine("{0} sedang melakukan proses Krs", Nama);

        }
    }
}
