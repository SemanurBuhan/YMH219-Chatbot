using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace SohbetBotu.Arayuz
{
    internal static class PencereStili
    {
        private const int KoyuModOzelligi = 20;
        private const int KoseOzelligi = 33;
        private const int KenarRengiOzelligi = 34;
        private const int BaslikRengiOzelligi = 35;
        private const int BaslikYaziRengiOzelligi = 36;
        private const int YuvarlakKose = 2;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);

        public static void KoyuUygula(IntPtr pencere, Color baslikRengi, Color yaziRengi, Color kenarRengi)
        {
            try
            {
                int acik = 1;
                DwmSetWindowAttribute(pencere, KoyuModOzelligi, ref acik, sizeof(int));

                int baslik = RenkKodu(baslikRengi);
                DwmSetWindowAttribute(pencere, BaslikRengiOzelligi, ref baslik, sizeof(int));

                int yazi = RenkKodu(yaziRengi);
                DwmSetWindowAttribute(pencere, BaslikYaziRengiOzelligi, ref yazi, sizeof(int));

                int kenar = RenkKodu(kenarRengi);
                DwmSetWindowAttribute(pencere, KenarRengiOzelligi, ref kenar, sizeof(int));

                int kose = YuvarlakKose;
                DwmSetWindowAttribute(pencere, KoseOzelligi, ref kose, sizeof(int));
            }
            catch (DllNotFoundException)
            {
            }
            catch (EntryPointNotFoundException)
            {
            }
        }

        private static int RenkKodu(Color renk)
        {
            return renk.R | (renk.G << 8) | (renk.B << 16);
        }
    }
}
