using Mensaje.Clase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mensaje.Interfaz
;

namespace Mensaje
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;

            do
            {
                Console.WriteLine("\n=== SISTEMA DE NOTIFICACIONES ===");
                Console.WriteLine("1. Enviar notificación mail");
                Console.WriteLine("2. Enviar notificación sms");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        Console.Write("Ingrese la dirección de email: ");
                        string direccion = Console.ReadLine();

                        Console.Write("Ingrese el mensaje: ");
                        string mensajeEmail = Console.ReadLine();

                        Noti correo = new Noti (direccion);

                        correo.EnviarMensaje(mensajeEmail);
                        correo.Enviarconfirmacion(mensajeEmail);

                        break;

                    case 2:

                        Console.Write("Ingrese el número de teléfono: ");
                        string numero = Console.ReadLine();

                        Console.Write("Ingrese el mensaje: ");
                        string mensajeSMS = Console.ReadLine();

                        sms mensajeTexto = new sms(numero);

                        mensajeTexto.EnviarMensaje(mensajeSMS);
                        mensajeTexto.Enviarconfirmacion(mensajeSMS);

                        break;

                    case 3:

                        Console.WriteLine("Gracias por usar el sistema.");
                        break;

                    default:

                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 3);
        }
    }
}

