using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vježba1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cbC_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnPotvrdi_Click(object sender, EventArgs e)
        {
            string imePrezime, mjestoRodjenja, vozackaDozvola, mobilni, spol, fakultet;
            int brojIspita;
            DateTime datumRodjenja, danasnjiDatum;
            imePrezime = txtIme.Text;
            mjestoRodjenja=cbMjestoRodjenja.SelectedItem.ToString();
            vozackaDozvola=cbB.Text;
            mobilni=mtbMobilni.Text;
            if(rbMusko.Checked==true)
            {
                spol = "Muško";
            }
            else
            {
                spol = "Žensko";
            }
            fakultet = lbFakultet.SelectedItem.ToString();
            datumRodjenja = dtpDatumRodjenja.Value;
            danasnjiDatum = DateTime.Now;
            brojIspita = Convert.ToInt32(nupIspit.Value);

            MessageBox.Show("Ime i prezime: " + imePrezime + "\nMjesto rođenja: " + mjestoRodjenja + "\nDatum rođenja: " + datumRodjenja + "\nVozačka dozvola: " + vozackaDozvola + "\nUkupan broj ispita: " + brojIspita + "\nMobilni: " + mobilni + "\nSpol: " + spol + "\nFakultet: " + fakultet);

        }
    }
}
