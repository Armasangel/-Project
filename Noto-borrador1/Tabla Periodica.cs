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
using Microsoft.VisualBasic;

namespace Noto_borrador1
{
    public partial class Tabla_Periodica : Form
    {
        public Tabla_Periodica()
        {
            InitializeComponent();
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
        private void Tabla_Periodica_Load(object sender, EventArgs e)
        {

        }

        private void btn113_Nihonio_Click(object sender, EventArgs e)
        {
            Nihonio principal = new Nihonio();
            principal.Show();
        }

        private void btn114_Flerovio_Click(object sender, EventArgs e)
        {
            Flerovio principal = new Flerovio();
            principal.Show();
        }

        private void btn115_Moscovio_Click(object sender, EventArgs e)
        {
            Moscovio principal = new Moscovio();
            principal.Show();
        }

        private void btn116_Livermorio_Click(object sender, EventArgs e)
        {
            Livermorio principal = new Livermorio();
            principal.Show();
        }

        private void btn118_Oganeson_Click(object sender, EventArgs e)
        {
            Oganesón principal = new Oganesón();
            principal.Show();
        }

        private void btn1Cerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn4Minimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_MouseDown_1(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void btn1Calculadora_Click(object sender, EventArgs e)
        {
            Calculadora principal = new Calculadora();
            principal.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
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

        private void button4_Click(object sender, EventArgs e)
        {
            Editor_De_Texto principal = new Editor_De_Texto();
            principal.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SUTODI principal = new SUTODI();
            principal.Show();
            this.Hide();
        }

        private void btn1_Hidrogeno_Click(object sender, EventArgs e)
        {
            Hidrogeno principal = new Hidrogeno();
            principal.Show();
        }

        private void btn3_Litio_Click(object sender, EventArgs e)
        {
            Litio principal = new Litio();
            principal.Show();
        }

        private void btn11_Sodio_Click(object sender, EventArgs e)
        {
            Sodio principal = new Sodio();
            principal.Show();
        }

        private void btn19_Potasio_Click(object sender, EventArgs e)
        {
            Potasio principal = new Potasio();
            principal.Show();
        }

        private void btn37_Rubidio_Click(object sender, EventArgs e)
        {
            Rubidio principal = new Rubidio();
            principal.Show();
        }

        private void btn55_Cesio_Click(object sender, EventArgs e)
        {
            Cesio principal = new Cesio();
            principal.Show();
        }

        private void btn87_Francio_Click(object sender, EventArgs e)
        {
            Francio principal = new Francio();
            principal.Show();
        }

        private void btn3_Berilio_Click(object sender, EventArgs e)
        {
            Berilio principal = new Berilio();
            principal.Show();
        }

        private void btn12_Magnesio_Click(object sender, EventArgs e)
        {
            Magnesio principal = new Magnesio();
            principal.Show();
        }

        private void btn20_Calcio_Click(object sender, EventArgs e)
        {
            Calcio principal = new Calcio();
            principal.Show();
        }

        private void btn38_Estroncio_Click(object sender, EventArgs e)
        {
            Estroncio principal = new Estroncio();
            principal.Show();
        }

        private void btn56_Bario_Click(object sender, EventArgs e)
        {
            Bario principal = new Bario();
            principal.Show();
        }

        private void btn88_Radio_Click(object sender, EventArgs e)
        {
            Radio principal = new Radio();
            principal.Show();
        }

        private void btn21_Escandio_Click(object sender, EventArgs e)
        {
            Escandio principal = new Escandio();
            principal.Show();
        }

        private void btn39_Itrio_Click(object sender, EventArgs e)
        {
            Itrio principal = new Itrio();
            principal.Show();
        }

        private void btn57_Lantano_Click(object sender, EventArgs e)
        {
            Lantano principal = new Lantano();
            principal.Show();
        }

        private void btn89_Actinio_Click(object sender, EventArgs e)
        {
            Actinio principal = new Actinio();
            principal.Show();
        }

        private void btn22_Titanio_Click(object sender, EventArgs e)
        {
            Titanio principal = new Titanio();
            principal.Show();
        }

        private void btn40_Zirconio_Click(object sender, EventArgs e)
        {
            Zirconio principal = new Zirconio();
            principal.Show();
        }

        private void btn72_Hafnio_Click(object sender, EventArgs e)
        {
            Hafnio principal = new Hafnio();
            principal.Show();
        }

        private void btn104_Rutherfordio_Click(object sender, EventArgs e)
        {
            Rutherfordio principal = new Rutherfordio();
            principal.Show();
        }

        private void btn23_Vanadio_Click(object sender, EventArgs e)
        {
            Vanadio principal = new Vanadio();
            principal.Show();
        }

        private void btn41_Niobio_Click(object sender, EventArgs e)
        {
            Niobio principal = new Niobio();
            principal.Show();
        }

        private void btn73_Tantalio_Click(object sender, EventArgs e)
        {
            Tantalio principal = new Tantalio();
            principal.Show();
        }

        private void btn105_Dubnio_Click(object sender, EventArgs e)
        {
            Dubnio principal = new Dubnio();
            principal.Show();
        }

        private void btn24_Cromo_Click(object sender, EventArgs e)
        {
            Cromo principal = new Cromo();
            principal.Show();
        }

        private void btn42_Molibdeno_Click(object sender, EventArgs e)
        {
            Molibdeno principal = new Molibdeno();
            principal.Show();
        }

        private void btn74_Wolframio_Click(object sender, EventArgs e)
        {
            Wolframio principal = new Wolframio();
            principal.Show();
        }

        private void btn106_Seaborgio_Click(object sender, EventArgs e)
        {
            Seaborgio principal = new Seaborgio();
            principal.Show();
        }

        private void btn25_Manganeso_Click(object sender, EventArgs e)
        {
            Manganeso principal = new Manganeso();
            principal.Show();
        }

        private void btn43_Tecnecio_Click(object sender, EventArgs e)
        {
            Tecnecio principal = new Tecnecio();
            principal.Show();
        }

        private void btn75_Renio_Click(object sender, EventArgs e)
        {
            Renio principal = new Renio();
            principal.Show();
        }

        private void btn107_Bohrio_Click(object sender, EventArgs e)
        {
            Bohrio principal = new Bohrio();
            principal.Show();
        }

        private void btn26_Hierro_Click(object sender, EventArgs e)
        {
            Hierro principal = new Hierro();
            principal.Show();
        }

        private void btn44_Rutenio_Click(object sender, EventArgs e)
        {
            Rutenio principal = new Rutenio();
            principal.Show();
        }

        private void btn76_Osmio_Click(object sender, EventArgs e)
        {
            Osmio principal = new Osmio();
            principal.Show();
        }

        private void btn108_Hassio_Click(object sender, EventArgs e)
        {
            Hassio principal = new Hassio();
            principal.Show();
        }

        private void btn27_Cromo_Click(object sender, EventArgs e)
        {
            Cobalto principal = new Cobalto();
            principal.Show();
        }

        private void btn45_Rodio_Click(object sender, EventArgs e)
        {
            Rodio principal = new Rodio();
            principal.Show();
        }

        private void btn77_Iridio_Click(object sender, EventArgs e)
        {
            Iridio principal = new Iridio();
            principal.Show();
        }

        private void btn109_Meitnerio_Click(object sender, EventArgs e)
        {
            Meitnerio principal = new Meitnerio();
            principal.Show();
        }

        private void btn28_Niquel_Click(object sender, EventArgs e)
        {
            Niquel principal = new Niquel();
            principal.Show();
        }

        private void btn46_Paladio_Click(object sender, EventArgs e)
        {
            Paladio principal = new Paladio();
            principal.Show();
        }

        private void btn78_Platino_Click(object sender, EventArgs e)
        {
            Platino principal = new Platino();
            principal.Show();
        }

        private void btn110_Darmstadio_Click(object sender, EventArgs e)
        {
            Damstadtio principal = new Damstadtio();
            principal.Show();
        }

        private void btn29_Cobre_Click(object sender, EventArgs e)
        {
            Cobre principal = new Cobre();
            principal.Show();
        }

        private void btn47_Plata_Click(object sender, EventArgs e)
        {
            Plata principal = new Plata();
            principal.Show();
        }

        private void btn79_Oro_Click(object sender, EventArgs e)
        {
            Oro principal = new Oro();
            principal.Show();
        }

        private void btn111_Roentgenio_Click(object sender, EventArgs e)
        {
            Roentgenio principal = new Roentgenio();
            principal.Show();
        }

        private void btn30_Zinc_Click(object sender, EventArgs e)
        {
            Zinc principal = new Zinc();
            principal.Show();
        }

        private void btn48_Cadmio_Click(object sender, EventArgs e)
        {
            Cadmio principal = new Cadmio();
            principal.Show();
        }

        private void btn80_Mercurio_Click(object sender, EventArgs e)
        {
            Mercurio principal = new Mercurio();
            principal.Show();
        }

        private void btn112_Copernico_Click(object sender, EventArgs e)
        {
            Copernicio principal = new Copernicio();
            principal.Show();
        }

        private void btn5_Boro_Click(object sender, EventArgs e)
        {
            Boro principal = new Boro();
            principal.Show();
        }

        private void btn13_Aluminio_Click(object sender, EventArgs e)
        {
            Aluminio principal = new Aluminio();
            principal.Show();
        }

        private void btn31_Galio_Click(object sender, EventArgs e)
        {
            Galio principal = new Galio();
            principal.Show();
        }

        private void btn49_Indio_Click(object sender, EventArgs e)
        {
            Indio principal = new Indio();
            principal.Show();
        }

        private void btn81_Talio_Click(object sender, EventArgs e)
        {
            Talio principal = new Talio();
            principal.Show();
        }

        private void btn6_Carbono_Click(object sender, EventArgs e)
        {
            Carbono principal = new Carbono();
            principal.Show();
        }

        private void btn14_Silicio_Click(object sender, EventArgs e)
        {
            Silicio principal = new Silicio();
            principal.Show();
        }

        private void btn32_Germanio_Click(object sender, EventArgs e)
        {
            Germanio principal = new Germanio();
            principal.Show();
        }

        private void btn50_Estaño_Click(object sender, EventArgs e)
        {
            Estaño principal = new Estaño();
            principal.Show();
        }

        private void btn82_Plomo_Click(object sender, EventArgs e)
        {
            Plomo principal = new Plomo();
            principal.Show();
        }

        private void btn7_Nitrogeno_Click(object sender, EventArgs e)
        {
            Nitrogeno principal = new Nitrogeno();
            principal.Show();
        }

        private void btn15_Fosforo_Click(object sender, EventArgs e)
        {
            Fosforo principal = new Fosforo();
            principal.Show();
        }

        private void btn33_Arsenico_Click(object sender, EventArgs e)
        {
            Arsénico principal = new Arsénico();
            principal.Show();
        }

        private void btn51_Antimonio_Click(object sender, EventArgs e)
        {
            Antimonio principal = new Antimonio();
            principal.Show();
        }

        private void btn83_Bismuto_Click(object sender, EventArgs e)
        {
            Bismuto principal = new Bismuto();
            principal.Show();
        }

        private void btn8_Oxigeno_Click(object sender, EventArgs e)
        {
            Oxigeno principal = new Oxigeno();
            principal.Show();
        }

        private void btn16_Azufre_Click(object sender, EventArgs e)
        {
            Azufre principal = new Azufre();
            principal.Show();
        }

        private void btn34_Selenio_Click(object sender, EventArgs e)
        {
            Selenio principal = new Selenio();
            principal.Show();
        }

        private void btn52_Telurio_Click(object sender, EventArgs e)
        {
            Telurio principal = new Telurio();
            principal.Show();
        }

        private void btn84_Polonio_Click(object sender, EventArgs e)
        {
            Polonio principal = new Polonio();
            principal.Show();
        }

        private void btn9_Fluor_Click(object sender, EventArgs e)
        {
            Flúor principal = new Flúor();
            principal.Show();
        }

        private void btn17_Cloro_Click(object sender, EventArgs e)
        {
            Cloro principal = new Cloro();
            principal.Show();
        }

        private void btn35_Bromo_Click(object sender, EventArgs e)
        {
            Bromo principal = new Bromo();
            principal.Show();
        }

        private void btn53_Yodo_Click(object sender, EventArgs e)
        {
            Yodo principal = new Yodo();
            principal.Show();
        }

        private void btn85_Astato_Click(object sender, EventArgs e)
        {
            Astato principal = new Astato();
            principal.Show();
        }

        private void btn117_Teneso_Click(object sender, EventArgs e)
        {
            Teneso principal = new Teneso();
            principal.Show();
        }

        private void btn2_Helio_Click(object sender, EventArgs e)
        {
            Helio principal = new Helio();
            principal.Show();
        }

        private void btn10_Neon_Click(object sender, EventArgs e)
        {
            Neón principal = new Neón();
            principal.Show();
        }

        private void btn18_Argon_Click(object sender, EventArgs e)
        {
            Argón principal = new Argón();
            principal.Show();
        }

        private void btn36_Kripton_Click(object sender, EventArgs e)
        {
            Kriptón principal = new Kriptón();
            principal.Show();
        }

        private void btn54_Xenon_Click(object sender, EventArgs e)
        {
            Xenón principal = new Xenón();
            principal.Show();
        }

        private void btn86_Radon_Click(object sender, EventArgs e)
        {
            Radón principal = new Radón();
            principal.Show();
        }

        private void btn58_Cerio_Click(object sender, EventArgs e)
        {
            Cerio principal = new Cerio();
            principal.Show();
        }

        private void btn90_Torio_Click(object sender, EventArgs e)
        {
            Torio principal = new Torio();
            principal.Show();
        }

        private void btn59_Praseodimio_Click(object sender, EventArgs e)
        {
            Praseodimio principal = new Praseodimio();
            principal.Show();
        }

        private void btn91_Proactinio_Click(object sender, EventArgs e)
        {
            Protactinio principal = new Protactinio();
            principal.Show();
        }

        private void btn60_Neodimio_Click(object sender, EventArgs e)
        {
            Neodimio principal = new Neodimio();
            principal.Show();
        }

        private void btn92_Uranio_Click(object sender, EventArgs e)
        {
            Uranio principal = new Uranio();
            principal.Show();
        }

        private void btn61_Prometio_Click(object sender, EventArgs e)
        {
            Prometio principal = new Prometio();
            principal.Show();
        }

        private void btn93_Neptunio_Click(object sender, EventArgs e)
        {
            Neptunio principal = new Neptunio();
            principal.Show();
        }

        private void btn62_Samario_Click(object sender, EventArgs e)
        {
            Samario principal = new Samario();
            principal.Show();
        }

        private void btn94_Plutonio_Click(object sender, EventArgs e)
        {
            Plutonio principal = new Plutonio();
            principal.Show();
        }

        private void btn63_Europio_Click(object sender, EventArgs e)
        {
            Europio principal = new Europio();
            principal.Show();
        }

        private void btn95_Americo_Click(object sender, EventArgs e)
        {
            Americio principal = new Americio();
            principal.Show();
        }

        private void btn64_Gadolinio_Click(object sender, EventArgs e)
        {
            Gadolinio principal = new Gadolinio();
            principal.Show();
        }

        private void btn96_Curio_Click(object sender, EventArgs e)
        {
            Curio principal = new Curio();
            principal.Show();
        }

        private void btn65_Terbio_Click(object sender, EventArgs e)
        {
            Terbio principal = new Terbio();
            principal.Show();
        }

        private void btn97_Berkelio_Click(object sender, EventArgs e)
        {
            Berkelio principal = new Berkelio();
            principal.Show();
        }

        private void btn66_Diprosio_Click(object sender, EventArgs e)
        {
            Disprosio principal = new Disprosio();
            principal.Show();
        }

        private void btn98_Californio_Click(object sender, EventArgs e)
        {
            Californio principal = new Californio();
            principal.Show();
        }

        private void btn67_Holmio_Click(object sender, EventArgs e)
        {
            Holmio principal = new Holmio();
            principal.Show();
        }

        private void btn99_Einstenio_Click(object sender, EventArgs e)
        {
            Einstenio principal = new Einstenio();
            principal.Show();
        }

        private void btn68_Erbio_Click(object sender, EventArgs e)
        {
            Erbio principal = new Erbio();
            principal.Show();
        }

        private void btn100_Fermio_Click(object sender, EventArgs e)
        {
            Fermio principal = new Fermio();
            principal.Show();
        }

        private void btn69_Tulio_Click(object sender, EventArgs e)
        {
            Tulio principal = new Tulio();
            principal.Show();
        }

        private void btn101_Mendelevio_Click(object sender, EventArgs e)
        {
            Mendelevio principal = new Mendelevio();
            principal.Show();
        }

        private void btn70_Iterbio_Click(object sender, EventArgs e)
        {
            Iterbio principal = new Iterbio();
            principal.Show();
        }

        private void btn102_Nobelio_Click(object sender, EventArgs e)
        {
            Nobelio principal = new Nobelio();
            principal.Show();
        }

        private void btn71_Lutecio_Click(object sender, EventArgs e)
        {
            Lutecio principal = new Lutecio();
            principal.Show();
        }

        private void btn103_Laurencio_Click(object sender, EventArgs e)
        {
            Laurencio principal = new Laurencio();
            principal.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Totito principal = new Totito();
            principal.Show();
            this.Hide();
        }
    }
}
