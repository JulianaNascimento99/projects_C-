using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TesteDeControle
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userName;
            DateTime birthDate;
            string city;
            bool genderM; //em c# bool é para true ou false//
            bool genderF;
            bool genderO;
            int registerNumber;

            userName = textBox1.Text;
            birthDate = dateTimePicker1.Value;
            city = comboBox1.Text;
            genderM = radioButton1.Checked;
            genderF = radioButton2.Checked;
            genderO = radioButton3.Checked;
            registerNumber = Convert.ToInt32(textBox2.Text);

            /*
            MessageBox.Show("Nome: " + userName);
            MessageBox.Show("Data de Nascimento: " + birthDate.ToString("dd/MM/yyyy"));
            MessageBox.Show("Cidade: " + city);
            MessageBox.Show("Gênero: " + (genderM ? "Masculino" : genderF ? "Feminino" : "Outro"));
            MessageBox.Show("Número de Registro: " + registerNumber.ToString());
            */
            // Concatenando todas as mensagens em uma única string
            string message = $"Nome: {userName}\n" +
                             $"Data de Nascimento: {birthDate:dd/MM/yyyy}\n" +
                             $"Cidade: {city}\n" +
                             $"Gênero: {(genderM ? "Masculino" : genderF ? "Feminino" : "Outro")}\n" +
                             $"Número de Registro: {registerNumber}";

            // Exibindo todas as mensagens em um único MessageBox
            MessageBox.Show(message, "Informações do Usuário", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
