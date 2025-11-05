using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace maquinaExpendedora_Ejercicio
{
    /// <summary>
    /// Clase del formulario de Administración de la máquina expendedora.
    /// Permite consultar reportes de ventas y buscar productos por código o nombre.
    /// </summary>
    public partial class Administracion : Form
    {
        /// <summary>
        /// Constructor de la clase Administracion.
        /// Inicializa los componentes del formulario.
        /// </summary>
        public Administracion()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento Click del botón de "Reporte".
        /// Muestra un MessageBox con el reporte completo obtenido desde la clase Operaciones.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Operaciones.Reporte());
        }

        /// <summary>
        /// Evento Click del botón "Agregar".
        /// Busca un producto según el código o nombre ingresado en Tproducto
        /// y muestra la cantidad disponible en la etiqueta lcantidad.
        /// </summary>
        private void Agregar_Click(object sender, EventArgs e)
        {
            lcantidad.Text = Operaciones.buscarProducto(Tproducto.Text);
        }


    }
}
