using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Noto_borrador1
{
    public partial class Totito_Plyr1vsCPU : Form
    {

        public enum Player
        {
            X, O
        }
        Player currentPlayer; 
        List<Button> buttons; 
        Random rand = new Random();
        int playerWins = 0; 
        int computerWins = 0;

        string jugadorX = "";
        int C = 0;
        int C2 = 0;

        bool para = false;

        public Totito_Plyr1vsCPU()
        {
            InitializeComponent();
            resetGame();
        }

        private void playerClick(object sender, EventArgs e)
        {

            if (txt_u.Text == "")
            {
                MessageBox.Show("El nombre del jugador no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (C < 1)
                {
                    jugadorX = txt_u.Text;

                    lbl_U.Text = txt_u.Text;

                    groupBox2.Text = "Marcador";

                    btn_L.Visible = true;
                    btn_R.Visible = true;
                    lbl_P_U.Visible = true;
                    lbl_P_CPU.Visible = true;

                    btn_E.Visible = false;
                    txt_u.Visible = false;

                    MessageBox.Show("Empieza " + jugadorX, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    C++;
                }

                if (C2 < 1)
                {
                    var button = (Button)sender;
                    currentPlayer = Player.X;
                    button.Text = currentPlayer.ToString();
                    button.Enabled = false;
                    buttons.Remove(button);
                    AImoves.Stop();
                    Check();

                    if (para == false)
                    {
                        C2++;
                        AImoves.Start();
                    }
                }
            }
        }

        private void AImove(object sender, EventArgs e)
        {
            if (buttons.Count > 0)
            {
                int index = rand.Next(buttons.Count); 
                buttons[index].Enabled = false; 
                currentPlayer = Player.O; 
                buttons[index].Text = currentPlayer.ToString(); 
                buttons.RemoveAt(index);
                C2 = 0;
                Check(); 
                AImoves.Stop(); 
            }
        }

        private void loadbuttons()
        {
            
            buttons = new List<Button> { a1, b1, c1, a2, b2, c2, a3, c3, b3 };
        }
        private void resetGame()
        {
            a1.Text = "";
            a1.Enabled = true;
            a2.Text = "";
            a2.Enabled = true;
            a3.Text = "";
            a3.Enabled = true;
            b1.Text = "";
            b1.Enabled = true;
            b2.Text = "";
            b2.Enabled = true;
            b3.Text = "";
            b3.Enabled = true;
            c1.Text = "";
            c1.Enabled = true;
            c2.Text = "";
            c2.Enabled = true;
            c3.Text = "";
            c3.Enabled = true;
            C2 = 0;

            loadbuttons();
        }
        private void Check()
        {
            AImoves.Stop();

            if (a1.Text == "X" && b1.Text == "X" && c1.Text == "X"
               || a2.Text == "X" && b2.Text == "X" && c2.Text == "X"
               || a3.Text == "X" && c3.Text == "X" && b3.Text == "X"
               || a1.Text == "X" && a2.Text == "X" && a3.Text == "X"
               || b1.Text == "X" && b2.Text == "X" && b3.Text == "X"
               || c1.Text == "X" && c2.Text == "X" && c3.Text == "X"
               || a1.Text == "X" && b2.Text == "X" && c3.Text == "X"
               || c1.Text == "X" && b2.Text == "X" && a3.Text == "X")
            {

                AImoves.Stop();
                para = true;
                AImoves.Stop();
                MessageBox.Show("Gana " +jugadorX, "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information);
                playerWins++;
                lbl_P_U.Text = playerWins.ToString(); 
                resetGame(); 
            }
            else if (a1.Text == "O" && b1.Text == "O" && c1.Text == "O"
            || a2.Text == "O" && b2.Text == "O" && c2.Text == "O"
            || a3.Text == "O" && c3.Text == "O" && b3.Text == "O"
            || a1.Text == "O" && a2.Text == "O" && a3.Text == "O"
            || b1.Text == "O" && b2.Text == "O" && b3.Text == "O"
            || c1.Text == "O" && c2.Text == "O" && c3.Text == "O"
            || a1.Text == "O" && b2.Text == "O" && c3.Text == "O"
            || c1.Text == "O" && b2.Text == "O" && a3.Text == "O")
            {

                AImoves.Stop();
                para = true;
                AImoves.Stop();
                MessageBox.Show("Gana la CPU", "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information);
                computerWins++;
                lbl_P_CPU.Text = computerWins.ToString();
                resetGame(); 
            }
            else if(a1.Text!=""&& a2.Text != "" && a3.Text != "" && b1.Text != "" && b2.Text != "" && b3.Text != "" && c1.Text != "" && c2.Text != "" && c3.Text != "")
            {
                AImoves.Stop();
                para = true;
                AImoves.Stop();
                MessageBox.Show("Empate", "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information);
                resetGame();
            }
            else
            {
                para = false;
            }

        }

        private void button11_Click(object sender, EventArgs e)
        {
            OnOff(false);
            Ingresar();
        }

        private void OnOff(bool onoff)
        {
            a1.Enabled = onoff;
            b1.Enabled = onoff;
            c1.Enabled = onoff;
            a2.Enabled = onoff;
            b2.Enabled = onoff;
            c2.Enabled = onoff;
            a3.Enabled = onoff;
            b3.Enabled = onoff;
            c3.Enabled = onoff;
        }

        private void Ingresar()
        {
            if (txt_u.Text == "")
            {
                MessageBox.Show("El nombre del jugador no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                jugadorX = txt_u.Text;
                C++;
                PlayGame();
            }
        }

        private void PlayGame()
        {
            lbl_U.Text = txt_u.Text;

            lbl_P_U.Visible = true;
            lbl_P_CPU.Visible = true;

            groupBox2.Text = "Marcador";

            btn_L.Visible = true;
            btn_R.Visible = true;

            btn_E.Visible = false;
            txt_u.Visible = false;

            MessageBox.Show("Empieza " + jugadorX, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

            OnOff(true);
        }

        private void btn_L_Click(object sender, EventArgs e)
        {
            resetGame();
        }

        private void btn_R_Click(object sender, EventArgs e)
        {
            resetGame();

            btn_L.Visible = false;
            btn_R.Visible = false;
            lbl_P_CPU.Visible = false;
            lbl_P_U.Visible = false;

            btn_E.Visible = true;
            txt_u.Visible = true;

            jugadorX = "";
            playerWins = 0;
            computerWins = 0;
            C = 0;

            lbl_P_U.Text = 0.ToString();
            lbl_P_CPU.Text = 0.ToString();

            lbl_U.Text = "JUGADOR UNO";

            groupBox2.Text = "¡JUEGA CONTRA LA MAQUINA!";

        }

        private void btn1Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn4Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]

        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wPAram, int lParam);

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SUTODI principal = new SUTODI();
            principal.Show();
            this.Hide();
        }

        private void btn1Calculadora_Click(object sender, EventArgs e)
        {
            Calculadora principal = new Calculadora();
            principal.Show();
            this.Hide();
        }

        private void btn2ToDoList_Click(object sender, EventArgs e)
        {
            To_Do_List principal = new To_Do_List();
            principal.Show();
            this.Hide();
        }

        private void buttont_Click(object sender, EventArgs e)
        {
            Tabla_Periodica principal = new Tabla_Periodica();
            principal.Show();
            this.Hide();
        }

        private void btn4Totito_Click(object sender, EventArgs e)
        {
            Editor_De_Texto principal = new Editor_De_Texto();
            principal.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Totito principal = new Totito();
            principal.Show();
            this.Hide();
        }

        private void Totito_Plyr1vsCPU_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Totito principal = new Totito();
            principal.Show();
            this.Hide();
        }
    }
}
