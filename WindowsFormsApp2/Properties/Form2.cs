using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2.Properties
{
    public partial class Form2 : Form
    {
        private List<string> tipoviVozila = new List<string>()
        {
            "Gradski automobili",
            "Limuzina",
            "SUV",
            "Kombi",
            "Kabriolet"
        };

        private bool isEditing = false;
        private int selectedIndex = -1;
        public Form2()
        {
            InitializeComponent();
            OsvjeziListu();
            textBoxNaziv.Enabled = false;
            btnSave_Click.Enabled = false;
            btnCancel_Click.Enabled = false;
        }
        
        private void OsvjeziListu()
        {
            listBoxTipovi.DataSource = null;
            listBoxTipovi.DataSource = tipoviVozila;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Owner.Show();
            this.Close();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (isEditing && selectedIndex != -1)
            {
                tipoviVozila[selectedIndex] = textBoxNaziv.Text;
            }
            else
            {
                tipoviVozila.Add(textBoxNaziv.Text);
            }
            OsvjeziListu();
            ResetirajPolja();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listBoxTipovi.SelectedIndex != -1)
            {
                selectedIndex = listBoxTipovi.SelectedIndex;
                textBoxNaziv.Text = tipoviVozila[selectedIndex];
            }

        }
    }
}
