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
    public partial class Form_Resultados : Form
    {
        public Dictionary<string, int> _resultados;

        private Dictionary<string, int> resultadosVotacion;
        public Form_Resultados(Dictionary<string, int> resultados)
        {
            InitializeComponent();
            _resultados = resultados;
                
        }

        private void Form_Resultados_Load(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            if (_resultados.Count == 0)
            {
                listBox1.Items.Add("Todavía no hay votos registrados.");
                return;
            }

            listBox1.Items.Add("        |--------------------------------|");
            listBox1.Items.Add("        |  TOTAL DE VOTOS   |");
            listBox1.Items.Add("        |--------------------------------|");
            listBox1.Items.Add("");
            foreach (var kvp in _resultados)
            {
                listBox1.Font = new Font("Arial", 14, FontStyle.Regular);
                listBox1.Items.Add($"   {kvp.Key}: {kvp.Value} votos");
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
