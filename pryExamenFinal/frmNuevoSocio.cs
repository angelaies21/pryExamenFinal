using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryExamenFinal
{
    public partial class frmNuevoSocio : Form
    {
        public frmNuevoSocio()
        {

            InitializeComponent();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDNI.Clear();
            txtDomicilio.Clear();
            txtDeuda.Clear();

            cmbBarrio.Text = "";
            cmbAct.Text = "";

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            clsSocio ad = new clsSocio();

            ad.Nombre = txtNombre.Text;
            ad.DNI = Convert.ToInt32(txtDNI.Text);
            ad.Domicilio = txtDomicilio.Text;
            ad.IdBarrio = Convert.ToInt32(cmbBarrio.SelectedValue);
            ad.IdActividad = Convert.ToInt32(cmbAct.SelectedValue);
            ad.Deuda = Convert.ToDecimal(txtDeuda.Text);

            ad.Guardar();

            MessageBox.Show("Datos agregados correctamente");

            txtNombre.Text = "";
            txtDNI.Text = "";
            txtDomicilio.Text = "";
            txtDeuda.Text = "";

            cmbBarrio.SelectedIndex = 0;
            cmbAct.SelectedIndex = 0;

        }

        private void frmNuevoSocio_Load(object sender, EventArgs e)
        {
            clsSocio ad = new clsSocio();

            ad.CargarBarrios(cmbBarrio);
            ad.CargarActividades(cmbAct);
        }

        

    }
    
}
