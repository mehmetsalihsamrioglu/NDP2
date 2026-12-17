
using System;
using System.Collections;

public class Kuyruk : IEnumerable
{
    private object?[] elemanlar;
    private int sayac;

    public Kuyruk()
    {
        elemanlar = new object?[4];
        sayac = 0;
    }

    // ElemanSayisi
    public int ElemanSayisi
    {
        get { return sayac; }
    }

    // KuyrugaGir
    public void KuyrugaGir(object? eleman)
    {
        if (sayac == elemanlar.Length)
        {
            object?[] yeniDizi =
                new object?[elemanlar.Length * 2];

            for (int i = 0; i < sayac; i++)
                yeniDizi[i] = elemanlar[i];

            elemanlar = yeniDizi;
        }

        elemanlar[sayac] = eleman;
        sayac++;
    }

    // KuyruktanCik
    public object? KuyruktanCik()
    {
        if (sayac == 0)
            throw new InvalidOperationException();

        object? eleman = elemanlar[0];

        for (int i = 0; i < sayac - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        sayac--;
        elemanlar[sayac] = null;

        return eleman;
    }

    // Bak
    public object? Bak()
    {
        if (sayac == 0)
            throw new InvalidOperationException();

        return elemanlar[0];
    }

    // Temizle
    public void Temizle()
    {
        for (int i = 0; i < sayac; i++)
            elemanlar[i] = null;

        sayac = 0;
    }

    // Diziye
    public object?[] Diziye()
    {
        object?[] yeniDizi = new object?[sayac];

        for (int i = 0; i < sayac; i++)
            yeniDizi[i] = elemanlar[i];

        return yeniDizi;
    }

    // Nümeratör
    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < sayac; i++)
            yield return elemanlar[i];
    }
}
