using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mensaje.Interfaz
{
    public interface INotificable
    {
        void EnviarMensaje(string mensaje);
        void Enviarconfirmacion(string mensaje);
    }
}
