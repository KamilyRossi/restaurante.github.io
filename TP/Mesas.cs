using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace TP{
    internal class Mesas{
        public Dictionary<int, bool> M = new Dictionary<int, bool>();
        public Mesas(){
            for (int i = 0; i < 10; i++) M.Add(i, false);
        }
        public void Reservar(int m){
            if (M.ContainsKey(m)){
                if (M[m] == false) M[m] = true;
                else Console.WriteLine(" Esa mesa ya se encuentra ocupada.");
            }else Console.WriteLine(" No se encontró la mesa solicitada.");
            return;
        }
        public void Liberar(int m){
            if (M.ContainsKey(m)){
                if (M[m] == true) M[m] = false;
                else Console.WriteLine(" Esa mesa no se encuentra ocupada.");
            }else Console.WriteLine(" No se encontró la mesa solicitada.");
            return;
        }
    }
}