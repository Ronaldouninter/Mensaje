
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mensaje.Interfaz;

namespace Mensaje.Clase
{
    public class Noti : INotificable
    {
        private string DireccionEmail;

        public Noti(string direccionEmail)
        {
            DireccionEmail = direccionEmail;
        }

        public void EnviarMensaje(string mensaje)
        {
            Console.WriteLine("[EMAIL] Para: " + DireccionEmail + " - Mensaje: " + mensaje);
        }

        public void Enviarconfirmacion(string mensaje)
        {
            Console.WriteLine("[EMAIL] Confirmación enviada a " + DireccionEmail);

        }

    }
}


