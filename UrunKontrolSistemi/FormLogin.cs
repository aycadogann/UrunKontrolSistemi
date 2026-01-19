using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UrunKontrolSistemi
{
    public partial class FormLogin : Form
    {
        public bool loginOldumu = false;
        public FormLogin()
        {
            InitializeComponent();
        }
        private void btn_Giris_Click(object sender, EventArgs e)
        {
            if (txt_KullaniciAdi.Text=="a" && txt_Sifre.Text=="1")
            {
                this.Close();  
            }
            else
            {
                loginOldumu = false;
                lbl_Dikkat.Text = "Kullanıcı Adı veya Şifre Hatalı...";
            }
        }
    }
}
