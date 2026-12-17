
using System;
using System.Collections;

public class DiziListe : IEnumerable
{
    private object[] elemanlar;
    private int sayac;

    // Kurucu
    public DiziListe()
    {
        elemanlar = new object[4];
        sayac = 0;
    }

    // ElemanSayisi
    public int ElemanSayisi
    {
        get { return sayac; }
    }

    // SonaEkle
    public void SonaEkle(object eleman)
    {
        if (sayac == elemanlar.Length)
        {
            object[] yeniDizi = new object[elemanlar.Length * 2];

            for (int i = 0; i < sayac; i++)
                yeniDizi[i] = elemanlar[i];

            elemanlar = yeniDizi;
        }

        elemanlar[sayac] = eleman;
        sayac++;
    }

    // ArayaEkle
    public void ArayaEkle(int indeks, object eleman)
    {
        if (indeks < 0 || indeks > sayac)
            throw new ArgumentOutOfRangeException();

        if (sayac == elemanlar.Length)
        {
            object[] yeniDizi = new object[elemanlar.Length * 2];

            for (int i = 0; i < sayac; i++)
                yeniDizi[i] = elemanlar[i];

            elemanlar = yeniDizi;
        }

        for (int i = sayac; i > indeks; i--)
            elemanlar[i] = elemanlar[i - 1];

        elemanlar[indeks] = eleman;
        sayac++;
    }

    // Sil - Eleman silme
    public bool Sil(object eleman)
    {
        int indeks = Bul(eleman);

        if (indeks == -1)
            return false;

        Sil(indeks);
        return true;
    }

    // Sil - İndekse göre silme
    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= sayac)
            throw new ArgumentOutOfRangeException();

        for (int i = indeks; i < sayac - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        sayac--;
        elemanlar[sayac] = null;
    }

    // Var mı
    public bool VarMi(object eleman)
    {
        return Bul(eleman) != -1;
    }

    // Bul
    public int Bul(object eleman)
    {
        for (int i = 0; i < sayac; i++)
        {
            if (object.Equals(elemanlar[i], eleman))
                return i;
        }

        return -1;
    }

    // Temizle
    public void Temizle()
    {
        for (int i = 0; i < sayac; i++)
            elemanlar[i] = null;

        sayac = 0;
    }

    // Sırala
    public void Sirala()
    {
        for (int i = 0; i < sayac - 1; i++)
        {
            int enKucuk = i;

            for (int j = i + 1; j < sayac; j++)
            {
                if (((IComparable)elemanlar[j])
                    .CompareTo(elemanlar[enKucuk]) < 0)
                {
                    enKucuk = j;
                }
            }

            object gecici = elemanlar[i];
            elemanlar[i] = elemanlar[enKucuk];
            elemanlar[enKucuk] = gecici;
        }
    }

    // TersCevir
    public void TersCevir()
    {
        int sol = 0;
        int sag = sayac - 1;

        while (sol < sag)
        {
            object gecici = elemanlar[sol];
            elemanlar[sol] = elemanlar[sag];
            elemanlar[sag] = gecici;

            sol++;
            sag--;
        }
    }

    // Endeksleyici
    public object this[int indeks]
    {
        get
        {
            if (indeks < 0 || indeks >= sayac)
                throw new ArgumentOutOfRangeException();

            return elemanlar[indeks];
        }

        set
        {
            if (indeks < 0 || indeks >= sayac)
                throw new ArgumentOutOfRangeException();

            elemanlar[indeks] = value;
        }
    }

    // Nümeratör
    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < sayac; i++)
            yield return elemanlar[i];
    }
}
