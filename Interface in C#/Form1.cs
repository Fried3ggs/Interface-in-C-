using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interface_in_C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        interface IKlasse
        {
            void Klassensprecher();
            void Klassenlehrer();
        }


        class TSE2 : IKlasse
        {
            public void Klassensprecher()
            {
                MessageBox.Show("Der Klassensprecher ist: Moritz");
            }

            public void Klassenlehrer()
            {
                MessageBox.Show("Der Klassenlehrer ist: Herr Deschner");
            }
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            IKlasse myTSE2 = new TSE2();  // Create a TSE2 object
            myTSE2.Klassensprecher();
            myTSE2.Klassenlehrer();
        }

        
    }
}
