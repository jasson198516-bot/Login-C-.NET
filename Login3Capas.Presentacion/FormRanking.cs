using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using Login3Capas.Entidades;    
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login3Capas.Presentacion
{
    public partial class FormRanking : Form
    {
        public FormRanking(List<RankingEntry> top5 )
        {
            InitializeComponent();
            ConfigurarColumnas();
            CargarDatos(top5);
        }

        private void ConfigurarColumnas()
        {
            // Limpiar columnas existentes
            dgvRanking.Columns.Clear();

            // Crear las 4 columnas necesarias
            dgvRanking.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPuesto",
                HeaderText = "Puesto",
                Width = 60,
                ReadOnly = true
            });

            dgvRanking.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colUsuario",
                HeaderText = "Usuario",
                Width = 150,
                ReadOnly = true
            });

            dgvRanking.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPuntuacion",
                HeaderText = "Puntuacion",
                Width = 100,
                ReadOnly = true
            });

            dgvRanking.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colVelocidad",
                HeaderText = "Record Velocidad (km/h)",
                Width = 150,
                ReadOnly = true
            });

            dgvRanking.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFecha",
                HeaderText = "Fecha",
                Width = 140,
                ReadOnly = true
            });

            // Configuraciones del DataGridView
            dgvRanking.AllowUserToAddRows = false;
            dgvRanking.AllowUserToDeleteRows = false;
            dgvRanking.AllowUserToResizeColumns = false;
            dgvRanking.AllowUserToResizeRows = false;
            dgvRanking.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRanking.ReadOnly = true;
            dgvRanking.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void CargarDatos(List<RankingEntry> top5)
        {
            dgvRanking.Rows.Clear();

            if (top5 == null || top5.Count == 0)
            {
                for (int i = 1; i <= 5; i++)
                {
                    dgvRanking.Rows.Add(i, "sin datos", 0, 0, "---");
                }
                return;
            }

            int posicion = 1;
            foreach (var registro in top5)
            {
                dgvRanking.Rows.Add(
                    posicion,
                    registro.UsuarioName,
                    registro.Puntaje,
                    registro.VelocidadMaxima, 
                    registro.Fecha != DateTime.MinValue ? registro.Fecha.ToString("dd/MM/yyyy HH:mm:ss") : "---"
                );
                posicion++;
            }
            while ( posicion <= 5 )
            {
                dgvRanking.Rows.Add(posicion, "---", 0, 0, "---");
                posicion++;
            }

            if (dgvRanking.Rows.Count > 0)
            {
                dgvRanking.Rows[0].DefaultCellStyle.BackColor = Color.Gold;
                dgvRanking.Rows[0].DefaultCellStyle.Font = new Font(dgvRanking.Font, FontStyle.Bold);
            }

            if (dgvRanking.Rows.Count > 1)
            {
                dgvRanking.Rows[1].DefaultCellStyle.BackColor = Color.Silver;
            }

            if (dgvRanking.Rows.Count > 2)
            {
                dgvRanking.Rows[2].DefaultCellStyle.BackColor = Color.FromArgb(205, 127, 50);
            }
        }

        private void FormRanking_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvRanking_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
