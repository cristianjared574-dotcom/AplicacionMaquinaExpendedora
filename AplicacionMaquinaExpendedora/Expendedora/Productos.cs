using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maquina_expendedora.Expendedora
{
    //Definir clase
    public class Productos
    {
        //definir atributos
        protected string NombreProducto;
        protected float Precio;
        protected int existencia;

        //definir constructor
        public Productos(string _nombre, float _precio, int _existencia)
        {
            this.NombreProducto = _nombre;
            this.Precio = _precio;
            this.existencia = _existencia;
        }

        //propiedades para acceder a los atributos
        public string nombre_producto
        {
            get { return NombreProducto; }
            set { NombreProducto = value; }
        }
        public float precio
        {
            get { return Precio; }
            set
            {
                if (value > 0)
                {
                    Precio = value;
                }
            }
        }
        public int Existencia   
        {
            get { return existencia; }
            set
            {
                if (value > 0)
                {
                    existencia = value;
                }
                else
                {
                    Console.WriteLine("No hay existencia del producto");
                }
            }
        }

        //Metodo para mostrar producto
        public string Mostrar_Producto()
        {
            string Mostrar;
            //return Mostrar=$"{NombreProducto,-20} Precio: ${Precio,-10} Existencia: {existencia}";
            return Mostrar= $"{NombreProducto}  Precio: $ {Precio}      Existencia: {existencia}";
        }

        //Metodo para vender producto
        public string comprar_producto(int cantidad)
        {
            string mensaje; 
            if (cantidad <= existencia)
            {
                
                existencia = existencia - cantidad;
                 mensaje = $"Cantidad comprada: {cantidad} de {NombreProducto}.";
            }
            else
            {
                mensaje = "No hay suficiente existencia para completar la compra.";
            }
            return mensaje;
        }
        //Metodo para abastecer producto
        public string Abastecer_producto(int cantidad)
        {
            existencia = existencia + cantidad;
            string mensaje = $"Se han abastecido {cantidad} unidades de {NombreProducto}. Existencia actual: {existencia}";
            return mensaje;
        }

    }
}
