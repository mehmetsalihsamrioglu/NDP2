class Program
{
    static void Main()
    {
        Yigin yigin = new();

        yigin.Doldur(10);
        yigin.Doldur(20);
        yigin.Doldur(30);

        Console.WriteLine("Eleman sayisi: " +
            yigin.ElemanSayisi);

        Console.WriteLine("En ustteki eleman: " +
            yigin.Bak());

        yigin.Cek();

        Console.WriteLine("Yigindaki elemanlar:");

        foreach (object? eleman in yigin)
        {
            Console.WriteLine(eleman);
        }

        Console.WriteLine("Diziye:");

        object?[] dizi = yigin.Diziye();

        foreach (object? eleman in dizi)
        {
            Console.WriteLine(eleman);
        }

        yigin.Temizle();

        Console.WriteLine("Son eleman sayisi: " +
            yigin.ElemanSayisi);
    }
}
