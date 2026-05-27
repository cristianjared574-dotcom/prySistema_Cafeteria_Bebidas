using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySistema_Cafeteria_Bebidas
{
    internal class BebidaFria:Bebidas
    {
        //atributo
        private int Cantidad_Hielo;

        //propiedades
        public int CantidadHielo
        {
            get { return Cantidad_Hielo; }
            set
            {
                if (value > 0)
                {
                    Cantidad_Hielo = value;
                }
            }
        }

        // constructor
        public BebidaFria(string _nombreBebida, string _tamaño, float _precio, int _cantidadHielo) : base(_nombreBebida, _tamaño, _precio)
        {
            CantidadHielo = _cantidadHielo;
        }

        // metodo
        public override string preparar()
        {
            return "Estamos preparando tu: " + nombre_Bebida + " Fria con una cantidad de " + CantidadHielo + " cubos de hielo, tamaño:" + tamaño + " con un costo de $" + precio + "\n";
        }
    }
}
