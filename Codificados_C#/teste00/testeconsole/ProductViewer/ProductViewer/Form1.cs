using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace ProductViewer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            /*
            string[] VehiclePhotoNames = Directory.GetFiles(@"C:\Users\Juliana\projects\Codificados_C#\teste00\testeconsole\ProductViewer\Infos AutoFixer\AllVehicles");

            foreach (string img in VehiclePhotoNames) 
            {
                string[] parts = img.Split('\\'); //parts divide the string into parts using \ as a separator//
                string[] VehicleName = parts[10].Split('.'); //it's the name of the image without the extension .png//               

                if (comboBox2.Text == VehicleName[0]) //if the name of the image is equal to the name of the selected item in the second combo box//
                {
                    pictureBox2.ImageLocation = @"C:\Users\Juliana\projects\Codificados_C#\teste00\testeconsole\ProductViewer\Infos AutoFixer\AllVehicles" + comboBox2.Text + ".png";
                    pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage; //set the size of the image to stretch//

                }
            }
            */
            string directoryPath = @"C:\Users\Juliana\projects\Codificados_C#\teste00\testeconsole\ProductViewer\Infos AutoFixer\AllVehicles"; // Define o caminho do diretório onde as imagens estão localizadas//
            string[] vehiclePhotoNames = Directory.GetFiles(directoryPath); // Obtém todos os arquivos do diretório//

            foreach (string img in vehiclePhotoNames)
            {
                string fileName = Path.GetFileNameWithoutExtension(img); // Obtém o nome do arquivo sem a extensão//

                if (comboBox2.Text.Equals(fileName, StringComparison.OrdinalIgnoreCase)) // Comparação ignorando maiúsculas/minúsculas//
                {
                    string imagePath = Path.Combine(directoryPath, Path.GetFileName(img)); // Constrói o caminho completo //
                    if (File.Exists(imagePath)) // Verifica se o arquivo existe
                    {
                        pictureBox2.ImageLocation = imagePath;
                        pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage; // Ajusta o tamanho da imagem
                    }
                    else
                    {
                        MessageBox.Show("Imagem não encontrada: " + imagePath, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return; // Sai do loop após encontrar a imagem
                }
            }

            // Caso nenhuma imagem seja encontrada
            MessageBox.Show("Nenhuma imagem correspondente foi encontrada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Text = string.Empty; // Clear the second combo box when the first one changes//

            switch (comboBox1.Text)
            {
                case "Archer":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Archer Quartz EC L r275");
                    comboBox2.Items.Add("Archer Quartz EC T2 r660");
                    comboBox2.Items.Add("Archer Quartz Bandit");
                    comboBox2.Items.Add("Archer Quartz Specter");
                    comboBox2.Items.Add("Archer Quartz Sidewinder");                                      
                    break;
                case "Chevillon":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Chevillon Emperor 620 Ragnar");
                    comboBox2.Items.Add("Chevillon Thrax 388 Jefferson");
                    break;
                case "Herrera":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Herrera Outlaw GTS");
                    comboBox2.Items.Add("Herrera Riptide Terrier");                   
                    break;
                case "Mahir Motors":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Mahir Supron FS3");
                    comboBox2.Items.Add("Mahir Supron FS3 T");
                    comboBox2.Items.Add("Mahir Supron Trailbruiser");
                    break;
                case "Makigai":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Makigai MaiMai P126");
                    comboBox2.Items.Add("Makigai Tanishi Kuma");                    
                    break;
                case "Mizutani":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Mizutani Hozuki MH2");
                    comboBox2.Items.Add("Mizutani Shion MZ1");
                    comboBox2.Items.Add("Mizutani Shion MZ2");
                    comboBox2.Items.Add("Mizutani Shion Targa MZT");
                    comboBox2.Items.Add("Mizutani Hozuki Hoseki");
                    comboBox2.Items.Add("Mizutani Shion Coyote");
                    comboBox2.Items.Add("Mizutani Shion Samum");                    
                    break;
                case "Quadra":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Quadra Turbo R 740");
                    comboBox2.Items.Add("Quadra Type 66 640 TS");
                    comboBox2.Items.Add("Quadra Type 66 680 TS");
                    comboBox2.Items.Add("Quadra Type 66 Avenger");
                    comboBox2.Items.Add("Quadra Type 66 Cthulhu");
                    comboBox2.Items.Add("Quadra Type 66 Jen Rowley");
                    comboBox2.Items.Add("Quadra Type 66 Javelina");
                    comboBox2.Items.Add("Quadra Type 66 Wingate");
                    comboBox2.Items.Add("Quadra Sport R7 Chiaroscuro");
                    comboBox2.Items.Add("Quadra Sport R7 Vigilante");
                    break;
                case "Rayfield":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Rayfield Aerondight Guinevere");
                    comboBox2.Items.Add("Rayfield Caliburn");
                    break;
                case "Thorton":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Thorton Colby C125");
                    comboBox2.Items.Add("Thorton Colby CST40");
                    comboBox2.Items.Add("Thorton Colby CX410 Butte");
                    comboBox2.Items.Add("Thorton Colby Little Mule");
                    comboBox2.Items.Add("Thorton Galena G240");
                    comboBox2.Items.Add("Thorton Galena GA32t");
                    comboBox2.Items.Add("Thorton Galena Gecko");
                    comboBox2.Items.Add("Thorton Mackinaw MTL1");
                    comboBox2.Items.Add("Thorton Colby BARGHEST");
                    comboBox2.Items.Add("Thorton Merrimac Warlock");
                    comboBox2.Items.Add("Thorton Colby Vulture");
                    comboBox2.Items.Add("Thorton Galena Locust");
                    break;
                case "Villefort":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Villefort Alvarado V4F 570 Delegate");
                    comboBox2.Items.Add("Villefort Columbus V340 F Freight");
                    comboBox2.Items.Add("Villefort Cortes V5000 Valor");
                    comboBox2.Items.Add("Villefort Deleon V410 S Coupé");
                    comboBox2.Items.Add("Villefort Deleon Vindicator");
                    comboBox2.Items.Add("Villefort Alvarado V4FH 570 Herman");
                    break;
                case "Motorcycles":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("ARCH Nazaré");
                    comboBox2.Items.Add("ARCH Nazaré Racer");
                    comboBox2.Items.Add("ARCH Nazaré Kobold");
                    comboBox2.Items.Add("Brennan Apollo");
                    comboBox2.Items.Add("Brennan Apollo 650 S");
                    comboBox2.Items.Add("Yaiba Kusanagi CT 3X");
                    comboBox2.Items.Add("Yaiba Kusanagi Akashita");
                    comboBox2.Items.Add("Yaiba Kusanagi Peacekeeper");
                    break;
                case "Others":
                    comboBox2.Items.Clear();
                    comboBox2.Items.Add("Militech Hellhound");
                    comboBox2.Items.Add("Porsche 911 Turbo Cabriolet(930)");
                    break;                
            } //end case//

        }
    }
}
