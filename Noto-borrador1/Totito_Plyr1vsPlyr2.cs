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
    public partial class Totito_Plyr1vsPlyr2 : Form
    {

        string jugadorO = "";
        string jugadorX = "";
        bool cambio = true;
        int empate = 0;
        int ganadasX = 0;
        int ganadasO = 0;

        int C = 0;


        public Totito_Plyr1vsPlyr2()
        {
            InitializeComponent();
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
            if (txt_u.Text == "" && txt_d.Text == "")
            {
                MessageBox.Show("El nombre de los jugadores no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                if (txt_u.Text == "")
                {
                    MessageBox.Show("El nombre del jugador uno, no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (txt_u.Text == "")
                {
                    MessageBox.Show("El nombre del jugador dos, no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            if (txt_u.Text != "" && txt_d.Text != "")
            {
                if (rbt_U_X.Checked && rbt_D_O.Checked)
                {
                    jugadorX = txt_u.Text;
                    jugadorO = txt_d.Text;
                    rbt_U_O.Enabled = false;
                    rbt_D_X.Enabled = false;
                    C++;
                    PlayGame();
                }
                if (rbt_U_O.Checked && rbt_D_X.Checked)
                {
                    jugadorX = txt_d.Text;
                    jugadorO = txt_u.Text;
                    rbt_U_X.Enabled = false;
                    rbt_D_O.Enabled = false;
                    C++;
                    PlayGame();
                }
                if (rbt_U_X.Checked && rbt_D_X.Checked)
                {
                    MessageBox.Show("Solo un jugador puede seleccionar la X", "Vuelve a escoger la figura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (rbt_U_O.Checked && rbt_D_O.Checked)
                {
                    MessageBox.Show("Solo un jugador puede seleccionar la O", "Vuelve a escoger la figura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                if (rbt_U_X.Checked == false && rbt_U_O.Checked == false || rbt_D_X.Checked == false && rbt_D_O.Checked == false)
                {
                    MessageBox.Show("Cada uno de los jugadores debe seleccionar una figura", "Vuelvan a escoger la figura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void PlayGame()
        {
            lbl_U.Text = txt_u.Text;
            lbl_D.Text = txt_d.Text;

            groupBox1.Text = "Marcador";

            btn_L.Visible = true;
            btn_R.Visible = true;
            lbl_P_U.Visible = true;
            lbl_P_D.Visible = true;

            btn_E.Visible = false;
            txt_u.Visible = false;
            txt_d.Visible = false;

            MessageBox.Show("Empieza " + jugadorX, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

            OnOff(true);
        }

        private void Buttons_Click(object sender, EventArgs e)
        {
            if (txt_u.Text == "" && txt_d.Text == "")
            {
                MessageBox.Show("El nombre de los jugadores no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (txt_u.Text == "")
            {
                MessageBox.Show("El nombre del jugador uno, no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else if (txt_d.Text == "")
            {
                MessageBox.Show("El nombre del jugador dos, no debe estar vacio", "Nombre no valido", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {

                if (rbt_U_X.Checked && rbt_D_X.Checked)
                {
                    MessageBox.Show("Solo un jugador puede seleccionar la X", "Vuelve a escoger la figura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (rbt_U_O.Checked && rbt_D_O.Checked)
                {
                    MessageBox.Show("Solo un jugador puede seleccionar la O", "Vuelve a escoger la figura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (rbt_U_X.Checked == false && rbt_U_O.Checked == false || rbt_D_X.Checked == false && rbt_D_O.Checked == false)
                {
                    MessageBox.Show("Cada uno de los jugadores debe seleccionar una figura", "Vuelvan a escoger la figura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {

                    if (rbt_U_X.Checked && rbt_D_O.Checked)
                    {
                        if (C < 1)
                        {
                            jugadorX = txt_u.Text;
                            jugadorO = txt_d.Text;
                            rbt_U_O.Enabled = false;
                            rbt_D_X.Enabled = false;


                            lbl_U.Text = txt_u.Text;
                            lbl_D.Text = txt_d.Text;

                            groupBox1.Text = "Marcador";

                            btn_L.Visible = true;
                            btn_R.Visible = true;
                            lbl_P_U.Visible = true;
                            lbl_P_D.Visible = true;

                            btn_E.Visible = false;
                            txt_u.Visible = false;
                            txt_d.Visible = false;

                            MessageBox.Show("Empieza " + jugadorX, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            C++;
                        }

                        Button b = (Button)sender;
                        if (cambio)
                        {
                            b.Text = "X";
                        }
                        else
                        {
                            b.Text = "O";
                        }
                        cambio = !cambio;
                        b.Enabled = false;
                        Partida();

                    }
                    if (rbt_U_O.Checked && rbt_D_X.Checked)
                    {

                        if (C < 1)
                        {
                            jugadorX = txt_u.Text;
                            jugadorO = txt_d.Text;
                            rbt_U_O.Enabled = false;
                            rbt_D_X.Enabled = false;


                            lbl_U.Text = txt_u.Text;
                            lbl_D.Text = txt_d.Text;

                            groupBox1.Text = "Marcador";

                            btn_L.Visible = true;
                            btn_R.Visible = true;
                            lbl_P_U.Visible = true;
                            lbl_P_D.Visible = true;

                            btn_E.Visible = false;
                            txt_u.Visible = false;
                            txt_d.Visible = false;

                            MessageBox.Show("Empieza " + jugadorX, "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            C++;
                        }

                        jugadorX = txt_d.Text;
                        jugadorO = txt_u.Text;
                        rbt_U_X.Enabled = false;
                        rbt_D_O.Enabled = false;

                        Button b = (Button)sender;
                        if (cambio)
                        {
                            b.Text = "X";
                        }
                        else
                        {
                            b.Text = "O";
                        }
                        cambio = !cambio;
                        b.Enabled = false;
                        Partida();

                    }
                }

            }
        }

        private void Partida()
        {
            if ((a1.Text == a2.Text) & (a2.Text == a3.Text) && (!a1.Enabled))
            {
                Validacion(a1);
            }
            else if ((b1.Text == b2.Text) & (b2.Text == b3.Text) && (!b1.Enabled))
            {
                Validacion(b1);
            }
            else if ((c1.Text == c2.Text) & (c2.Text == c3.Text) && (!c1.Enabled))
            {
                Validacion(c1);
            }

            if ((a1.Text == b1.Text) & (b1.Text == c1.Text) && (!a1.Enabled))
            {
                Validacion(a1);
            }
            else if ((a2.Text == b2.Text) & (b2.Text == c2.Text) && (!a2.Enabled))
            {
                Validacion(a2);
            }
            else if ((a3.Text == b3.Text) & (b3.Text == c3.Text) && (!a3.Enabled))
            {
                Validacion(a3);
            }

            if ((a1.Text == b2.Text) & (b2.Text == c3.Text) && (!a1.Enabled))
            {
                Validacion(a1);
            }
            else if ((a3.Text == b2.Text) & (b2.Text == c1.Text) && (!a3.Enabled))
            {
                Validacion(a3);
            }

            empate++;
            if (empate == 9)
            {
                MessageBox.Show("Es un empate. ", "Empate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar();
                OnOff(true);
                empate = 0;
            }
        }

        private void Validacion(Button b)
        {
            empate = -1;

            if (b.Text == "X")
            {
                MessageBox.Show("Gana " + jugadorX, "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ganadasX++;
            }
            else if (b.Text == "O")
            {
                MessageBox.Show("Gana " + jugadorO, "Felicidades", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ganadasO++;
            }
            if (rbt_U_X.Checked && rbt_D_O.Checked)
            {
                lbl_P_U.Text = ganadasX.ToString();
                lbl_P_D.Text = ganadasO.ToString();
            }
            if (rbt_U_O.Checked && rbt_D_X.Checked)
            {
                lbl_P_D.Text = ganadasX.ToString();
                lbl_P_U.Text = ganadasO.ToString();
            }
            Limpiar();
            OnOff(true);
        }

        private void Limpiar()
        {
            a1.Text = "";
            a2.Text = "";
            a3.Text = "";
            b1.Text = "";
            b2.Text = "";
            b3.Text = "";
            c1.Text = "";
            c2.Text = "";
            c3.Text = "";
        }

        private void btn_L_Click(object sender, EventArgs e)
        {
            Limpiar();
            OnOff(true);
            empate = 0;
        }

        private void btn_R_Click(object sender, EventArgs e)
        {
            Limpiar();
            OnOff(false);
            btn_L.Visible = false;
            btn_R.Visible = false;
            lbl_P_D.Visible = false;
            lbl_P_U.Visible = false;

            btn_E.Visible = true;
            txt_u.Visible = true;
            txt_d.Visible = true;

            jugadorX = "";
            jugadorO = "";
            ganadasX = 0;
            ganadasO = 0;
            C = 0;
            cambio = true;

            lbl_P_U.Text = 0.ToString();
            lbl_P_D.Text = 0.ToString();

            lbl_U.Text = "JUGADOR UNO";
            lbl_D.Text = "JUGADOR DOS";

            rbt_U_O.Enabled = true;
            rbt_D_X.Enabled = true;
            rbt_U_X.Enabled = true;
            rbt_D_O.Enabled = true;

            rbt_U_X.Checked = false;
            rbt_U_O.Checked = false;
            rbt_D_X.Checked = false;
            rbt_D_O.Checked = false;

            groupBox1.Text = "¡JUEGA CONTRA UN AMIGO!";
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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

        private void button3_Click(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
        {
            Totito principal = new Totito();
            principal.Show();
            this.Hide();
        }

        private void Totito_Plyr1vsPlyr2_Load(object sender, EventArgs e)
        {

        }
    }
}
