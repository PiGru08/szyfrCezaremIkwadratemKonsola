using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace szyfrCezarem
{
    public class Szyfr
    {
        public static string szyfrujCezarem(int klucz, string tekstDoSzyfrowania)
        {
            string tekstZaszyfrowany = "";
            string alfabetPrzesuniety;
            string alfabetJawny = "abcdefghijklmnopqrstuvwxyz";
            klucz = klucz % 26;
            if (klucz > 0)
            {
                alfabetPrzesuniety = alfabetJawny.Substring(klucz) + alfabetJawny.Substring(0, klucz);
            }
            else
            {
                klucz = -klucz;
                alfabetPrzesuniety = alfabetJawny.Substring(alfabetJawny.Length - klucz) + alfabetJawny.Substring(0, alfabetJawny.Length - klucz);
            }
            for (int i = 0; i < tekstDoSzyfrowania.Length; i++)
            {

                char litera = tekstDoSzyfrowania[i];
                if (litera == ' ')
                {
                    tekstZaszyfrowany += " ";

                }
                else
                {
                    int indeks = alfabetJawny.IndexOf(litera);
                    char literaPrzesunieta = alfabetPrzesuniety[indeks];
                    tekstZaszyfrowany += literaPrzesunieta;
                }

            }



            return tekstZaszyfrowany;
        }

        public static string szyfrujKwadratem(string slowoDoZaszyfrowania)
        {
            if(slowoDoZaszyfrowania.Length == 0)
            {
                return "";
            }
            string zaszyfrowaneSlowo = "";
            int bok = 1;
            while (bok * bok < slowoDoZaszyfrowania.Length)
            {
                bok++;
            }
            while(slowoDoZaszyfrowania.Length < bok * bok)
            {
                slowoDoZaszyfrowania += "_";
            }
            for(int i = 0; i < bok; i++)
            {
                for(int k = i; k < slowoDoZaszyfrowania.Length; k = k + bok)
                {
                    zaszyfrowaneSlowo += slowoDoZaszyfrowania[k];
                }
            }
            return zaszyfrowaneSlowo;
        }
    }
}
