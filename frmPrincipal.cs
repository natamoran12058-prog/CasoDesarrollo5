using System;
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
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnCredito_Click(object sender, EventArgs e)
        {
            frmCredito frmC = new frmCredito();
            frmC.Show();
        }

        private void btnContado_Click(object sender, EventArgs e)
        {
            frmContacto frmC = new frmContacto();
            frmC.Show();
        }
    }
}
