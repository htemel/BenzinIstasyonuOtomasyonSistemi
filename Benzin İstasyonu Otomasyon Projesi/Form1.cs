using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Benzin_İstasyonu_Otomasyon_Projesi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double D_Benzin95 = 0, D_Benzin97 = 0, D_Dizel = 0, D_EuroDizel = 0, D_Lpg = 0;
        double E_Benzin95 = 0, E_Benzin97 = 0, E_Dizel = 0, E_EuroDizel = 0, E_Lpg = 0;
        double F_Benzin95 = 0, F_Benzin97 = 0, F_Dizel = 0, F_EuroDizel = 0, F_Lpg = 0;

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Benzin (95)")
            {
                nudBenzin95.Enabled = true;
                nudBenzin97.Enabled = false;
                nudDizel.Enabled = false;
                nudEuroDizel.Enabled = false;
                nudLpg.Enabled = false;
            }
            else if (comboBox1.Text == "Benzin (97)")
            {
                nudBenzin95.Enabled = false;
                nudBenzin97.Enabled = true;
                nudDizel.Enabled = false;
                nudEuroDizel.Enabled = false;
                nudLpg.Enabled = false;
            }
            else if (comboBox1.Text == "Dizel")
            {
                nudBenzin95.Enabled = false;
                nudBenzin97.Enabled = false;
                nudDizel.Enabled = true;
                nudEuroDizel.Enabled = false;
                nudLpg.Enabled = false;
            }
            else if (comboBox1.Text == "Euro Dizel")
            {
                nudBenzin95.Enabled = false;
                nudBenzin97.Enabled = false;
                nudDizel.Enabled = false;
                nudEuroDizel.Enabled = true;
                nudLpg.Enabled = false;
            }
            else if (comboBox1.Text == "LPG")
            {
                nudBenzin95.Enabled = false;
                nudBenzin97.Enabled = false;
                nudDizel.Enabled = false;
                nudEuroDizel.Enabled = false;
                nudLpg.Enabled = true;
            }

            nudBenzin95.Value = 0;
            nudBenzin97.Value = 0;
            nudDizel.Value = 0;
            nudEuroDizel.Value = 0;
            nudLpg.Value = 0;
            lblOdenecekTutar.Text = "___________";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            S_Benzin95 = double.Parse(nudBenzin95.Value.ToString());
            S_Benzin97 = double.Parse(nudBenzin97.Value.ToString());
            S_Dizel = double.Parse(nudDizel.Value.ToString());
            S_EuroDizel = double.Parse(nudEuroDizel.Value.ToString());
            S_Lpg = double.Parse(nudLpg.Value.ToString());

            if (nudBenzin95.Enabled == true)
            {
                D_Benzin95 = D_Benzin95 - S_Benzin95;
                lblOdenecekTutar.Text = Convert.ToString(S_Benzin95 * F_Benzin95);
            }
            else if (nudBenzin97.Enabled == true)
            {
                D_Benzin97 = D_Benzin97 - S_Benzin97;
                lblOdenecekTutar.Text = Convert.ToString(S_Benzin97 * F_Benzin97);
            }
            else if (nudDizel.Enabled == true)
            {
                D_Dizel = D_Dizel - S_Dizel;
                lblOdenecekTutar.Text = Convert.ToString(S_Dizel * F_Dizel);
            }
            else if (nudEuroDizel.Enabled == true)
            {
                D_EuroDizel = D_EuroDizel - S_EuroDizel;
                lblOdenecekTutar.Text = Convert.ToString(S_EuroDizel * F_EuroDizel);
            }
            else if (nudLpg.Enabled == true)
            {
                D_Lpg = D_Lpg - S_Lpg;
                lblOdenecekTutar.Text = Convert.ToString(S_Lpg * F_Lpg);
            }

            depoBilgileri[0] = Convert.ToString(D_Benzin95);
            depoBilgileri[1] = Convert.ToString(D_Benzin97);
            depoBilgileri[2] = Convert.ToString(D_Dizel);
            depoBilgileri[3] = Convert.ToString(D_EuroDizel);
            depoBilgileri[4] = Convert.ToString(D_Lpg);

            System.IO.File.WriteAllLines(Application.StartupPath + "\\depo.txt", depoBilgileri);
            txtDepoOku();
            txtDepoYaz();
            progressBarGuncelle();
            numericUpDownValue();

            nudBenzin95.Value = 0;
            nudBenzin97.Value = 0;
            nudDizel.Value = 0;
            nudEuroDizel.Value = 0;
            nudLpg.Value = 0;

        }

        private void btnFiyatBilgileriniGuncelle_Click(object sender, EventArgs e)
        {

            #region F_Benzin95
            try
            {
                F_Benzin95 = F_Benzin95 + (F_Benzin95 * Convert.ToDouble(txtFBenzin95.Text) / 100);
                fiyatBilgileri[0] = Convert.ToString(F_Benzin95);

            }
            catch (Exception)
            {

                txtFBenzin95.Text = "Hata!";

            }
            #endregion

            #region F_Benzin97
            try
            {
                F_Benzin97 = F_Benzin97 + (F_Benzin97 * Convert.ToDouble(txtFBenzin97.Text) / 100);
                fiyatBilgileri[1] = Convert.ToString(F_Benzin97);
            }
            catch (Exception)
            {

                txtFBenzin97.Text = "Hata!";
            }
            #endregion
            #region F_Dizel


            try
            {
                F_Dizel = F_Dizel + (F_Dizel * Convert.ToDouble(txtFDizel.Text) / 100);
                fiyatBilgileri[2] = Convert.ToString(F_Dizel);
            }
            catch (Exception)
            {

                txtFDizel.Text = "Hata!";
            }
            #endregion
            #region F_EuroDizel
            try
            {
                F_EuroDizel = F_EuroDizel + (F_EuroDizel * Convert.ToDouble(txtFEuroDizel.Text) / 100);
                fiyatBilgileri[3] = Convert.ToString(F_EuroDizel);
            }
            catch (Exception)
            {

                txtFEuroDizel.Text = "Hata!";
            }
            #endregion
            #region F_Lpg
            try
            {
                F_Lpg = F_Lpg + (F_Lpg * Convert.ToDouble(txtFLpg.Text) / 100);
                fiyatBilgileri[4] = Convert.ToString(F_Lpg);
            }
            catch (Exception)
            {

                txtFLpg.Text = "Hata!";
            }
            #endregion

            System.IO.File.WriteAllLines(Application.StartupPath + "\\fiyat.txt", fiyatBilgileri);
            txtFiyatOku();
            txtFiyatYaz();
            MessageBox.Show("Tıklanma sonu");
        }

        double S_Benzin95 = 0, S_Benzin97 = 0, S_Dizel = 0, S_EuroDizel = 0, S_Lpg = 0;
        string[] depoBilgileri;
        string[] fiyatBilgileri;


        private void btnDepoBilgileriGuncelle_Click(object sender, EventArgs e)
        {
            #region Benzin95
            try
            {
                E_Benzin95 = Convert.ToDouble(txtBenzin95.Text);
                if (1000 < D_Benzin95 + E_Benzin95 || E_Benzin95 <= 0)
                {
                    txtBenzin95.Text = "Hata!";

                }
                else
                {
                    depoBilgileri[0] = Convert.ToString(D_Benzin95 + E_Benzin95);
                }

            }
            catch (Exception)
            {

                txtBenzin95.Text = "Hata!";
            }
            #endregion

            #region Benzin97
            try
            {
                E_Benzin97 = Convert.ToDouble(txtBenzin97.Text);
                if (1000 < D_Benzin97 + E_Benzin97 || E_Benzin97 <= 0)
                {
                    txtBenzin97.Text = "Hata!";

                }
                else
                {
                    depoBilgileri[1] = Convert.ToString(D_Benzin97 + E_Benzin97);
                }

            }
            catch (Exception)
            {

                txtBenzin97.Text = "Hata!";
            }
            #endregion

            #region Dizel
            try
            {
                E_Dizel = Convert.ToDouble(txtDizel.Text);
                if (1000 < D_Dizel + E_Dizel || E_Dizel <= 0)
                {
                    txtDizel.Text = "Hata!";

                }
                else
                {
                    depoBilgileri[2] = Convert.ToString(D_Dizel + E_Dizel);
                }

            }
            catch (Exception)
            {

                txtDizel.Text = "Hata!";
            }
            #endregion

            #region  EuroDizel
            try
            {
                E_EuroDizel = Convert.ToDouble(txtEuroDizel.Text);
                if (1000 < D_EuroDizel + E_EuroDizel || E_EuroDizel <= 0)
                {
                    txtEuroDizel.Text = "Hata!";

                }
                else
                {
                    depoBilgileri[3] = Convert.ToString(D_EuroDizel + E_EuroDizel);
                }

            }
            catch (Exception)
            {

                txtEuroDizel.Text = "Hata!";
            }
            #endregion

            #region LPG
            try
            {
                E_Lpg = Convert.ToDouble(txtLpg.Text);
                if (1000 < D_Lpg + E_Lpg || E_Lpg <= 0)
                {
                    txtLpg.Text = "Hata!";

                }
                else
                {
                    depoBilgileri[4] = Convert.ToString(D_Lpg + E_Lpg);
                }

            }
            catch (Exception)
            {

                txtLpg.Text = "Hata!";
            }
            #endregion

            System.IO.File.WriteAllLines(Application.StartupPath + "\\depo.txt", depoBilgileri);
            txtDepoOku();
            txtDepoYaz();
            progressBarGuncelle();
            numericUpDownValue();
        }

        private void txtDepoOku()
        {
            depoBilgileri = System.IO.File.ReadAllLines(Application.StartupPath + "\\depo.txt");
            D_Benzin95 = Convert.ToDouble(depoBilgileri[0]);
            D_Benzin97 = Convert.ToDouble(depoBilgileri[1]);
            D_Dizel = Convert.ToDouble(depoBilgileri[2]);
            D_EuroDizel = Convert.ToDouble(depoBilgileri[3]);
            D_Lpg = Convert.ToDouble(depoBilgileri[4]);
        }

        private void txtDepoYaz()
        {
            lblBenzin95.Text = D_Benzin95.ToString("N");
            lblBenzin97.Text = D_Benzin97.ToString("N");
            lblDizel.Text = D_Dizel.ToString("N");
            lblEuroDizel.Text = D_EuroDizel.ToString("N");
            lblLpg.Text = D_Lpg.ToString("N");
        }

        private void txtFiyatOku()
        {
            fiyatBilgileri = System.IO.File.ReadAllLines(Application.StartupPath + "\\fiyat.txt");
            F_Benzin95 = Convert.ToDouble(fiyatBilgileri[0]);
            F_Benzin97 = Convert.ToDouble(fiyatBilgileri[1]);
            F_Dizel = Convert.ToDouble(fiyatBilgileri[2]);
            F_EuroDizel = Convert.ToDouble(fiyatBilgileri[3]);
            F_Lpg = Convert.ToDouble(fiyatBilgileri[4]);

        }

        private void txtFiyatYaz()
        {
            lblFBenzin95.Text = F_Benzin95.ToString("N");
            lblFBenzin97.Text = F_Benzin97.ToString("N");
            lblFDizel.Text = F_Dizel.ToString("N");
            lblFEuroDizel.Text = F_EuroDizel.ToString("N");
            lblFLpg.Text = F_Lpg.ToString("N");
        }

        private void progressBarGuncelle()
        {
            prgbarBenzin95.Value = Convert.ToInt16(D_Benzin95);
            prgbarBenzin97.Value = Convert.ToInt16(D_Benzin97);
            prgbarDizel.Value = Convert.ToInt16(D_Dizel);
            prgbarEuroDizel.Value = Convert.ToInt16(D_EuroDizel);
            prgbarLpg.Value = Convert.ToInt16(D_Lpg);
        }

        private void numericUpDownValue()
        {
            nudBenzin95.Maximum = decimal.Parse(D_Benzin95.ToString());
            nudBenzin97.Maximum = decimal.Parse(D_Benzin97.ToString());
            nudDizel.Maximum = decimal.Parse(D_Dizel.ToString());
            nudEuroDizel.Maximum = decimal.Parse(D_EuroDizel.ToString());
            nudLpg.Maximum = decimal.Parse(D_Lpg.ToString());
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "AKARYAKIT OTOMASYONU";
            prgbarBenzin95.Maximum = 1000;
            prgbarBenzin97.Maximum = 1000;
            prgbarDizel.Maximum = 1000;
            prgbarEuroDizel.Maximum = 1000;
            prgbarLpg.Maximum = 1000;

            txtDepoOku();
            txtDepoYaz();
            txtFiyatOku();
            txtFiyatYaz();
            progressBarGuncelle();
            numericUpDownValue();

            string[] yakitTurleri = { "Benzin (95)", "Benzin (97)", "Dizel", "Euro Dizel", "LPG" };
            comboBox1.Items.AddRange(yakitTurleri);

            nudBenzin95.Enabled = false;
            nudBenzin97.Enabled = false;
            nudDizel.Enabled = false;
            nudEuroDizel.Enabled = false;
            nudLpg.Enabled = false;

            nudBenzin95.DecimalPlaces = 2;
            nudBenzin97.DecimalPlaces = 2;
            nudDizel.DecimalPlaces = 2;
            nudEuroDizel.DecimalPlaces = 2;
            nudLpg.DecimalPlaces = 2;

            nudBenzin95.Increment = 0.1m;
            nudBenzin97.Increment = 0.1m;
            nudDizel.Increment = 0.1m;
            nudEuroDizel.Increment = 0.1m;
            nudLpg.Increment = 0.1m;

            nudBenzin95.ReadOnly = true;
            nudBenzin97.ReadOnly = true;
            nudDizel.ReadOnly = true;
            nudEuroDizel.ReadOnly = true;
            nudLpg.ReadOnly = true;

        }
    }
}


