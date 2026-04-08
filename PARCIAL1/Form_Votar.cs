using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace PARCIAL1
{
    public partial class Form_Votar : Form
    {

        public Dictionary<string, int> resultadosVotacion = new Dictionary<string, int>();
        
        private Dictionary<string, string> mapaPartidos = new Dictionary<string, string>()
    {
        { "pictureBox1", "FrenteTucumanPrimero" },
        { "pictureBox2", "LaLibertadAvanza" },
        { "pictureBox3", "FuerzaRepublicana" },
        { "pictureBox4", "CREO" },
        { "pictureBox5", "FrenteDeIzquierda" },
        { "pictureBox8", "Voto Nulo" }
    };
        private PictureBox selectedPictureBox = null; // GUARDA LA IMAGEN SELECCIONADA

        private VOTANTES votanteActual;
       
        private int dniDelVotante;

       
        public Form_Votar(int dni)
        {
            InitializeComponent();
            dniDelVotante = dni;

            // VERIFICA EL VOTANTE ACTUAL
            votanteActual = DatosCompartidos.Padron.FirstOrDefault(v => v.Dni == dniDelVotante);


            if (votanteActual == null)
            {
                MessageBox.Show("El DNI ingresado no está registrado.", "Error");
                this.DialogResult = DialogResult.Abort;
            }
            else if (!votanteActual.Apto) //Uso la propiedad 'Apto' para verificar si ya votó
            {
                MessageBox.Show("Este votante ya realizó su voto.", "Advertencia");
                this.DialogResult = DialogResult.Abort;
            }
        }

        private void Form_Votar_Load(object sender, EventArgs e)
        {
            //----------------- CONFIGURAR PICTUREBOX -----------------

            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pic)
                {
                    if (pic.Name != "pictureBox6") // LOGO CRONO
                    {
                        pic.Tag = pic.Size;
                        pic.MouseEnter += PictureBox_MouseEnter;
                        pic.MouseLeave += PictureBox_MouseLeave;
                        pic.Click += PictureBox_Click;
                    }
                }
            }

            //----------------- CONFIGURAR BOTÓN VOTAR -----------------
            button1.FlatStyle = FlatStyle.Flat;
            button1.UseVisualStyleBackColor = false;
            button1.BackColor = Color.Silver;
            button1.ForeColor = Color.Black;

            button1.MouseEnter += BtnVotar_MouseEnter;
            button1.MouseLeave += BtnVotar_MouseLeave;
        }
        //-----------------------------------------------------------
        private void PictureBox_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;

            if (pic != null && pic != selectedPictureBox) // Si no es la seleccionada
            {
                // Aumentar tamaño
                pic.Size = new Size(pic.Width + 15, pic.Height + 20);
                pic.BringToFront();


            }
        }

        private void PictureBox_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;

            if (pic != null && pic.Tag is Size originalSize && pic != selectedPictureBox)
            {
                // Volver al tamaño original si no está seleccionada
                pic.Size = originalSize;

            }
        }
      
        
        //---------------------SELECCION DE VOTO---------------
        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;

            if (pic != null)
            {
                // Restaurar todas las imágenes a su tamaño original
                foreach (Control c in this.Controls)
                {
                    if (c is PictureBox p && p.Tag is Size originalSize)
                    {
                        p.Size = originalSize;
                        p.BorderStyle = BorderStyle.None; // quitar marco
                    }
                }

                // Guardar la imagen seleccionada
                selectedPictureBox = pic;

                // Aumentar tamaño de la imagen seleccionada (igual que hover)
                pic.Size = new Size(pic.Width + 15, pic.Height + 20);
                pic.BringToFront();

                // Mostrar borde en la seleccionada
                pic.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        //----------------- EFECTO BOTÓN VOTAR -----------------
        private void BtnVotar_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Green;   
            button1.ForeColor = Color.White;  
        }

        private void BtnVotar_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.Silver; 
            button1.ForeColor = Color.Black;   
        }
        
        //----------------- BOTON VOLVER ------------------------
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        //---------------- BOTON VOTAR --------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedPictureBox != null)
            {
                if (mapaPartidos.TryGetValue(selectedPictureBox.Name, out string partido))
                {
                    if (DatosCompartidos.ResultadosVotacion.ContainsKey(partido))
                    {
                        // Buscar al votante en el padrón usando el DNI recibido
                        var votante = DatosCompartidos.Padron.FirstOrDefault(v => v.Dni == dniDelVotante);
                        if (votante == null)
                        {
                            MessageBox.Show("El DNI no se encuentra en el padrón.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (!votante.Apto)
                        {
                            MessageBox.Show("Este votante ya emitió su voto.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        // Registrar el voto
                        DatosCompartidos.ResultadosVotacion[partido]++;
                        votante.Apto = false; 

                        string fechaHora = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                        MessageBox.Show(
                            $"✅ Voto registrado con éxito\n\n" +
                            $"🕒 Fecha y hora: {fechaHora}\n" +
                            $"🗳️ Mesa: 2209",
                            "Confirmación",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("No se reconoce el partido seleccionado.");
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una opción antes de votar.");
            }
        }
    
        //---------------LINK LABELS-----------------------------
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("1) Osvaldo Jaldo\r\n" +
                "2) Gladys Medina\r\n" +
                "3) Javier Noguera\r\n" +
                "4) Elia Fernández de Mansilla\r\n"+
                "SUPLENTES:\r\n"+
                "Juan Manzur\r\n"+
                "Carolina Vargas Aignasse\r\n"+
                "Miguel Acevedo", "FRENTE TUCUMÁN PRIMERO");
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("1) Ricardo Bussi\r\n" +
                "2) Sandra Orquera\r\n" +
                "3) Gerónimo Cruz Cornejo\r\n" +
                "4) Lorena Palomino","FUERZA REPUBLICANA");
        }

        private void linkLabel3_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("1) Federico Pelli\r\n" +
                "2) Soledad Molinuevo\r\n" +
                "3) Manuel Guisone\r\n" +
                "4) Celina Moisá\r\n" +
                "SUPLENTES:\r\n" +
                "Enzo Ferreira\r\n"+
                "Milva Albarracin\r\n"+
                "Gustavo Choua\r\n","LA LIBERTAD AVANZA");
        }

        private void linkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("1) Alejandra Arreguez,\r\n" +
                "2) Martín Correa\r\n" +
                "3) Clarisa Alberstein\r\n" +
                "4) Carlos Melián","FRENTE DE IZQUIERDA");

        }

        private void linkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("1) Paula Omodeo\r\n" +
                "2) Sebastián Murga\r\n" +
                "3) Sonia Assaf\r\n" +
                "4) Gustavo García","CREO");
        }
    }
}
