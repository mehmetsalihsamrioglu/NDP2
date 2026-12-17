using System.Collections;

class Program
{
    static void Main()
    {
        HashTablo tablo = new();

        tablo.Ekle("Ali", 100);
        tablo.Ekle("Ayse", 200);
        tablo.Ekle("Mehmet", 300);

        Console.WriteLine("Eleman sayisi: " +
            tablo.ElemanSayisi);

        Console.WriteLine("Hash degeri: " +
            tablo.HashUret("Ali"));

        Console.WriteLine("Anahtarlar:");

        foreach (object? anahtar in tablo.Anahtarlar)
        {
            Console.WriteLine(anahtar);
        }

        Console.WriteLine("Degerler:");

        foreach (object? deger in tablo.Degerler)
        {
            Console.WriteLine(deger);
        }

        Console.WriteLine("Hash tablo elemanlari:");

        foreach (DictionaryEntry eleman in tablo)
        {
            Console.WriteLine(
                eleman.Key + " : " + eleman.Value);
        }

        tablo.Sil("Ali");

        Console.WriteLine("Silme sonrasi eleman sayisi: " +
            tablo.ElemanSayisi);

        tablo.Temizle();

        Console.WriteLine("Temizleme sonrasi eleman sayisi: " +
            tablo.ElemanSayisi);
    }
}
