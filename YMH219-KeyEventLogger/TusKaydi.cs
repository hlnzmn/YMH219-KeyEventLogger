using System;

namespace YMH219_KeyEventLogger
{
    public class TusKaydi
    {
        public string TusAdi { get; set; }
        public string TarihSaat { get; set; }

        public TusKaydi(string tusAdi)
        {
            TusAdi = tusAdi;
            TarihSaat = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
        }

        public string Yazdir()
        {
            return TarihSaat + " - Basılan Tuş: " + TusAdi;
        }
    }
}