using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        List<TusKaydi> kayitlar = new List<TusKaydi>();
        bool kayitAktif = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            kayitAktif = true;
            lblDurum.Text = "Durum: Kayıt Aktif";
            lblDurum.ForeColor = Color.Green;

            btnBaslat.Enabled = false;
            btnDurdur.Enabled = true;
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            kayitAktif = false;
            lblDurum.Text = "Durum: Kayıt Durduruldu";
            lblDurum.ForeColor = Color.Red;

            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (kayitAktif == true)
            {
                TusKaydi yeniKayit = new TusKaydi(e.KeyCode.ToString());
                kayitlar.Add(yeniKayit);

                lstKayitlar.Items.Add(yeniKayit.Yazdir());
                lblSayac.Text = "Yakalanan Tuş Sayısı: " + kayitlar.Count;
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            kayitlar.Clear();
            lstKayitlar.Items.Clear();
            lblSayac.Text = "Yakalanan Tuş Sayısı: 0";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek veri yok!");
                return;
            }

            SaveFileDialog kaydetPenceresi = new SaveFileDialog();
            kaydetPenceresi.Filter = "Metin Dosyası (*.txt)|*.txt";
            kaydetPenceresi.FileName = "TusKayitlari.txt";

            if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StreamWriter yazici = new StreamWriter(kaydetPenceresi.FileName);
                    foreach (TusKaydi item in kayitlar)
                    {
                        yazici.WriteLine(item.Yazdir());
                    }
                    yazici.Close();

                    MessageBox.Show("Kayıtlar başarıyla kaydedildi.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata oluştu: " + ex.Message);
                }
            }
        }

        private void True(object sender, PreviewKeyDownEventArgs e)
        {

        }
    }
}