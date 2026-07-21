using Login3Capas.Negocio;
using System;
using System.Windows.Forms;

namespace Login3Capas.Presentacion
{
    public partial class Form1 : Form
    {
        private readonly UsuarioService _servicio;        
        public Form1(UsuarioService servicio)
        {
            
            InitializeComponent();

            _servicio = servicio;           
            txtClave.PasswordChar = '*';
            btnEliminarCuenta.Visible = false;


        }
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            var (ok, mensaje) = _servicio.IniciarSesion(usuario, clave);

            if (ok)
            {
                MessageBox.Show($"¡Bienvenido, {usuario}!", "Acceso exitoso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnEliminarCuenta.Visible = true;
                btnEliminarCuenta.Tag = usuario;

                this.Hide();

                FormJuego juego = new FormJuego(_servicio, usuario);
                juego.ShowDialog();                

                txtUsuario.Clear();
                txtClave.Clear();
                this.Show();
            }
            else
            {
                MessageBox.Show(mensaje, "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }       
        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            txtClave.PasswordChar = chkMostrarClave.Checked ? '\0' : '*';
        }
        private void btnEliminarCuenta_Click(object sender, EventArgs e)
        {
            string usuario = btnEliminarCuenta.Tag.ToString();
            var resp = MessageBox.Show($"Seguro de ELIMINAR tu cuenta ({usuario})?",
                "Confirmar eliminacion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                var (ok, mensaje) = _servicio.EliminarUsuario(usuario);

                MessageBox.Show(mensaje, ok ? "Éxito" : "Error", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (ok)
                {
                    btnEliminarCuenta.Visible = false;
                    txtUsuario.Clear();
                    txtClave.Clear();
                    txtUsuario.Focus();
                }
            }
        }
        private void lblRegistrarse_Click(object sender, EventArgs e)
        {
            this.Hide();
            var reg = new FormRegistro(_servicio);
            reg.ShowDialog();
            this.Show();
        }
        private void lblRegistrarse_MouseEnter(object sender, EventArgs e)
        {
            lblRegistrarse.ForeColor = System.Drawing.Color.DarkBlue;
            lblRegistrarse.Cursor = Cursors.Hand;
        }
        private void lblRegistrarse_MouseLeave(object sender, EventArgs e)
        {
            lblRegistrarse.ForeColor = System.Drawing.Color.Blue;
            lblRegistrarse.Cursor = Cursors.Default;
        }
        private void btnAbrirRegistro_Click(object sender, EventArgs e)
        {           
        }         

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
