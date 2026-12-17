class Program
{
    static void Main()
    {
        Kuyruk kuyruk = new();

        kuyruk.KuyrugaGir(10);
        kuyruk.KuyrugaGir(20);
        kuyruk.KuyrugaGir(30);

        Console.WriteLine("Eleman sayisi: " + kuyruk.ElemanSayisi);

        Console.WriteLine("Bastaki eleman: " +kuyruk.Bak());  

        kuyruk.KuyruktanCik();

        Console.WriteLine("Kuyruktaki elemanlar:");

        foreach (object? eleman in kuyruk)
        {
            Console.WriteLine(eleman);
        }

        Console.WriteLine("Diziye:");

        object?[] dizi = kuyruk.Diziye();

        foreach (object? eleman in dizi)
        {
            Console.WriteLine(eleman);
        }

        kuyruk.Temizle();

        Console.WriteLine("Son eleman sayisi: " +
            kuyruk.ElemanSayisi);
    }
}
