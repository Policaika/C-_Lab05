namespace BMSTU;

class MyList<T> : IEnumerable<T>
{
    T[] data;
    int count { get; private set; }
    int Length { get; private set; }
    MyList(int a)
    {
        Length = a;
        data = new T[a];
        count = 0;
    }

    void Add(T toadd)
    {
        if(Length == count) 
        {
            T[] temp_data = new T[Length * 2];
            for(int i = 0; i<Length; ++i)
            {
                temp_data[i] = data[i];
            }
            Length *= 2;
            data = temp_data;
        }

        data[count] = toadd;
        ++count;
    }

    T this[int index]
    {
        get => data[index];
        set => data[index] = value;
    }

    IEnumerable<T> GetEnumerator()
    {
        for(int i = 0; i<Length; ++i)
        {
            yield return data[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}