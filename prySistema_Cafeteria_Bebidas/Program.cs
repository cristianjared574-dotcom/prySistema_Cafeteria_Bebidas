using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySistema_Cafeteria_Bebidas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float Total_Pagar = 0;


            //creacion de una lista generica
            List<Bebidas> pedido_bebida = new List<Bebidas>();

            //polimorfismo
            pedido_bebida.Add(new BebidaCaliente("Cafe americano", "Grande", 85, 90.5f));
            pedido_bebida.Add(new BebidaCaliente("Espresso", "Mediano", 75, 89.5f));
            pedido_bebida.Add(new BebidaCaliente("Capuchino", "Mediano", 75, 90.0f));
            pedido_bebida.Add(new BebidaFria("Limonada", "Grande", 90, 10));
            pedido_bebida.Add(new BebidaFria("Frappe de Moka", "Mediano", 50, 12));

            //ciclo foreach, recorre la lista tratando a todos los objetos bajo la abstracción genérica de Bebida.
            //el var detecta automaticamente el tipo de dato que es Bebidas, por la lista generica que todos son tipo Bebidas.
            foreach (var bebida in pedido_bebida)
            {
                Console.WriteLine(bebida.preparar());

                if (bebida is BebidaCaliente bebida_caliente)
                {
                    if (bebida_caliente.temperatura > 88)
                    {
                        Console.WriteLine("[!] ADVERTENCIA: ¡Cuidado, bebida muy caliente!\n");
                    }
                }

                Total_Pagar = Total_Pagar + bebida.Precio;
            }
            Console.WriteLine("\n Total a pagar: $" + Total_Pagar);
        }
    }
}
