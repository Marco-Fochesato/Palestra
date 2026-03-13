namespace Palestra
{
    public partial class Form1 : Form
    {
        int contatore = 0;

        struct Allenamento
        {
            public int Durata;
            public string Tipo;
            public string Luogo;

            //costruttore
            public Allenamento(int durata, string tipo, string luogo)
            {
                Durata = durata;
                Tipo = tipo;
                Luogo = luogo;
            }

            public string Stampa()
            {
                return $"Durata: {Durata} | Tipo: {Tipo} | Luogo: {Luogo}";
            }
        }

        private List<Allenamento> allenamenti = new List<Allenamento>();

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        //CARICAMENTO FILE
        private void Form1_Load(object sender, EventArgs e)
        {
            //attività della combobox
            cmbAttività.Items.Add("corsa");
            cmbAttività.Items.Add("pesi");
            cmbAttività.Items.Add("nuoto");
                
            //Caricamento dati dal file
            if (!File.Exists("File Allenamenti.txt"))
                return;

            using (StreamReader reader = new StreamReader("File Allenamenti.txt"))
            {
                string linea;

                while ((linea = reader.ReadLine()) != null)
                {
                    string[] parti = linea.Split('|');

                    int durata = int.Parse(parti[0].Replace("Durata:", "").Trim());
                    string tipo = parti[1].Replace("Tipo:", "").Trim();
                    string luogo = parti[2].Replace("Luogo:", "").Trim();

                    Allenamento a = new Allenamento(durata, tipo, luogo);

                    allenamenti.Add(a);
                    lstElenco.Items.Add(a.Stampa());
                }
            }

            contatore = allenamenti.Count;
        }

        //INSERIMENTO
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int durata = (int)numDurata.Value;

            if (durata <= 0)
            {
                MessageBox.Show("Durata non valida.");
                return;
            }

            string tipo = cmbAttività.Text;

            if (tipo.Length == 0)
            {
                MessageBox.Show("Seleziona un'attività.");
                return;
            }

            string luogo = txtLuogo.Text;

            if (luogo.Length == 0)
            {
                MessageBox.Show("Il luogo non può essere vuoto.");
                return;
            }

            contatore++;

            if (contatore > 5)
            {
                MessageBox.Show("Hai raggiunto il numero massimo di allenamenti.");
                return;
            }

            Allenamento nuovo = new Allenamento(durata, tipo, luogo);

            allenamenti.Add(nuovo);
            lstElenco.Items.Add(nuovo.Stampa());
        }

        //RICHIESTA 1
        private void buttonRichiesta1_Click(object sender, EventArgs e)
        {
            int corsa = 0;
            int pesi = 0;
            int nuoto = 0;

            foreach (var a in allenamenti)
            {
                if (a.Tipo == "corsa")
                {
                    corsa++;
                }
                else if (a.Tipo == "pesi")
                {
                    pesi++;
                }
                else if (a.Tipo == "nuoto")
                {
                    nuoto++;
                }
            }
                

            txtOutput.Text =
                $"Corsa: {corsa}\r\n" +
                $"Pesi: {pesi}\r\n" +
                $"Nuoto: {nuoto}";
        }

        //RICHIESTA 2
        private void buttonRichiesta2_Click(object sender, EventArgs e)
        {
            int maxCorsa = 0;
            int maxPesi = 0;
            int maxNuoto = 0;

            foreach (var a in allenamenti)
            {
                if (a.Tipo == "corsa" && a.Durata > maxCorsa)
                {
                    maxCorsa = a.Durata;
                }

                else if (a.Tipo == "pesi" && a.Durata > maxPesi)
                {
                    maxPesi = a.Durata;
                }

                else if (a.Tipo == "nuoto" && a.Durata > maxNuoto)
                {
                    maxNuoto = a.Durata;
                }       
            }

            txtOutput.Text =
                $"Durata massima corsa: {maxCorsa} minuti\r\n" +
                $"Durata massima pesi: {maxPesi} minuti\r\n" +
                $"Durata massima nuoto: {maxNuoto} minuti";
        }

        //RICHIESTA 3
        private void buttonRichiesta3_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
            txtOutput.AppendText("Allenamenti lunghi svolti in:\r\n");

            foreach (var a in allenamenti)
            {
                if (a.Durata >= 40)
                {
                    txtOutput.AppendText(a.Luogo + "\r\n");
                }
            }
        }

        //RICHIESTA 4
        private void buttonRichiesta4_Click(object sender, EventArgs e)
        {
            bool trovato = false;

            for (int i = 0; i < allenamenti.Count - 2; i++)
            {
                Allenamento a1 = allenamenti[i];
                Allenamento a2 = allenamenti[i + 1];
                Allenamento a3 = allenamenti[i + 2];

                if (a1.Tipo == a2.Tipo && a2.Tipo == a3.Tipo)
                {
                    int media = (a1.Durata + a3.Durata) / 2;

                    if (a2.Durata == media)
                    {
                        txtOutput.Text =
                            "Sequenza trovata:\r\n" +
                            a1.Stampa() + "\r\n" +
                            a2.Stampa() + "\r\n" +
                            a3.Stampa();

                        trovato = true;
                        break;
                    }
                }
            }

            if (!trovato)
                txtOutput.Text = "Nessuna sequenza trovata.";
        }

        //SALVATAGGIO FILE
        private void btnSalva_Click(object sender, EventArgs e)
        {
            if (allenamenti.Count == 0)
            {
                MessageBox.Show("Non ci sono allenamenti");
                return;
            }

            using (StreamWriter writer = new StreamWriter("File Allenamenti.txt", false))
            {
                foreach (var all in allenamenti)
                {
                    writer.WriteLine(all.Stampa());
                }
            }

            MessageBox.Show("File salvato correttamente!");
        }
    }
}