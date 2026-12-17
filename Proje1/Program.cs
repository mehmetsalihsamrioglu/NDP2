class Program
{
    static void Main()
    {
        DiziListe liste = new();

        liste.SonaEkle(30);
        liste.SonaEkle(10);
        liste.SonaEkle(40);
        liste.ArayaEkle(1, 20);

        Console.WriteLine("Eleman sayisi: " +
            liste.ElemanSayisi);

        Console.WriteLine("Liste:");

        foreach (object eleman in liste)
        {
            Console.WriteLine(eleman);
        }

        Console.WriteLine("10 var mi: " + liste.VarMi(10));

        Console.WriteLine("40'in indeksi: " + liste.Bul(40));

        liste.Sil((object)10);

        liste.Sirala();

        Console.WriteLine("Siralanmis liste:");

        foreach (object eleman in liste)
        {
            Console.WriteLine(eleman);
        }

        liste.TersCevir();

        Console.WriteLine("Ters liste:");

        foreach (object eleman in liste)
        {
            Console.WriteLine(eleman);
        }

        liste.Temizle();

        Console.WriteLine("Son eleman sayisi: " +
            liste.ElemanSayisi);
    }
}
