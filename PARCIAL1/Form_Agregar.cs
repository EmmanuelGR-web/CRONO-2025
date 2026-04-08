using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PARCIAL1
{
    public partial class Form_Agregar : Form
    {
        public VOTANTES NuevoVotante { get; private set; }
        private VOTANTES VotanteModificado;

        // Constructor para AGREGAR un nuevo votante
        public Form_Agregar()
        {
            InitializeComponent();
        }

        // Constructor para MODIFICAR un votante existente
        public Form_Agregar(VOTANTES votante)
        {
            InitializeComponent();
            VotanteModificado = votante;
        }

        private void Form_Agregar_Load(object sender, EventArgs e)
        {
     
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Sí");
            comboBox1.Items.Add("No");
            comboBox1.Items.Insert(0, "Seleccione opción");

            if (VotanteModificado == null)
            {
                comboBox1.SelectedIndex = 0;
            }
            else
            {
                //MODIFICAR: rellena los campos y selecciona la opción correcta
                textBox1.Text = VotanteModificado.Nombre;
                textBox2.Text = VotanteModificado.Apellido;
                textBox3.Text = VotanteModificado.Direccion;
                textBox4.Text = VotanteModificado.Dni.ToString();
                textBox5.Text = VotanteModificado.Circuito.ToString();

                if (VotanteModificado.Apto)
                {
                    comboBox1.SelectedIndex = comboBox1.FindStringExact("Sí");
                }
                else
                {
                    comboBox1.SelectedIndex = comboBox1.FindStringExact("No");
                }
            }
        }

        //--------------------GUARDAR---------------------------
        private void button1_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validación para el ComboBox
            if (comboBox1.SelectedItem.ToString() == "Seleccione opción")
            {
                MessageBox.Show("Por favor, seleccione una opción en el campo 'Apto para Votar'.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            
            if (int.TryParse(textBox4.Text, out int dni) && int.TryParse(textBox5.Text, out int circuito))
            {
                bool apto = (comboBox1.SelectedItem.ToString() == "Sí");

                if (VotanteModificado != null)
                {
                    // Actualiza los datos si es una modificación
                    VotanteModificado.Nombre = textBox1.Text;
                    VotanteModificado.Apellido = textBox2.Text;
                    VotanteModificado.Direccion = textBox3.Text;
                    VotanteModificado.Dni = dni;
                    VotanteModificado.Circuito = circuito;
                    VotanteModificado.Apto = apto;
                }
                else
                {
                    // Crea un nuevo objeto si es un agregado
                    NuevoVotante = new VOTANTES(textBox1.Text, textBox2.Text, textBox3.Text, dni, circuito, apto);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos para DNI y Circuito.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //-----------------CANCELAR-----------------------
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}