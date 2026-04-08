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
    public partial class Form_ClaveAdmin : Form
    {
        private string clave;
        public string Clave { get => clave; set => clave = value; }
        public Form_ClaveAdmin()
        {
            InitializeComponent();
            textBox1.UseSystemPasswordChar = true;//muestra la contraseña con *
        }


        private void Form_ClaveAdmin_Load(object sender, EventArgs e)
        {

        }

        //aceptar
        private void button1_Click(object sender, EventArgs e)
        {
            Clave = textBox1.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        //cancelar
        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        //-------IMAGEN DEL OJITO----------------
        private void pictureBox2_Click(object sender, EventArgs e)
        {
           
        }

        // ---------- NUEVOS MÉTODOS PARA EL "OJITO" ----------
        private void MouseDown(object sender, MouseEventArgs e)
        {
            textBox1.UseSystemPasswordChar = false;
        }

        private void MouseUp(object sender, MouseEventArgs e)
        {
            // Oculta la contraseña al soltar el clic
            textBox1.UseSystemPasswordChar = true;
        }
    }
}
