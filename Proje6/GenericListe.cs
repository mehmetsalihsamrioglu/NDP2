using System.Collections;

public class GenericListe<T> : IEnumerable<T>
{
    private T[] elemanlar;
    private int sayac;

    public GenericListe()
    {
        elemanlar = new T[4];
        sayac = 0;
    }

    // ElemanSayisi
    public int ElemanSayisi
    {
        get { return sayac; }
    }

    // Ekle (Add)
    public void Ekle(T eleman)
    {
        if (sayac == elemanlar.Length)
        {
            T[] yeniDizi = new T[elemanlar.Length * 2];

            for (int i = 0; i < sayac; i++)
                yeniDizi[i] = elemanlar[i];

            elemanlar = yeniDizi;
        }

        elemanlar[sayac] = eleman;
        sayac++;
    }

    // Ekle (Insert)
    public void Ekle(int indeks, T eleman)
    {
        if (indeks < 0 || indeks > sayac)
            throw new ArgumentOutOfRangeException();

        if (sayac == elemanlar.Length)
        {
            T[] yeniDizi = new T[elemanlar.Length * 2];

            for (int i = 0; i < sayac; i++)
                yeniDizi[i] = elemanlar[i];

            elemanlar = yeniDizi;
        }

        for (int i = sayac; i > indeks; i--)
            elemanlar[i] = elemanlar[i - 1];

        elemanlar[indeks] = eleman;
        sayac++;
    }

    // Sil (Remove) - Değere göre siler
    public bool Sil(T eleman)
    {
        int indeks = Bul(eleman);

        if (indeks == -1)
            return false;

        Sil(indeks: indeks);
        return true;
    }

    // Sil (RemoveAt) - İndekse göre siler
    public void Sil(int indeks)
    {
        if (indeks < 0 || indeks >= sayac)
            throw new ArgumentOutOfRangeException(nameof(indeks));

        for (int i = indeks; i < sayac - 1; i++)
            elemanlar[i] = elemanlar[i + 1];

        sayac--;
        elemanlar[sayac] = default!;
    }

    // VarMi (Contains)
    public bool VarMi(T eleman)
    {
        return Bul(eleman) != -1;
    }

    // Bul (IndexOf)
    public int Bul(T eleman)
    {
        for (int i = 0; i < sayac; i++)
        {
            if (EqualityComparer<T>.Default.Equals(
                elemanlar[i], eleman))
                return i;
        }

        return -1;
    }

    // Temizle (Clear)
    public void Temizle()
    {
        for (int i = 0; i < sayac; i++)
            elemanlar[i] = default!;

        sayac = 0;
    }

    // Sirala (Sort)
    public void Sirala()
    {
        for (int i = 0; i < sayac - 1; i++)
        {
            int enKucuk = i;

            for (int j = i + 1; j < sayac; j++)
            {
                if (Comparer<T>.Default.Compare(
                    elemanlar[j], elemanlar[enKucuk]) < 0)
                {
                    enKucuk = j;
                }
            }

            T gecici = elemanlar[i];
            elemanlar[i] = elemanlar[enKucuk];
            elemanlar[enKucuk] = gecici;
        }
    }

    // TersCevir (Reverse)
    public void TersCevir()
    {
        int sol = 0;
        int sag = sayac - 1;

        while (sol < sag)
        {
            T gecici = elemanlar[sol];
            elemanlar[sol] = elemanlar[sag];
            elemanlar[sag] = gecici;

            sol++;
            sag--;
        }
    }

    // Endeksleyici
    public T this[int indeks]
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
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < sayac; i++)
            yield return elemanlar[i];
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
