using System;
using System.Runtime.InteropServices;

namespace SohbetBotu.Arayuz
{
    internal static class SesleYazma
    {
        private const byte WindowsTusu = 0x5B;
        private const byte HTusu = 0x48;
        private const uint TusuBirak = 0x0002;

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte tus, byte tarama, uint bayrak, UIntPtr ekBilgi);

        public static bool Baslat()
        {
            try
            {
                keybd_event(WindowsTusu, 0, 0, UIntPtr.Zero);
                keybd_event(HTusu, 0, 0, UIntPtr.Zero);
                keybd_event(HTusu, 0, TusuBirak, UIntPtr.Zero);
                keybd_event(WindowsTusu, 0, TusuBirak, UIntPtr.Zero);
                return true;
            }
            catch (Exception ex) when (ex is DllNotFoundException || ex is EntryPointNotFoundException)
            {
                return false;
            }
        }
    }
}
