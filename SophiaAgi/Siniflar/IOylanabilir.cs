using System;

namespace SophiaAgi.Siniflar
{
    public interface IOylanabilir
    {
        int OySayisi { get; set; }
        void OyVer();
        string BilgiYazdir();
    }
}
