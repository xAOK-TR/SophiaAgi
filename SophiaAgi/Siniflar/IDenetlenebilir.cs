using System;

namespace SophiaAgi.Siniflar
{
    public interface IDenetlenebilir
    {
        string OnayDurumu { get; set; }
        void Onayla();
        void Reddet();
        string BilgiYazdir();
    }
}
