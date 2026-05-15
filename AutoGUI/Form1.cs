using AutoKonzol;

namespace AutoGUI
{
    public partial class Form1 : Form
    {
        private bool _adatokBetoltve;

        public Form1()
        {
            InitializeComponent();
            Shown += Form1_Shown;
            KeresesBtn.Click += KeresesBtn_Click;

            ajtokSzamaRadio2.Checked = false;
            ajtokSzamaRadio3.Checked = false;
            ajtokSzamaRadio4.Checked = false;
            ajtokSzamaRadio5.Checked = false;

            autokKiirasTxtBox.Clear();
        }

        private void Form1_Shown(object? sender, EventArgs e)
        {
            if (_adatokBetoltve)
            {
                return;
            }

            string fajlUt = GetAdatFajlUtvonal();

            Gyarto.GyartoLista.Clear();
            Karosszeria.KarosszeriaLista.Clear();
            Valto.ValtoLista.Clear();
            Auto.AutoLista.Clear();

            FileManager.Read(fajlUt);

            autoGyartokListBox.Items.Clear();
            autoGyartokListBox.Items.AddRange(
                Gyarto.GyartoLista
                    .Select(g => g.GyartoNev)
                    .Distinct()
                    .OrderBy(n => n)
                    .Cast<object>()
                    .ToArray());

            if (autoGyartokListBox.Items.Count > 0)
            {
                autoGyartokListBox.SelectedIndex = 0;
            }

            KarosszeriaTipusCombo.Items.Clear();
            KarosszeriaTipusCombo.Items.AddRange(
                Karosszeria.KarosszeriaLista
                    .Select(k => k.KarosszeriaNev)
                    .Distinct()
                    .OrderBy(n => n)
                    .Cast<object>()
                    .ToArray());

            if (KarosszeriaTipusCombo.Items.Count > 0)
            {
                KarosszeriaTipusCombo.SelectedIndex = 0;
            }

            ValtoTipusCombo.Items.Clear();
            ValtoTipusCombo.Items.AddRange(
                Valto.ValtoLista
                    .Select(v => v.ValtoNev)
                    .Distinct()
                    .OrderBy(n => n)
                    .Cast<object>()
                    .ToArray());

            if (ValtoTipusCombo.Items.Count > 0)
            {
                ValtoTipusCombo.SelectedIndex = 0;
            }

            _adatokBetoltve = true;
        }

        private static string GetAdatFajlUtvonal()
        {
            string[] jeloltUtak =
            {
                Path.Combine(AppContext.BaseDirectory, "AutoKonzol", "source", "carsData.csv"),
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "AutoKonzol", "source", "carsData.csv"))
            };

            string? megtalalt = jeloltUtak.FirstOrDefault(File.Exists);

            if (megtalalt is null)
            {
                throw new FileNotFoundException("Nem található a carsData.csv fájl.");
            }

            return megtalalt;
        }

        private void KeresesBtn_Click(object? sender, EventArgs e)
        {
            if (!_adatokBetoltve)
            {
                return;
            }

            int? minKor = null;
            int? maxKor = null;

            if (!string.IsNullOrWhiteSpace(EvMin.Text))
            {
                if (!int.TryParse(EvMin.Text, out int minErtek) || minErtek < 0)
                {
                    MessageBox.Show("Az év minimum mezőbe nemnegatív egész számot adj meg.");
                    return;
                }

                minKor = minErtek;
            }

            if (!string.IsNullOrWhiteSpace(evMax.Text))
            {
                if (!int.TryParse(evMax.Text, out int maxErtek) || maxErtek < 0)
                {
                    MessageBox.Show("Az év maximum mezőbe nemnegatív egész számot adj meg.");
                    return;
                }

                maxKor = maxErtek;
            }

            if (minKor.HasValue && maxKor.HasValue && minKor > maxKor)
            {
                MessageBox.Show("A minimum életkor nem lehet nagyobb a maximumnál.");
                return;
            }

            string? gyarto = autoGyartokListBox.SelectedItem?.ToString();
            string? karosszeria = KarosszeriaTipusCombo.SelectedItem?.ToString();
            string? valto = ValtoTipusCombo.SelectedItem?.ToString();

            int? ajtok = null;
            if (ajtokSzamaRadio2.Checked) ajtok = 2;
            if (ajtokSzamaRadio3.Checked) ajtok = 3;
            if (ajtokSzamaRadio4.Checked) ajtok = 4;
            if (ajtokSzamaRadio5.Checked) ajtok = 5;

            int aktualisEv = DateTime.Now.Year;

            var talalatok = Auto.AutoLista
                .Where(a => gyarto is null || a.Gyarto.GyartoNev == gyarto)
                .Where(a => karosszeria is null || a.Karosszeria.KarosszeriaNev == karosszeria)
                .Where(a => valto is null || a.Valto.ValtoNev == valto)
                .Where(a => !ajtok.HasValue || a.Ajtok == ajtok.Value)
                .Where(a =>
                {
                    int kor = aktualisEv - a.Evjarat;
                    return (!minKor.HasValue || kor >= minKor.Value)
                           && (!maxKor.HasValue || kor <= maxKor.Value);
                })
                .Select(a => $"{a.Azonosito}. - {a.Evjarat} - {a.Modell} - {a.KilometeroraAllas} km - {a.Ar} CAD")
                .ToList();

            autokKiirasTxtBox.Lines = talalatok.ToArray();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
