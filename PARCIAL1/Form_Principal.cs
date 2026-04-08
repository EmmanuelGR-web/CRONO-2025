using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PARCIAL1
{
    public partial class Form_Principal : Form
    {
        private VOTANTES votanteActual = null;

        private int dniIngresado;
        private bool dniValidado = false;
        public Form_Principal()
        {
            InitializeComponent();
            //------------- CARGA DE AUTORIDADES --------------
            DatosCompartidos.Autoridades.Add(new AUTORIDADES("Lionel", "Messi", "San Martin 78", 25897456, 5, true, "PRESIDENTE", "Votoa2025"));
            DatosCompartidos.Autoridades.Add(new AUTORIDADES("Diego", "Maradona", "24 de septiembre 869", 15786512, 5, true, "1° VOCAL", "Votob2025"));
            DatosCompartidos.Autoridades.Add(new AUTORIDADES("Juan Roman", "Riquelme", "La boca 12", 19324598, 5, true, "2° VOCAL", "Votoc2025"));

            CargarAlPadron(); // Llama al método para llenar el padrón al iniciar el formulario.
            ReiniciarUI();

        }

        private void Form_Principal_Load(object sender, EventArgs e)
        {
        }
      //METODO PRECARGAR VOTANTES
        public void CargarAlPadron()
        {
            DatosCompartidos.Padron.Add(new VOTANTES("Juan", "Perez", "siempre viva 473", 40268749, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Carlos", "Paez", "Jujuy 1050", 36862749, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Pedro", "Picapiedra", "Pasaje sin nombre 78", 50268749, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Emmanuel", "Gonzalez", "Viamonte 2200", 12345678, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Guadalupe", "Campero", "Francisco de Aguirre 2769", 42271849, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Maria Emilia", "Rodriguez", "San Lorenzo 898", 37967248, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Alexia", "Mendoza", "Colombia 3000", 43749852, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Gustavo", "Lamberti", "Rivadavia 689", 23789371, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Octavio", "Gonzalez", "Sarmiento 1236", 46753951, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Enzo", "Pachado", "General paz 568", 40265549, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("La", "Cabra", "25 de mayo 50", 87654321, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Omar", "Noblega", "siempre viva 4987", 13268749, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Esteban", "Quito", "Jujuy 4000", 26446688, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Rosa", "Monte", "Pasaje sin nombre 256", 6268749, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Elna", "Rigon", "Viamonte 300", 11111111, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Pulga", "Rodriguez", "Francisco de Aguirre 1250", 23271849, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Raton", "Ibañez", "San Lorenzo 2008", 22967248, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Cosito", "De la Pizza", "Colombia 400", 47749852, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Coca", "Cola", "Rivadavia 3578", 7789371, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Pepsi", "Cla", "Sarmiento 236", 4753951, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Elpe", "Ruano", "General paz 1568", 30265549, 5, true));
            DatosCompartidos.Padron.Add(new VOTANTES("Lemon", "Pai", "25 de mayo 1050", 17654321, 5, true));
        }
        //------------- BOTON SALIR -----------------------------
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        //---------------- BOTON COMENZAR -----------------------
        private void button2_Click(object sender, EventArgs e)
        {
            if (votanteActual != null)
            {
                if (votanteActual.Apto)
                {
                    using (Form_Votar f = new Form_Votar(votanteActual.Dni))
                    {
                        this.Hide();
                        DialogResult resultado = f.ShowDialog();
                        this.Show();

                        if (resultado == DialogResult.OK)
                        {
                            ReiniciarUI();
                        }
                        else if (resultado == DialogResult.Cancel)
                        {
                            ReiniciarUI();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Este votante ya ha emitido su voto.", "Advertencia");
                    ReiniciarUI();
                }
            }

        }

        //---------METODO REINICIAR--------------
        private void ReiniciarUI()
        {
           
            listBox1.Visible = false;
            button2.Visible = false;

            label5.Visible = true;
            label3.Visible = true;
            textBox1.Visible = true;
            button1.Visible = true;
            button4.Visible = true;
            button3.Visible = true;

            textBox1.Clear();
            listBox1.Items.Clear();

            // RESTABLECE LAS VARIABLES DE ESTADO PRINCIPALES
            dniIngresado = 0;
            dniValidado = false;
            votanteActual = null; 
        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        
        //---------------- BOTON ADMIN ---------------------------
        private void button4_Click(object sender, EventArgs e)
        {
            Form_ClaveAdmin fc = new Form_ClaveAdmin();
            if (fc.ShowDialog() == DialogResult.OK)
            {
                string claveIngresada = fc.Clave;

                AUTORIDADES autoridadLogeada = VERIFICAR_AUTORIDAD(claveIngresada);
                if (autoridadLogeada != null)
                {
                    MessageBox.Show($"Acceso concedido. ¡Bienvenid@ {autoridadLogeada.Nombre + " " + autoridadLogeada.Apellido}!");

                    Form_Admincs formAdmin = new Form_Admincs(autoridadLogeada);

                    this.Hide();
                    formAdmin.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Clave incorrecta. Acceso denegado.");
                }
            }


        }

        //------------------- BOTON CONSULTAR ---------------------
        private void button1_Click_1(object sender, EventArgs e)
        {


            // OBTENER EL DNI DEL TEXTBOX
            if (!int.TryParse(textBox1.Text, out dniIngresado))
            {
                MessageBox.Show("Por favor, ingrese un DNI válido.","Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
                ReiniciarUI();
                return;
            }
            VOTANTES votante = DatosCompartidos.Padron.FirstOrDefault(v => v.Dni == dniIngresado);
            
            if (votante != null)
            {
                votanteActual = votante;
                dniValidado = true;

                MessageBox.Show($"El votante con dni: {votante.Dni} figura en el padron", "ENCONTRADO");
                label5.Visible = false;
                label3.Visible = false;
                textBox1.Visible = false;
                button1.Visible = false;
                button4.Visible = false;
              
                listBox1.Visible = true;

                string detalles = votante.ObtenerDetalles();

                string[] lineas = detalles.Split(new string[] { ", " }, StringSplitOptions.None);

                // Agrega cada línea del array como un ítem separado en el ListBox
                foreach (string linea in lineas)
                {
                    listBox1.Items.Add(linea);
                }

                button2.Visible = true;
                button1.Visible = false; 
                button3.Visible = false;
                button4.Visible = false;
            }
            else
            {
                MessageBox.Show("El DNI ingresado no se encuentra en el padrón de esta mesa.", "Votante No Encontrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dniValidado = false;
                button3.Visible=true;
                ReiniciarUI();

            }
        }

        //------------------ VERIFICAR AUTORIDAD ---------------------------
        private AUTORIDADES VERIFICAR_AUTORIDAD(string claveIngresada)
        {
            foreach (var persona in DatosCompartidos.Autoridades)
            {
                if (persona is AUTORIDADES autoridad)
                {
                    if (autoridad.Clave == claveIngresada)
                    {
                        return autoridad; 
                    }
                }
            }
            return null;
            //Si persona es realmente un objeto AUTORIDADES, se podra acceder a sus propiedades (autoridad.Clave)
            //Si no, el if no entra.
        }
    }
}
