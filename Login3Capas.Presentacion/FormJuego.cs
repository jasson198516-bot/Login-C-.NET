using Login3Capas.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login3Capas.Presentacion
{    
    public partial class FormJuego : Form
    {
        int velocidad = 0;
        int puntuacion = 0;

        int velocidadMaxima = 0;

        Random random = new Random();
        List<int> carrilesOcupados = new List<int>();

        Panel[] panelesPista;
        PictureBox[] carrosEnemigos;     

        private readonly UsuarioService _servicio;
        private readonly string _usuario;
        private bool juegoTerminado = false;      

        public FormJuego(UsuarioService servicio, string usuario)
        {
            _servicio = servicio;
            _usuario = usuario;
            this.DoubleBuffered = true;
            this.KeyPreview = true;
            InitializeComponent();
            InicializarJuego();
        }
        
        private void InicializarJuego()
        {
            juegoTerminado = false;           
            carrilesOcupados.Clear();

            lblFinJuego.Visible = false;
            btnRepetir.Visible = false;

            panelesPista = new Panel[] { panel1, panel2, panel7, panel10, panel8, panel11, panel9, panel12 };           
            carrosEnemigos = new PictureBox[] { carroAzulFuerte, carroAmarillo, carroAzulBajo };

            player.Location = new Point(219, 550);

            velocidad = 4;
            velocidadMaxima = 0;
            puntuacion = 0;
            lblPuntuacion.Text = "Puntuación: 0";
            lblVelocidad.Text = $"Velocidad: {ConvertirAKmh(velocidad)} km/h";

            int alturaPanel = 100;
            int espacioEntreLineas = 100;
            int pasoTotal = alturaPanel + espacioEntreLineas;

            //int contadorIzquierdo = 0;
            //int contadorDerecho = 0;

            int numParejas = panelesPista.Length / 2;

            for(int i = 0; i < numParejas; i++)
            {
                int posicionY = (-alturaPanel) - (i * pasoTotal);

                panelesPista[i * 2].Top = posicionY;
                panelesPista[i * 2].Height = alturaPanel;

                panelesPista[i * 2 + 1].Top = posicionY;
                panelesPista[i * 2 + 1].Height = alturaPanel;

            }
            foreach(PictureBox carro in carrosEnemigos)
            {
                MoverCarroEnemigoAlInicio(carro);
                carro.Visible = true;
            }
            timerPista.Start();
            timerCarro.Start();
        }        
        private void FormJuego_KeyDown(object sender, KeyEventArgs e)
        {
            if (juegoTerminado) return; // Evita que se mueva el jugador

            if (e.KeyCode == Keys.Left)
            {
                timerJugadorIzquierda.Start();
            }
            if(e.KeyCode == Keys.Right)
            {
                timerJugadorDerecha.Start();
            }

        }
        private void FormJuego_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Left)
            {
                timerJugadorIzquierda.Stop();
            }
            if( e.KeyCode == Keys.Right)
            {
                timerJugadorDerecha.Stop();
            }

        }
        private void timerPista_Tick(object sender, EventArgs e)
        {
            if (juegoTerminado)  return;

            int espacioTotalPatron = 200;

            foreach (Panel p in panelesPista)
            {
                p.Top += velocidad;

                if(p.Top >= this.Height)
                {
                    int numLineasPorColumna = 4;                    
                    int distanciaRetroceso = numLineasPorColumna * espacioTotalPatron;
                   
                    p.Top -= distanciaRetroceso;
                    
                }
            }
        }
        private void timerJugadorIzquierda_Tick(object sender, EventArgs e)
        {
            if(player.Left > 50)
            {
                player.Left -= 5;
            }

        }
        private void timerJugadorDerecha_Tick(object sender, EventArgs e)
        {
            if(player.Right < 450)
            {
                player.Left += 5;
            }
        }
        private void btnRepetir_Click(object sender, EventArgs e)
        {
            InicializarJuego();

        }
        private int ConvertirAKmh(int velocidadInterna)
        {
            return velocidadInterna * 15; // factor ajustable a tu gusto
        }
        private void timerCarro_Tick(object sender, EventArgs e)
        {
            if (juegoTerminado) return;

            foreach (PictureBox currentCar in carrosEnemigos)
            {
                currentCar.Top += velocidad;

                if(currentCar.Top >= this.Height)
                {
                    puntuacion++;
                    lblPuntuacion.Text = "Puntuación: " + puntuacion;

                    MoverCarroEnemigoAlInicio(currentCar);

                    int carrilAnterior = Array.IndexOf(new[] {85, 219,353}, currentCar.Left);
                    if(carrilAnterior >= 0)
                        carrilesOcupados.Remove(carrilAnterior);

                    MoverCarroEnemigoAlInicio(currentCar);

                    if (puntuacion > 0 && puntuacion % 5 == 0)
                    {
                        velocidad = 4 + (puntuacion / 5); // sube 1 punto de velocidad cada 5 aciertos
                        if (velocidad > 25) velocidad = 25; // techo razonable para que siga siendo jugable
                    }

                    if(velocidad > velocidadMaxima)                    
                        velocidadMaxima = velocidad;
                    

                    lblVelocidad.Text = $"Velocidad: {ConvertirAKmh(velocidad)} km/h";
                }
                
                chequearColision(currentCar);
            }
        }
        private void chequearColision(PictureBox currentCar)
        {
            int margen = 10;

            Rectangle jugadorHitbox = new Rectangle(
                player.Left + margen,
                player.Top + margen,
                player.Width - (2 * margen),
                player.Height - (2 * margen)
            );

            Rectangle enemigoHitbox = new Rectangle(
                currentCar.Left + margen,
                currentCar.Top + margen,
                currentCar.Width - (2 * margen),
                currentCar.Height - (2 * margen)
            );

            if (jugadorHitbox.IntersectsWith(enemigoHitbox))
            {
                FinDelJuego();
            }
        }        
        private void MoverCarroEnemigoAlInicio(PictureBox carro)
        {            
            int carrilIzquierdo = 85;
            int carrilCentral = 219;
            int carrilDerecho = 353;

            int[] posicionesX = { carrilIzquierdo, carrilCentral, carrilDerecho };

            int indiceCarril;
            int intentos = 0;

            do
            {
                indiceCarril = random.Next(posicionesX.Length);
                intentos++;
            } while (carrilesOcupados.Contains(indiceCarril) && intentos < 10 && carrilesOcupados.Count < 3);

            carrilesOcupados.Add(indiceCarril);
            carro.Left = posicionesX[indiceCarril];
            carro.Top = random.Next(-2000, -600);
        }
        private void FinDelJuego()
        {
            if (juegoTerminado) return; // Evita que se ejecute varias veces)
            juegoTerminado = true;

            timerPista.Stop();
            timerJugadorDerecha.Stop();
            timerJugadorIzquierda.Stop();
            timerCarro.Stop();

            try { 
                _servicio.RegistrarPartida(_usuario, puntuacion, ConvertirAKmh(velocidadMaxima));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\nDetalle: " + ex.InnerException?.Message,
                    "Error al Guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            bool esRecord = _servicio.GuardarPuntajeSiEsMejor(_usuario, puntuacion);

            lblFinJuego.Text = esRecord
                ? $"Nuevo récord: {puntuacion} pts"
                : $"Fin del juego: {puntuacion} pts";

            lblFinJuego.Visible = true;
            btnRepetir.Visible = true;

            MostrarRanking();
        }

        private void MostrarRanking()
        {
            var top5 = _servicio.ObtenerTop5();
            var frm = new FormRanking(top5);
            frm.ShowDialog();
        }
        private void lblFinJuego_Click(object sender, EventArgs e)
        {
        }
        private void carroAmarillo_Click(object sender, EventArgs e)
        {
        }
        private void carroAzulFuerte_Click(object sender, EventArgs e)
        {
        }
        private void carroAzulBajo_Click(object sender, EventArgs e)
        {
        }
        private void player_Click(object sender, EventArgs e)
        {
        }
        private void FormJuego_Load(object sender, EventArgs e)
        {
            this.Focus();   
        }
    }
}
