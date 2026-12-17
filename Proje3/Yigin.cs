
using System;
using System.Collections;

public class Yigin : IEnumerable
{
    private object?[] elemanlar;
    private int sayac;

    public Yigin()
    {
        elemanlar = new object?[4];
        sayac = 0;
    }

    // ElemanSayisi
    public int ElemanSayisi
    {
        get { return sayac; }
    }

    // Doldur (Push)
    public void Doldur(object? eleman)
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

    // Cek (Pop)
    public object? Cek()
    {
        if (sayac == 0)
            throw new InvalidOperationException();

        sayac--;

        object? eleman = elemanlar[sayac];
        elemanlar[sayac] = null;

        return eleman;
    }

    // Bak (Peek)
    public object? Bak()
    {
        if (sayac == 0)
            throw new InvalidOperationException();

        return elemanlar[sayac - 1];
    }

    // Temizle (Clear)
    public void Temizle()
    {
        for (int i = 0; i < sayac; i++)
            elemanlar[i] = null;

        sayac = 0;
    }

    // Diziye (ToArray)
    public object?[] Diziye()
    {
        object?[] yeniDizi = new object?[sayac];

        for (int i = 0; i < sayac; i++)
            yeniDizi[i] = elemanlar[sayac - 1 - i];

        return yeniDizi;
    }

    // Nümeratör
    public IEnumerator GetEnumerator()
    {
        for (int i = sayac - 1; i >= 0; i--)
            yield return elemanlar[i];
    }
}
