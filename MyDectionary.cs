using System.IO.Compression;

namespace BMSTU;

class MyDictionary<Tkey,TValue>
{
    KeyValuePair<TKey, TValue>[] pairs = new KeyValuePair<TKey, TValue>[4];
    int count { get; private set; }
    void Find(TKey key)
    {
        for (int i = 0; i < count; i++)
        {
            if (EqualityComparer<TKey>.Default.Equals(pairs[i].Key, key))
            {
                return i;
            }
        }
    }

    public void Add(TKey key, TValue value)
    {
        if (count == pairs.Length)
        {
            KeyValuePair<TKey, TValue>[] newPairs =
                new KeyValuePair<TKey, TValue>[pairs.Length * 2];

            for (int i = 0; i < count; i++)
                newPairs[i] = pairs[i];

            pairs = newPairs;
        }

        pairs[count] = new KeyValuePair<TKey, TValue>(key, value);

        count++;
    }

    TValue this[Tkey index]
    {
        get
        {
            int i = Find(key);
            return i < 0 ? throw new KeyNotFoundException() : pairs[i].Value;
        }
        set
        {
            int i = Find(key);
            if (i < 0) Add(key, value);
            else pairs[i] = new(key, value);
        }
    }

    public KeyValuePair<TKey, TValue> GetAt(int index) => index >= 0 && index < count
        ? pairs[index] : throw new ArgumentOutOfRangeException(nameof(index));

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        for (int i = 0; i < count; i++) 
        {
            yield return pairs[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}