namespace BadSortGenerator;

class Program
{
    static void Main(string[] args)
    {
        List<int> array = new List<int>(32768);
        array = CreateArray(array);
        string filaPath = "/Users/arsenuifedorovtsev/Desktop/2 year/C#/algos/Sort/Array.txt";
        File.WriteAllText(filaPath,string.Join(" ", array));
    }

    static List<int> CreateArray(List<int> list)
    {
        int size = 32768;
        var v = new List<int>(size); 
        
        // 1. Инициализация (Аналогично: v заполняется 'gas')
        int gas = size - 1;
        for (int i = 0; i < size; i++)
        {
            v.Add(gas);
        }

        // 2. Создание временного списка индексов (0, 1, 2, ..., size-1)
        var tmp = Enumerable.Range(0, size).ToList();

        // Переменные для логики "убийцы"
        int candidate = 0;
        int num_solid = 0;

        // 3. Сортировка tmp с компаратором, который изменяет v
        // NOTE: Используем List<T>.Sort() и лямбду для воспроизведения логики C++
        tmp.Sort((x, y) =>
        {
            // Эта логика полностью воспроизводит компаратор make_killer:
            // 1. Назначение новых "малых" значений (num_solid)
            if (v[x] == gas && v[y] == gas)
            {
                // Это "взлом" QuickSort: один из элементов получает наименьшее значение
                if (x == candidate) v[x] = num_solid++;
                else v[y] = num_solid++;
            }

            // 2. Обновление "кандидата"
            // candidate - это элемент, который еще не "солидифицирован" (равен gas)
            if (v[x] == gas) candidate = x;
            else if (v[y] == gas) candidate = y;

            // 3. Фактическое сравнение, которое управляет сортировкой tmp
            // Мы сортируем tmp по значениям, которые мы сами изменяем в v
            return v[x].CompareTo(v[y]);
        });

        // Вектор v теперь содержит последовательность худшего случая
        return v;
    }
}