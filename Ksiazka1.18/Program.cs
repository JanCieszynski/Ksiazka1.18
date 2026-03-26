class Program
{
	static void Main(string[] args)
	{
		ksiazka ksiazka1 = new ksiazka("Llka","Boleslaw prus",1962,"dramat",770,"nowaera","1234565424234","Lektura szkolna");
		ksiazka1.WypiszInformacje();
		ksiazka1.Wypozycz();
		ksiazka1.Przeczytaj();
		ksiazka1.DodajDoListy("Do przeczytania");
		ksiazka1.DodajRecenzje("straszny syf");
	}
}