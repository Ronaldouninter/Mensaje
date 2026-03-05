using Mensaje.Interfaz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mensaje.Clase
{
    public class sms
    {
        private string NumeroTelefono;

        public sms (string numeroTelefono)
        {
            NumeroTelefono = numeroTelefono;
        }


        public void EnviarMensaje(string mensaje)
        {
            Console.WriteLine("[SMS] Para: " + NumeroTelefono + " - Mensaje: " + mensaje);
        }
        public void Enviarconfirmacion(string mensaje)
        {
            Console.WriteLine("[SMS] Confirmación enviada a " + NumeroTelefono);
        }
    }
}
