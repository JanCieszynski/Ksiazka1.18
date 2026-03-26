using System;
using System.Collections.Generic;
using System.Text;
    internal class ksiazka
    {
	public string tytul;
	public string autor;
	public int rok_wydania;
	public string gatunek;
	public int liczba_stron;
	public string wydawnictwo;
	public string ISBN;
	public string opis;
	public List<string> recenzje;
	private bool wypozyczona;
	public ksiazka(string tytul, string autor, int rok_wydania, string gatunek, int liczba_stron,
				   string wydawnictwo, string ISBN, string opis)
	{
		this.tytul = tytul;
		this.autor = autor;
		this.rok_wydania = rok_wydania;
		this.gatunek = gatunek;
		this.liczba_stron = liczba_stron;
		this.wydawnictwo = wydawnictwo;
		this.ISBN = ISBN;
		this.opis = opis;
		recenzje = new List<string>();
		wypozyczona = false;
	}
	public void WypiszInformacje()
	{
		Console.WriteLine("Ksiazka: " + tytul + " autor: " + autor + " rok wydania: " + rok_wydania);
		Console.WriteLine("Gatunek: " + gatunek + ", Stron: " + liczba_stron + ", Wydawnictwo: " + wydawnictwo);
		Console.WriteLine("ISBN: " + ISBN);
		Console.WriteLine("Opis: " + opis);
	}

	public void Wypozycz()
	{
			wypozyczona = true;
			Console.WriteLine("wypozyczyles ksiazke: " + tytul );
	}

	public void Przeczytaj()
	{
		Console.WriteLine("Czytasz ksiazke: " + tytul);
	}

	public void DodajDoListy(string lista)
	{
		Console.WriteLine("Ksiazka '" + tytul + "' zostala dodana do listy: " + lista);
	}

	public void DodajRecenzje(string recenzja)
	{
		recenzje.Add(recenzja);
		Console.WriteLine("Dodano recenzje: " + recenzja);
	}
}

