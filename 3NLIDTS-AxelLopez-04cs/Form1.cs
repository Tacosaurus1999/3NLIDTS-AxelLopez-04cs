using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_AxelLopez_04cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            tbEdad.Clear();
            tbNombre.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            tbApellido.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Nombre = tbNombre.Text;
            string Apellidos = tbApellido.Text;
            string Edad = tbEdad.Text;
            string Estatura = tbEstatura.Text;
            string Telefono = tbTelefono.Text;
            string Genero = " ";
            if (rbHombre.Checked)
            {
                Genero = "Hombre";
            }
            else if (rbMujer.Checked)
            {
                Genero = "Femenino";
            }
            string datos = $"Nombre:  {Nombre}\r\nApellidos: {Apellidos}\r\n" +
                $"Edad: {Edad}\r\nEstatura: {Estatura}\r\nTelefono: {Telefono}\r\n" +
                $"Genero: {Genero}\r\n";
            MessageBox.Show(datos, "Valores Registrados", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
