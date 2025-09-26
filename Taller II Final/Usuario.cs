using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller_II_Final
{
    public class Usuario
    {
        public int id { get; set; }
        public string nomYApe { get; set; }
        public string email { get; set; }
        public string usuario { get; set; }
        public string contraseña { get; set; }
        public int tipodeUsuarioID  { get; set; }
        public Usuario(int identity, string nameAndsurname, string e_mail, string user, string password, int userTypeID)
        {
            id=identity;
            nomYApe=nameAndsurname;
           email=e_mail;
            usuario=user;
            contraseña = password;
            tipodeUsuarioID = userTypeID;
        }
        public Usuario()
        {
        }
    }



}
