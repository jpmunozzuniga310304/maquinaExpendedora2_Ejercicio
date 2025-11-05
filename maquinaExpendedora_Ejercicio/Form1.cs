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
    /// Clase principal del formulario de la máquina expendedora.
    /// Controla la interfaz de usuario, la visualización de productos y las acciones de compra.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Instancia de la clase Operaciones que maneja la lógica de compra y generación de reportes.
        /// </summary>
       
        Operaciones op = new Operaciones(); // instancia de la clase operaciones

        /// <summary>
        /// Constructor de la clase Form1.
        /// Inicializa los componentes del formulario.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento que se ejecuta al cargar el formulario.
        /// Carga las imágenes de los productos en los botones correspondientes y ajusta su tamaño de visualización.
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Se cargan imágenes en los botones de los productos y se ajusta su tamaño

            // Producto 1
            Image imagen1 = Image.FromFile(@"Imagenes\galletas_de_mantequilla_con_chocolate_55286_orig.jpg");
            bproducto1.Image = imagen1;
            bproducto1.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 2
            Image imagen2 = Image.FromFile(@"Imagenes\Imagen2.jpg");
            bproducto2.Image = imagen2;
            bproducto2.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 3
            Image imagen3 = Image.FromFile(@"Imagenes\Imagen3.jpg");
            bproducto3.Image = imagen3;
            bproducto3.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 4
            Image imagen4 = Image.FromFile(@"Imagenes\Imagen4.png");
            bproducto4.Image = imagen4;
            bproducto4.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 5
            Image imagen5 = Image.FromFile(@"Imagenes\Imagen5.jpg");
            bproducto5.Image = imagen5;
            bproducto5.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 6
            Image imagen6 = Image.FromFile(@"Imagenes\Imagen6.jpg");
            bproducto6.Image = imagen6;
            bproducto6.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 7
            Image imagen7 = Image.FromFile(@"Imagenes\Imagen7.jpg");
            bproducto7.Image = imagen7;
            bproducto7.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 8
            Image imagen8 = Image.FromFile(@"Imagenes\Imagen8.jpg");
            bproducto8.Image = imagen8;
            bproducto8.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 9
            Image imagen9 = Image.FromFile(@"Imagenes\Imagen9.jpg");
            bproducto9.Image = imagen9;
            bproducto9.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 10
            Image imagen10 = Image.FromFile(@"Imagenes\Imagen11.jpg");
            bproducto10.Image = imagen10;
            bproducto10.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 11
            Image imagen11 = Image.FromFile(@"Imagenes\Imagen12.jpg");
            bproducto11.Image = imagen11;
            bproducto11.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 12
            Image imagen12 = Image.FromFile(@"Imagenes\Imagen13.jpg");
            bproducto12.Image = imagen12;
            bproducto12.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 13
            Image imagen13 = Image.FromFile(@"Imagenes\Imagen14.jpg");
            bproducto13.Image = imagen13;
            bproducto13.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 14
            Image imagen14 = Image.FromFile(@"Imagenes\Imagen15.jpg");
            bproducto14.Image = imagen14;
            bproducto14.BackgroundImageLayout = ImageLayout.Stretch;

            // Producto 15
            Image imagen15 = Image.FromFile(@"Imagenes\Imagen17.jpg");
            bproducto15.Image = imagen15;
            bproducto15.BackgroundImageLayout = ImageLayout.Zoom;

            // Producto 16
            Image imagen16 = Image.FromFile(@"Imagenes\Imagen16.jpg");
            bproducto16.Image = imagen16;
            bproducto16.BackgroundImageLayout = ImageLayout.Stretch;

        }

        /// <summary>
        /// Evento Click del botón para comprar un producto.
        /// Toma el código y el monto ingresados por el usuario y muestra el resultado de la compra en label1.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = Operaciones.comprarProducto(Tcodigo.Text, Tmonto.Text);
        }

        /// <summary>
        /// Evento Click del botón para mostrar el reporte de ventas.
        /// Obtiene el reporte desde la clase Operaciones y lo muestra en un MessageBox.
        /// </summary>
        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Operaciones.Reporte());
        }

        /// <summary>
        /// Evento Click del menú "Ingresar Productos".
        /// Abre la ventana de administración de productos como un diálogo modal.
        /// </summary>
        private void ingresarProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Administracion admin = new Administracion(); // instancia de la ventana administracion
            admin.ShowDialog();
        }
    }
}
