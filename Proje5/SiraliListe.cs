
using System;
using System.Collections;

public class SiraliListe : IEnumerable
{
    private object?[] anahtarlar;
    private object?[] degerler;
    private int sayac;

    public SiraliListe()
    {
        anahtarlar = new object?[4];
        degerler = new object?[4];
        sayac = 0;
    }

    // ElemanSayisi
    public int ElemanSayisi
    {
        get { return sayac; }
    }

    // Anahtarlar
    public object?[] Anahtarlar
    {
        get
        {
            object?[] sonuc = new object?[sayac];

            for (int i = 0; i < sayac; i++)
                sonuc[i] = anahtarlar[i];

            return sonuc;
        }
    }

    // Degerler
    public object?[] Degerler
    {
        get
        {
            object?[] sonuc = new object?[sayac];

            for (int i = 0; i < sayac; i++)
                sonuc[i] = degerler[i];

            return sonuc;
        }
    }

    // Ekle
    public void Ekle(object anahtar, object? deger)
    {
        if (anahtar == null)
            throw new ArgumentNullException();

        int indeks = 0;

        while (indeks < sayac &&
            ((IComparable)anahtarlar[indeks]!)
            .CompareTo(anahtar) < 0)
        {
            indeks++;
        }

        if (indeks < sayac &&
            ((IComparable)anahtarlar[indeks]!)
            .CompareTo(anahtar) == 0)
        {
            throw new ArgumentException("Anahtar zaten mevcut.");
        }

        if (sayac == anahtarlar.Length)
        {
            object?[] yeniAnahtarlar =
                new object?[anahtarlar.Length * 2];

            object?[] yeniDegerler =
                new object?[degerler.Length * 2];

            for (int i = 0; i < sayac; i++)
            {
                yeniAnahtarlar[i] = anahtarlar[i];
                yeniDegerler[i] = degerler[i];
            }

            anahtarlar = yeniAnahtarlar;
            degerler = yeniDegerler;
        }

        for (int i = sayac; i > indeks; i--)
        {
            anahtarlar[i] = anahtarlar[i - 1];
            degerler[i] = degerler[i - 1];
        }

        anahtarlar[indeks] = anahtar;
        degerler[indeks] = deger;
        sayac++;
    }

    // Sil - Anahtara göre
    public void Sil(object anahtar)
    {
        if (anahtar == null)
            throw new ArgumentNullException();

        for (int i = 0; i < sayac; i++)
        {
            if (((IComparable)anahtarlar[i]!)
                .CompareTo(anahtar) == 0)
            {
                Sil(i);
                return;
            }
        }
    }

    // Sil - İndekse göre (RemoveAt)
    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= sayac)
            throw new ArgumentOutOfRangeException();

        for (int i = indeks; i < sayac - 1; i++)
        {
            anahtarlar[i] = anahtarlar[i + 1];
            degerler[i] = degerler[i + 1];
        }

        sayac--;

        anahtarlar[sayac] = null;
        degerler[sayac] = null;
    }

    // HashUret
    public int HashUret(object anahtar)
    {
        if (anahtar == null)
            throw new ArgumentNullException();

        return anahtar.GetHashCode();
    }

    // Temizle
    public void Temizle()
    {
        for (int i = 0; i < sayac; i++)
        {
            anahtarlar[i] = null;
            degerler[i] = null;
        }

        sayac = 0;
    }

    // Nümeratör
    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < sayac; i++)
        {
            yield return new DictionaryEntry(
                anahtarlar[i]!,
                degerler[i]
            );
        }
    }
}
