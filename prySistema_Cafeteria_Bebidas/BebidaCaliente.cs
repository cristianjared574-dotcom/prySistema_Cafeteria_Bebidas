using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prySistema_Cafeteria_Bebidas
{
    internal class BebidaCaliente:Bebidas
    {
        // atributo
        private float Temperatura_Bebida;

        // propiedades
        public float temperatura
        {
            get { return Temperatura_Bebida; }
            set
            {
                if (value > 45)
                {
                    Temperatura_Bebida = value;
                }
            }
        }
        // constructor
        public BebidaCaliente(string _nombre, string _tamaño, float _precio, float _temperatura) : base(_nombre, _tamaño, _precio)
        {
            Temperatura_Bebida = _temperatura;
        }
        // metodo 
        public override string preparar()
        {
            return "Estamos preparando tu bebida : " + nombre_Bebida + " Caliente a una temperatura de: " + Temperatura_Bebida + " grados, tamaño:" + tamaño + " con un costo de $" + precio;
        }

    }
    
}
