using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class Person
    {
        public string Ime;
        public string Prezime;
        public DateTime GodinaRodnjena;
        public string Email;

        /*
          string Ime {get; set;}
          string Prezime {get; set;}
          DateTime GodinaRodnjena {get; set;}
          string Email {get; set;}
        */

        public Person(string Ime, string Prezime, DateTime GodinaRodnjena, string Email) 
        {
            this.Ime = Ime;
            this.Prezime = Prezime;
            this.GodinaRodnjena = GodinaRodnjena;
            this.Email = Email;
        }



    }
}
