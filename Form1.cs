using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CasoDesarrollo5
{
    public partial class frmCredito : Form
    {
        static int[] letras = { 3, 6, 9, 12 };
        static string[] productos = { "Lavadora", "Refrigeradora", "Licuadora",
                                  "Extractora", "Radiograbadora", "DVD", "BluRay" };

       
        ArrayList aProductos = new ArrayList(productos);
        ArrayList aLetras = new ArrayList(letras);

        double tSubtotal = 0;
        public frmCredito()
        {
            InitializeComponent();
        }

        private void frmCredito_Load(object sender, EventArgs e)
        {
            cboLetras.DataSource = aLetras;
            cboProducto.DataSource = aProductos;
            mostrarFecha();
            mostrarHora();
        }
        void mostrarFecha()
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }

        void mostrarHora()
        {
            lblHora.Text = DateTime.Now.ToShortTimeString();
        }

        private void btnAdquirir_Click(object sender, EventArgs e)
        {
            // Objeto de la clase Crédito
            Credito objCr = new Credito();

            // Datos del cliente
            objCr.cliente = txtCliente.Text;
            objCr.ruc = txtRuc.Text;
            DateTime ahora = DateTime.Now;
            objCr.fecha = ahora.Date;
            objCr.hora = ahora;

            // Datos del producto
            objCr.producto = cboProducto.Text;
            objCr.cantidad = int.Parse(txtCantidad.Text);

            // Imprimiendo en la lista
            ListViewItem fila = new ListViewItem(objCr.getX().ToString());
            fila.SubItems.Add(objCr.producto);
            fila.SubItems.Add(objCr.cantidad.ToString());
            fila.SubItems.Add(objCr.asignaPrecio().ToString("C"));
            fila.SubItems.Add(objCr.calculaSubtotal().ToString());
            lvDetalle.Items.Add(fila);

            tSubtotal += objCr.calculaSubtotal();
            lblMonto.Text = tSubtotal.ToString("0.00");
        }

        void montoLetras(int le)
        {
            if (tSubtotal <= 0)
            {
                MessageBox.Show("No hay monto para calcular.");
                return;
            }

            double montoMensual = tSubtotal / le;

            lvResumen.Items.Clear();

            for (int i = 1; i <= le; i++)
            {
                ListViewItem fila = new ListViewItem(i.ToString());
                fila.SubItems.Add(montoMensual.ToString("C"));
                lvResumen.Items.Add(fila);
            }
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            if (cboLetras.SelectedItem == null)
            {
                MessageBox.Show("Seleccione la cantidad de letras");
                return;
            }

            int letras = (int)cboLetras.SelectedItem;
            montoLetras(letras);
        }
    }
}