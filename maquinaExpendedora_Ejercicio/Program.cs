using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maquinaExpendedora_Ejercicio
{
    /// <summary> Clase principal del programa.
    /// En esta contiene la entrada o punto de entrada (Main) desde donde se inicia la aplicación.
    internal static class Program
    {
        /// <summary>
        /// Metodo principal (punto de entrada) de la aplicación de windows forms.
        /// </summary>
        /// <remarks> 
        /// Este metodo configura el entorno visual y lanza el formulario principal de la aplicación.
        /// 
        /// El atributo <see cref="STAThreadAttribute"/> nos indica que la aplicacion usa el modelo de subprocesos STA (Single Thread Apartment)
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();//Encargada de habilitar estilos visuales modernos para los controles de la aplicacion.
            Application.SetCompatibleTextRenderingDefault(false);// utilizado para establecer el motor de renderizado de texto predeterminado para los controles de la aplicacion.
            Application.Run(new Form1());// Se encarga de iniciar la ejecucion de la aplicacion y abrir el formulario principal (Form1).
        }
    }
}
