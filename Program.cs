using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary <int , string> estudiantes = new Dictionary<int , string>();

            estudiantes.Add(1995," Alejandra Castro");
            estudiantes.Add(2026, " Sofia Lopez");
            estudiantes.Add(2601, " Brisa cifuentes");
            estudiantes.Add(2620," Berta maldonado");
            estudiantes.Add(9520, " Carla Malta");



            Console.WriteLine(" lista de estudiantes");
            foreach (var item in estudiantes)
            {
                 Console.WriteLine( item.Key + item.Value);
            }

        }
    }
}
