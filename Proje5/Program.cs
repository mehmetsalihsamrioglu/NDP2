
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        SiraliListe liste = new();

        liste.Ekle(30, "Mehmet");
        liste.Ekle(10, "Ali");
        liste.Ekle(20, "Ayse");

        Console.WriteLine("Eleman sayisi: " +
            liste.ElemanSayisi);

        Console.WriteLine("Anahtarlar:");

        foreach (object? anahtar in liste.Anahtarlar)
            Console.WriteLine(anahtar);

        Console.WriteLine("Degerler:");

        foreach (object? deger in liste.Degerler)
            Console.WriteLine(deger);

        Console.WriteLine("Hash degeri: " +
            liste.HashUret(10));

        Console.WriteLine("Liste:");

        foreach (DictionaryEntry eleman in liste)
        {
            Console.WriteLine(
                eleman.Key + " : " + eleman.Value);
        }

        liste.Sil((object)20);

        Console.WriteLine("Silme sonrasi: " +
            liste.ElemanSayisi);

        liste.Sil(0);

        Console.WriteLine("Indeksle silme sonrasi: " +
            liste.ElemanSayisi);

        liste.Temizle();

        Console.WriteLine("Temizleme sonrasi: " +
            liste.ElemanSayisi);
    }
}
