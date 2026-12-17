
using System;

class Program
{
    static void Main()
    {
        GenericListe<int> liste = new();

        liste.Ekle(30);
        liste.Ekle(10);
        liste.Ekle(40);
        liste.Ekle(1, 20);

        Console.WriteLine("Eleman sayisi: " +
            liste.ElemanSayisi);

        Console.WriteLine("Liste:");

        foreach (int eleman in liste)
            Console.WriteLine(eleman);

        Console.WriteLine("20 var mi: " +
            liste.VarMi(20));

        Console.WriteLine("40'in indeksi: " +
            liste.Bul(40));

        liste.Sil(eleman: 10);

        liste.Sirala();

        Console.WriteLine("Siralanmis liste:");

        foreach (int eleman in liste)
            Console.WriteLine(eleman);

        liste.TersCevir();

        Console.WriteLine("Ters liste:");

        foreach (int eleman in liste)
            Console.WriteLine(eleman);

        liste.Temizle();

        Console.WriteLine("Son eleman sayisi: " +
            liste.ElemanSayisi);
    }
}
