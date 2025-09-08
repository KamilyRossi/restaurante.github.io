using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TP;
namespace ConsoleApp1{
    internal class Program{
        static void Main(string[] args){
            Queue<string[]> Pedidos = new Queue<string[]>();
            string[] Productos = { "Hamburguesa", "Pizza", "Pancho", "Agua", "Coca-Cola", "Jugo", "Helado", "Batido" };
            List<string> Current = new List<string> { };
            string Key = "";
            Mesas MesasHoy = new Mesas();
            int f = 0;
            while (Key.Trim() != "3"){
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\n -------------------- \n 1. PEDIDOS \n 2. MESAS \n 3. SALIR \n Elija una opción: ");
                Key = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();
                switch (Key.Trim()){
                    case "1":
                        while (Key.Trim() != "4"){
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.Write("\n ------------------ \n 1. ANADIR PEDIDO \n 2. PRÓXIMO PEDIDO \n 3. ENTREGAR PEDIDO \n 4. VOLVER AL MENU \n Elija una opción: ");
                            Key = Console.ReadLine();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Clear();
                            switch (Key.Trim()){
                                case "1":
                                    while (Current.Count() < 3 && Key.ToLower() != "s"){
                                        Console.Write("\n ------------------ \n Lista de productos:\n COMIDA\t\t| BEBIDA\t| POSTRE \n Hamburguesa\t| Agua\t\t| Helado \n Pizza\t\t| Coca-Cola\t| Batido \n Pancho\t\t| Jugo\t\t|\n\n Elija un producto (o escriba S para finalizar el pedido): ");
                                        Key = Console.ReadLine();
                                        f = 0;
                                        foreach (string i in Productos)
                                            if (Key.ToLower() == i.ToLower()){
                                                Console.Write(" ¿Cuantas unidades?");
                                                Key = Console.ReadLine();
                                                try{
                                                    if (Int32.Parse(Key) > 0){
                                                        f = Int32.Parse(Key);
                                                        Current.Add(i + " x" + f);
                                                    }
                                                }
                                                catch (FormatException) { };
                                            }
                                        Console.Clear();
                                        Console.Write(" Productos: " + Current.Count + "/3 \t");
                                        if (f == 0) Console.Write(" Opción inválida.");
                                    }
                                    Pedidos.Enqueue(Current.ToArray());
                                    Current.Clear();
                                    Console.Clear();
                                    break;
                                case "2":
                                    if (Pedidos.Count > 0){
                                        Console.Write(" Próximo pedido: \n");
                                        foreach (string i in Pedidos.Peek().ToArray()) Console.WriteLine(" -" + i);
                                    }
                                    else Console.Write(" No hay pedidos en la fila");
                                    break;
                                case "3":
                                    if (Pedidos.Count > 0){
                                        Pedidos.Dequeue();
                                        Console.Write(" Pedido entregado exitosamente");
                                    }
                                    else Console.Write(" No hay pedidos en la fila");
                                    break;
                                case "4":
                                    Console.Write(" Regresando al menú...");
                                    break;
                                default:
                                    Console.Write(" Opción inválida.");
                                    break;
                            }
                        }
                        Key = "0";
                        break;
                    case "2":
                        while (Key.Trim() != "3"){
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("\n ------------------ \n 1. RESERVAR MESA \n 2. QUITAR RESERVA \n 3. VOLVER AL MENU \n Elija una opción: ");
                            Key = Console.ReadLine();
                            Console.ForegroundColor = ConsoleColor.White;
                            Console.Clear();
                            switch (Key){
                                case "1":
                                case "2":
                                    f = 0;
                                    while (f == 0){
                                        Console.Write("\n ------------------ \n| ");
                                        for (int i = 0; i < MesasHoy.M.Count; i++){
                                            if (Key.Trim() == "1"){
                                                if (MesasHoy.M[i] == false) Console.Write(i+1);
                                                else{ Console.Write("X"); f++; }
                                                }
                                            else{
                                                if (MesasHoy.M[i] == true) Console.Write(i+1);
                                                else{ Console.Write("X"); f++; }
                                                }
                                            Console.Write(" | ");
                                        }
                                        if (f == 10){
                                            Console.Clear();
                                            if (Key.Trim() == "1") Console.Write(" Todas las mesas se encuentran reservadas.");
                                            else Console.Write(" No hay mesas reservadas.");
                                        }
                                        else{
                                            f = 0;
                                            Console.Write("\n\n Elija una mesa: ");
                                            try{
                                                int Key2 = Int32.Parse(Console.ReadLine());
                                                Console.Clear();
                                                if (Key.Trim() == "1") MesasHoy.Reservar(Key2 - 1);
                                                else MesasHoy.Liberar(Key2 - 1);
                                                f = 1;
                                            }
                                            catch(FormatException){};
                                        }
                                    }
                                    Key = "0";
                                    break;
                                case "3":
                                    Console.Write(" Regresando al menú...");
                                    break;
                                default:
                                    Console.Write(" Opción inválida.");
                                    break;
                            }
                        }
                        Key = "0";
                        break;
                    case "3":
                        Console.Write(" Cerrando programa...");
                        break;
                    default:
                        Console.Write(" Opción inválida.");
                        break;
                }
            }
        }
    }
}