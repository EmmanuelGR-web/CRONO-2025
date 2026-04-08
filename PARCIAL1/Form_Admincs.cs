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
    public partial class Form_Admincs : Form
    {

        public AUTORIDADES Acceso_Autoridad;
        public Form_Admincs(AUTORIDADES usuario)
        {
            InitializeComponent(); 

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Acceso_Autoridad = usuario;
            

            DATAGRIVIEW_CONFIG();
        }
        private void Form_Admincs_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            label1.Text = $"USUARIO: {Acceso_Autoridad.Nombre}\n" +
                $"\n" +
                $"APELLIDO {Acceso_Autoridad.Apellido}\n" +
                $"\n" +
                $"CARGO: {Acceso_Autoridad.Cargo}";
        }
        //----------------------------------------------------------------------------------------------
        //BOTON VOLVER
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
 
        }
        //METODO PARA CONFIGURAR EL DATAGRIDVIEW
        private void DATAGRIVIEW_CONFIG()
        {
            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns.Add("NOMBRE", "Nombre");
            dataGridView1.Columns.Add("APELLIDO", "Apellido");
            dataGridView1.Columns.Add("DIRECCION", "Dirección");
            dataGridView1.Columns.Add("DNI", "DNI");
            dataGridView1.Columns.Add("CIRCUITO", "Circuito");
            dataGridView1.Columns.Add("ACCESO", "VOTA");


        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        //----------------BUSCAR DNI EN EL TEXTBOX -----------------------
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            if (string.IsNullOrEmpty(textBox1.Text))
            {
                dataGridView1.Visible = false;
                return;
            }

            // Llama al método de búsqueda con el texto del TextBox
            List<VOTANTES> personasEncontradas = BuscarDNI(textBox1.Text);

            // Si se encontraron personas, muestra la grilla y llena las filas
            if (personasEncontradas.Count > 0)
            {
                dataGridView1.Visible = true;

                foreach (var persona in personasEncontradas)
                {
                    string aptoParaVotar = persona.Apto ? "Sí" : "No";

                    dataGridView1.Rows.Add(
                        persona.Nombre,
                        persona.Apellido,
                        persona.Direccion,
                        persona.Dni,
                        persona.Circuito,
                        aptoParaVotar
                    );
                }
            }
            else
            {
                // Si no se encontraron personas, oculta la grilla
                dataGridView1.Visible = false;
            }
        }

        //METODO PARA BUSCAR DNI DE FORMA PARCIAL EN TIEMPO REAL
        
        private List<VOTANTES> BuscarDNI(string dniParcial)
        {
            List<VOTANTES> resultados = new List<VOTANTES>();

            foreach (var persona in DatosCompartidos.Padron)
            {

                string dniPersona = persona.Dni.ToString();

                // Si el DNI de la persona comienza con el texto que el usuario ingresó...
                if (dniPersona.StartsWith(dniParcial))
                {
                    resultados.Add(persona);
                }
            }
            return resultados; 
        }

        // BUSQUEDA EXACTA por DNI
        private VOTANTES BuscarDNI(int dniExacto)
        {
            foreach (var persona in DatosCompartidos.Padron)
            {
                if (persona.Dni == dniExacto)
                {
                    return persona;
                }
            }
            return null;
        }

        //----------------BOTON AGREGAR---------------------
        private void button1_Click(object sender, EventArgs e)
        {
            Form_Agregar formAgregar = new Form_Agregar();

            if (formAgregar.ShowDialog() == DialogResult.OK)
            {
                VOTANTES nuevoVotante = formAgregar.NuevoVotante;

                DatosCompartidos.Padron.Add(nuevoVotante);

                MessageBox.Show("Votante agregado con éxito");

                button4_Click(sender, e);
            }
        }


        //----------------BOTON ELIMINAR---------------------
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string dniTexto = dataGridView1.CurrentRow.Cells["DNI"].Value.ToString();

                if (int.TryParse(dniTexto, out int dniABorrar))
                {
                    VOTANTES personaAEliminar = BuscarDNI(dniABorrar);

                    if (personaAEliminar != null)
                    {
                        DialogResult result = MessageBox.Show($"¿Está seguro de que desea eliminar a {personaAEliminar.Nombre} {personaAEliminar.Apellido}?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                        if (result == DialogResult.Yes)
                        {
                            DatosCompartidos.Padron.Remove(personaAEliminar);
                            MessageBox.Show("Votante eliminado correctamente.");

                            button4_Click(sender, e);


                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un votante de la lista para eliminar.");
            }
        }


        //--------------BOTON MODIFICAR
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string dniTexto = dataGridView1.CurrentRow.Cells["DNI"].Value.ToString();

                if (int.TryParse(dniTexto, out int dniAModificar))
                {
                    VOTANTES personaAModificar = BuscarDNI(dniAModificar);

                    if (personaAModificar != null)
                    {
                        Form_Agregar formModificar = new Form_Agregar(personaAModificar);
                        if (formModificar.ShowDialog() == DialogResult.OK)
                        {
                            MessageBox.Show("Votante modificado con éxito");

                            button4_Click(sender, e);

                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un votante de la lista para modificar");
            }
        }
        //----------------BOTON MOSTRAR---------------------
        private void button4_Click(object sender, EventArgs e)
        {

            dataGridView1.Visible = true;
            dataGridView1.Rows.Clear();

            // Recorre toda la lista y agrega cada persona al DataGridView
            foreach (var persona in DatosCompartidos.Padron)
            {
                string aptoParaVotar = persona.Apto ? "Sí" : "No";

                dataGridView1.Rows.Add(
                    persona.Nombre,
                    persona.Apellido,
                    persona.Direccion,
                    persona.Dni,
                    persona.Circuito,
                    aptoParaVotar
                );
            }

            
        }
        //----------------BOTON RESULTADOS--------------------
        private void button7_Click(object sender, EventArgs e)
        {
            Form_Resultados formRes = new Form_Resultados(DatosCompartidos.ResultadosVotacion);
            formRes.ShowDialog();
          
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
