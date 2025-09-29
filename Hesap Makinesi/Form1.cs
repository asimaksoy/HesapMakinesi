using System;
using System.CodeDom;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Hesap_Makinesi
{
    public partial class Form1 : Form
    {
        double sonuc;
        string[] operatorler = { "*", "/", "+", "-" };
        public Form1()
        {
            InitializeComponent();
        }
        //Textboxdan gelen sayıyı double a çevirme methodu
        public double StringCevir(string sayi)
        {
            if (double.TryParse(sayi, out double s))
            {
                return s;
            }
            else
            {
                return 0;
            }
        }
        // Rakam butonları için method
        private void btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtEkran.Text += btn.Text;
        }

        //İşlem butonları için method
        private void btnIslem_Click(object sender, EventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                txtEkran.Text += btn.Text;
                label1.Text = txtEkran.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
                throw;
            }
        }

        //Hesaplama için method
        public double Hesapla(string girilen)
        {
            try
            {
                //Sayılar ve operatörleri ayrı dizilere attım
                string[] sayilar = girilen.Split(operatorler, StringSplitOptions.RemoveEmptyEntries);
                string[] diziop = girilen.Split(sayilar, StringSplitOptions.RemoveEmptyEntries);
                if (Array.IndexOf(sayilar,"0")!=-1)
                    {
                    MessageBox.Show("Lütfen 0 girmeyiniz...");
                    return 0;
                    }

                // Operatör dizisinde çarpma veya bölme varmı diye kontrol ediyorum
                if (Array.IndexOf(diziop, "*") != -1 || Array.IndexOf(diziop, "/") != -1)
                {
                    //önce çarpma veya bölme için operatör dizisini döngü ile dönüyorum
                    for (int i = 0; i < diziop.Length; i++)
                    {
                        //Gelen çarpma veya bölmemi kontrol ediyorum
                        if (diziop[i] == "*" || diziop[i] == "/")
                        {
                            //çarpma veya bölme işlemi ise operatöre bakarak sağ ve soluna denk gelen sayıları alıp işlemi yapıyorum
                            sonuc = diziop[i] == "*" ? StringCevir(sayilar[i]) * StringCevir(sayilar[i + 1])
                            : StringCevir(sayilar[i]) / StringCevir(sayilar[i + 1]);
                            //sonucu sayi i ye atıyorum
                            sayilar[i] = sonuc.ToString();

                            //dizileri sıralama için tekrar döngüye sokuyorum.Burada i+1 sağdaki sayı boşa çıktığı için oradan başlayara
                            //döngü oluşturuyorum
                            for (int j = i + 1; j < sayilar.Length; j++)
                            {
                                //sonuncu indexi null yapıyorum döngüde
                                if (j == sayilar.Length - 1)
                                {
                                    sayilar[j] = null;
                                    diziop[j - 1] = null;
                                }
                                //dizideki değerleri sağa bir bir kaydırıyorum
                                else
                                {
                                    sayilar[j] = sayilar[j + 1];
                                    diziop[j - 1] = diziop[j];
                                }
                            }
                            //kaydırma işlemi yaptığım ve index sırası değiştiği için eğer hala çarpma ve bölme işlemi varsa döngüyü
                            //baştan döndürüyorum
                            if (Array.IndexOf(diziop, "*") != -1 || Array.IndexOf(diziop, "/") != -1)
                            {
                                i--;
                            }
                        }
                    }
                }

                //çarpma bölme işlemindeki işlemleri aynı şekilde toplama ve çıkarma için yapıyorum.
                if (Array.IndexOf(diziop, "+") != -1 || Array.IndexOf(diziop, "-") != -1)
                {
                    for (int i = 0; i < diziop.Length; i++)
                    {
                        if (diziop[i] == "+" || diziop[i] == "-")
                        {
                            sonuc = diziop[i] == "+" ? StringCevir(sayilar[i]) + StringCevir(sayilar[i + 1])
                                : StringCevir(sayilar[i]) - StringCevir(sayilar[i + 1]);
                            sayilar[i] = sonuc.ToString();
                            for (int j = i + 1; j < sayilar.Length; j++)
                            {
                                if (j == sayilar.Length - 1)
                                {
                                    sayilar[j] = null;
                                    diziop[j - 1] = null;
                                }
                                else
                                {
                                    sayilar[j] = sayilar[j + 1];
                                    diziop[j - 1] = diziop[j];
                                }
                            }
                            if (Array.IndexOf(diziop, "+") != -1 || Array.IndexOf(diziop, "-") != -1)
                            {
                                i--;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata");
            }
            return sonuc;
        }

        //Eşittir butonunun methodu
        private void btnEsit_Click(object sender, EventArgs e)
        {
            //işlemi labela yazdırıyorum
            label1.Text = txtEkran.Text;
            txtEkran.Text = Hesapla(txtEkran.Text).ToString();
        }

        // Baştan işlem yapabilmek için temizle butonu ile hem ekranı hem ayarlarımı düzenliyorum
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            //label ve ekranı temizleyip ekrana imleci sabitliyorum
            label1.Text = "";
            txtEkran.Clear();
            txtEkran.Focus();
        }

        //ondalık sayı butonunun methodu
        private void btnOndalik_Click(object sender, EventArgs e)
        {
            txtEkran.Text += ".";
        }
    }
}
