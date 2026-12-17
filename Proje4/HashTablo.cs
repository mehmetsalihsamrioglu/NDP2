using System.Collections;

public class HashTablo : IEnumerable
{
    private object?[] anahtarlar;
    private object?[] degerler;
    private bool[] silindi;
    private int sayac;

    public HashTablo()
    {
        anahtarlar = new object?[11];
        degerler = new object?[11];
        silindi = new bool[11];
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
            int s = 0;

            for (int i = 0; i < anahtarlar.Length; i++)
            {
                if (anahtarlar[i] != null)
                {
                    sonuc[s] = anahtarlar[i];
                    s++;
                }
            }

            return sonuc;
        }
    }

    // Degerler
    public object?[] Degerler
    {
        get
        {
            object?[] sonuc = new object?[sayac];
            int s = 0;

            for (int i = 0; i < degerler.Length; i++)
            {
                if (anahtarlar[i] != null)
                {
                    sonuc[s] = degerler[i];
                    s++;
                }
            }

            return sonuc;
        }
    }

    // HashUret
    public int HashUret(object anahtar)
    {
        return (anahtar.GetHashCode() & 0x7fffffff)
               % anahtarlar.Length;
    }

    // Ekle
    public void Ekle(object anahtar, object? deger)
    {
        if (anahtar == null)
            throw new ArgumentNullException();

        int indeks = HashUret(anahtar);

        for (int i = 0; i < anahtarlar.Length; i++)
        {
            int kontrol = (indeks + i) % anahtarlar.Length;

            if (anahtarlar[kontrol] != null &&
                anahtarlar[kontrol]!.Equals(anahtar))
            {
                degerler[kontrol] = deger;
                return;
            }

            if (anahtarlar[kontrol] == null)
            {
                anahtarlar[kontrol] = anahtar;
                degerler[kontrol] = deger;
                silindi[kontrol] = false;
                sayac++;
                return;
            }
        }

        throw new InvalidOperationException("Hash tablo dolu.");
    }

    // Sil
    public void Sil(object anahtar)
    {
        if (anahtar == null)
            throw new ArgumentNullException();

        int indeks = HashUret(anahtar);

        for (int i = 0; i < anahtarlar.Length; i++)
        {
            int kontrol = (indeks + i) % anahtarlar.Length;

            if (anahtarlar[kontrol] != null &&
                anahtarlar[kontrol]!.Equals(anahtar))
            {
                anahtarlar[kontrol] = null;
                degerler[kontrol] = null;
                silindi[kontrol] = true;
                sayac--;
                return;
            }

            if (anahtarlar[kontrol] == null &&
                !silindi[kontrol])
                return;
        }
    }

    // Temizle
    public void Temizle()
    {
        for (int i = 0; i < anahtarlar.Length; i++)
        {
            anahtarlar[i] = null;
            degerler[i] = null;
            silindi[i] = false;
        }

        sayac = 0;
    }

    // Nümeratör
    public IEnumerator GetEnumerator()
    {
        for (int i = 0; i < anahtarlar.Length; i++)
        {
            if (anahtarlar[i] != null)
            {
                yield return new DictionaryEntry(
                    anahtarlar[i]!,
                    degerler[i]
                );
            }
        }
    }
}
