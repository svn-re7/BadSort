namespace BadSortGenerator;

class Program
{
    static void Main(string[] args)
    {
        List<int> array = Enumerable.Range(0, 32768).ToList();
        string filaPath = "/Users/arsenuifedorovtsev/Desktop/2 year/C#/algos/Array.txt";
        File.WriteAllText(filaPath,string.Join(" ", array));
    }

    static List<int> CreateArray(List<int> list)
    {
        return list;
    }
}