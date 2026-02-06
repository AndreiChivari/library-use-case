using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library_service_use_case
{
    public class Library
    {
        public List<string> books = new List<string> { "book1", "book2", "book3" };

        // USE CASE de tip INCLUDE
        protected bool VerificaDisponibilitate(string title)
        {
            foreach (string book in books)
            {
                if (title == book){
                    Console.WriteLine($"Cartea {title} este in stoc!");
                    return true;
                }
            }
            Console.WriteLine($"Cartea {title} nu este in stoc!");
            return false;
        }

        // USE CASE de tip INCLUDE
        protected void ActualizeazaStocul(string title)
        {
            Console.WriteLine("Stocul a fost actualizat!");

            books.Remove(title);

            Console.WriteLine("\n----- Stoc disponibil ----");

            for (int i = 0; i < books.Count(); i++)
            {
                Console.WriteLine($"{i+1}. {books[i]}");
            }
        }

        // USE CASE principal
        public virtual void ImprumutaCarte(string book)
        {
            if (!(VerificaDisponibilitate(book)))
            {
                return;
            }

            ActualizeazaStocul(book);
        }
    }

    // GENERALIZARE
    // Clasa AntiqueLibrary mosteneste Library
    // Override la metoda ImprumutaCarte
    public class AntiqueLibrary : Library
    {

        private bool VerificaStarea()
        {
            int num = new Random().Next(0, 2);
            bool res = Convert.ToBoolean(num);
            return res;
        }
        public override void ImprumutaCarte(string book)
        {
            if (!(VerificaDisponibilitate(book)))
            {
                return;
            }

            if (VerificaStarea())
            {
                Console.WriteLine("Cartea este in stare buna! Poate fi imprumutata!");
            }
            else
            {
                Console.WriteLine("Cartea nu este in stare buna! Nu poate fi imprumutata!");
                return;
            }

                ActualizeazaStocul(book);
        }
    }
}
