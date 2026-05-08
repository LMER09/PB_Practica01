using System.Drawing;
using System.Windows.Forms;
using PB_Practica01.Negocios;  
using PB_Practica01.Datos;     

namespace PB_Practica01.UI
{
    public partial class frmPrincipal : Form
    {

        private readonly EstudianteBLL _bll = new EstudianteBLL();

        public frmPrincipal()
        {
            InitializeComponent();
            CargarLista();
        }


        private void btnRegistrar_Click(object sender, EventArgs e)
        {

            var estudiante = new Estudiante
            {
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Matricula = txtMatricula.Text.Trim(),
                Carrera = txtCarrera.Text.Trim()
            };


            string resultado = _bll.Registrar(estudiante);


            if (resultado.StartsWith("OK"))
            {
                lblMensaje.ForeColor = Color.Green;
                LimpiarCampos();
                CargarLista();
            }
            else
            {
                lblMensaje.ForeColor = Color.Red;
            }
            lblMensaje.Text = resultado;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            CargarLista();
        }


        private void CargarLista()
        {
            dgvEstudiantes.DataSource = null;
            dgvEstudiantes.DataSource = _bll.ObtenerTodos();
        }


        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtMatricula.Clear();
            txtCarrera.Clear();
            txtNombre.Focus();
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}