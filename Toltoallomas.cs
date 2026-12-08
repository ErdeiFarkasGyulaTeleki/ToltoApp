namespace ToltoApp
{
    public class Toltoallomas
    {
        public string Azonosito { get; set; }
        public string Varos { get; set; }
        public string Tipus { get; set; }

        public int TeljesitmenyKW { get; set; }
        public int NapiToltesDb { get; set; }
        public int ArFtKWh { get; set; }

        public bool Uzemel { get; set; }

        public Toltoallomas(string _azonosito, string _varos, string _tipus, int _teljesitmenyKW, int _napiToltesDb, int _arFtKWh, bool _uzemel)
        {
            Azonosito = _azonosito;
            Varos = _varos;
            Tipus = _tipus;
            TeljesitmenyKW = _teljesitmenyKW;
            NapiToltesDb = _napiToltesDb;
            ArFtKWh = _arFtKWh;
            Uzemel = _uzemel;
        }

        public override string ToString()
        {
            return $"{Azonosito} - {Varos} ({Tipus}, {TeljesitmenyKW} kW) | Napi töltés: {NapiToltesDb} db | Ár: {ArFtKWh} Ft/kWh";
        }
    }
}
