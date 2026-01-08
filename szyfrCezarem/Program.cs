// See https://aka.ms/new-console-template for more information
using szyfrCezarem;

Console.WriteLine("Podaj tekst do zaszyfrowania:");
string tekstDoSzyfrowania = Console.ReadLine();
Console.WriteLine("Podaj klucz:");
int klucz = int.Parse(Console.ReadLine());

Console.WriteLine("zaszyfrowany tekst: " + Szyfr.szyfrujCezarem(klucz, tekstDoSzyfrowania));
