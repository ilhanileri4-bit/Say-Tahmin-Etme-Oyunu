using System.Diagnostics.Eventing.Reader;

namespace çalış_köle
{
    public partial class Form1 : Form
    {
        int rastgeleSayi;
        int kalanHak = 7;
        bool durum = false;

        public Form1()
        {
            InitializeComponent();
            Random rnd = new Random();
            rastgeleSayi = rnd.Next(1, 101); 
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (kalanHak > 0)
            {
                int tahmin;
                if (int.TryParse(textBox1.Text, out tahmin))
                {
                    kalanHak--;

                    if (tahmin == rastgeleSayi)
                    {
                        label1.Text = "Tebrikler! Doğru bildiniz ";
                        durum = true;
                        button1.Enabled = false; 
                    }
                    else if (rastgeleSayi > tahmin)
                    {
                        label1.Text = $"Daha büyük sayı giriniz. Kalan hak: {kalanHak}";
                    }
                    else
                    {
                        label1.Text = $"Daha küçük sayı giriniz. Kalan hak: {kalanHak}";
                    }

                    if (kalanHak == 0 && !durum)
                    {
                        label1.Text = $"Hakkınız bitti! Doğru sayı: {rastgeleSayi}";
                        button1.Enabled = false;
                    }
                }
                else
                {
                    label1.Text = "Lütfen geçerli bir sayı giriniz!";
                }
            }
        }
    }
}

