namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //         
            Definiraj strukturu Korisnik:
            Ime
            Prezime
    GodinaRoðenja
    Email

Zapoèni glavni program:

            Inicijaliziraj praznu listu korisnika

    Ponavljaj:
            Stvori novi objekt tipa Korisnik

            Ispisi: "Unesite ime:"
        Uèitaj ime s tipkovnice i spremi u korisnik.Ime

        Ispisi: "Unesite prezime:"
        Uèitaj prezime i spremi u korisnik.Prezime

        Ponavljaj:
            Ispisi: "Unesite godinu roðenja:"
            Uèitaj unos
            Ako unos nije broj ili nije izmeðu 1900 i trenutne godine:
            Ponavljaj unos
        Spremi unos kao korisnik.GodinaRoðenja

        Ponavljaj:
            Ispisi: "Unesite e-mail:"
            Uèitaj unos
            Ako e-mail nije ispravan po formatu(provjera regex):
                Ponavljaj unos
        Spremi e-mail u korisnik.Email

        Dodaj korisnika u listu korisnika

        Ispisi: "Želite li unijeti još jednog korisnika? (da/ne):"
        Uèitaj odgovor

    Dok je odgovor "da"

    Otvori CSV datoteku za pisanje

    Upisi zaglavlje: "Ime,Prezime,GodinaRoðenja,Email"

    Za svakog korisnika u listi:
            Upisi red u CSV: Ime, Prezime, GodinaRoðenja, Email

        Zatvori datoteku

        Ispisi: "Podaci su uspješno spremljeni."


Završi program

Funkcija: Provjera ispravnosti e - mail adrese:
            Ako e-mail odgovara obrascu: tekst @tekst.domena
                Vrati true
    Inaèe
        Vrati false

            //
        }
    }
}
