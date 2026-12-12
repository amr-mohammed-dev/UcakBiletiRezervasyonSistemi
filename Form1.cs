using System;
using System.Windows.Forms;
using WinFormsApp1.Business;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private UcusManager ucusManager = new UcusManager();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UcusListesiniGetir();
        }

        private void UcusListesiniGetir()
        {
            try
            {
                gridUcuslar.DataSource = ucusManager.GetAllUcuslar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}