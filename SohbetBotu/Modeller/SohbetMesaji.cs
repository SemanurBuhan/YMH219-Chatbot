using System;

namespace SohbetBotu.Modeller
{
    public class SohbetMesaji
    {
        public SohbetMesaji()
        {
            Zaman = DateTime.Now;
            Icerik = "";
        }

        public SohbetMesaji(MesajRolu rol, string icerik) : this()
        {
            Rol = rol;
            Icerik = icerik ?? "";
        }

        public MesajRolu Rol { get; set; }
        public string Icerik { get; set; }
        public DateTime Zaman { get; set; }

        public string OllamaRolu
        {
            get
            {
                switch (Rol)
                {
                    case MesajRolu.Sistem:
                        return "system";
                    case MesajRolu.Asistan:
                        return "assistant";
                    default:
                        return "user";
                }
            }
        }
    }
}
