using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Taller_II_Final
{
    internal class Producto
    {
        public int Id { get; set; }
        public int precio { get; set; }
        public int stock { get; set; }

        public int cantidadACargar { get; set; }

        public Producto(int _id, int price, int _stock) { 
            Id = _id;
            precio = price;
            stock = _stock;
            cantidadACargar = 1;
        }

    public bool Cargado(int _id) 
        {
            if (_id == Id) { return true; }
            return false;
        }

        

    public bool HayStock()
        {
            if (cantidadACargar + 1 <= stock)
            {
                return true;
            }
            return false;
        }
        
        public void SumarACantidad()
        {

                cantidadACargar += 1;
                
            
            
        }

    }
}
