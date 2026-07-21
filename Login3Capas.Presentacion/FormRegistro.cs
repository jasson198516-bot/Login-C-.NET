using Login3Capas.Negocio;
using System;
using System.Windows.Forms;

namespace Login3Capas.Presentacion
{
    public partial class FormRegistro : Form
    {
        private readonly UsuarioService _servicio;

        public FormRegistro(UsuarioService servicio)
        {
            InitializeComponent();
            _servicio = servicio;

            txtClave.PasswordChar = '*';
            txtRepetir.PasswordChar = '*';
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;
            string repetir = txtRepetir.Text;

            if (clave != repetir)
            {
                MessageBox.Show("Las claves no coinciden", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (ok, mensaje) = _servicio.RegistrarUsuario(usuario, clave);

            MessageBox.Show(mensaje, ok ? "Registrado" : "Error", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok)
            {
                //this.Hide();
                //var login = new Form1(_servicio);
                //login.ShowDialog();
                this.Close();
            }
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.PasswordChar = chkMostrarClave.Checked ? '\0' : '*';
            txtRepetir.PasswordChar = chkMostrarClave.Checked ? '\0' : '*';
        }
        private void lblirLogin_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lblirLogin_MouseEnter(object sender, EventArgs e)
        {
            lblirLogin.ForeColor = System.Drawing.Color.DarkBlue;
            lblirLogin.Cursor = Cursors.Hand;
        }
        private void lblirLogin_Enter(object sender, EventArgs e)
        {
            lblirLogin.ForeColor = System.Drawing.Color.Blue;
            lblirLogin.Cursor = Cursors.Default;
        }
        private void FormRegistro_Load(object sender, EventArgs e)
        {

        }
    }
}