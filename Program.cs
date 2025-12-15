using System;
using System.Collections.Generic;

namespace task8
{
    public class MyArrayList<T>
    {
        private T[] elementData;
        private int size;

        public MyArrayList()
        {
            elementData = new T[10];
            size = 0;
        }

        public MyArrayList(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Input array cannot be null");

            size = a.Length;
            elementData = new T[Math.Max(size, 10)];
            Array.Copy(a, elementData, size);
        }

        public MyArrayList(int capacity)
        {
            if (capacity < 0)
                throw new ArgumentException("Capacity cannot be negative", nameof(capacity));

            elementData = new T[capacity];
            size = 0;
        }

        public void Add(T e)
        {
            EnsureCapacity(size + 1);
            elementData[size++] = e;
        }

        public void AddAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Input array cannot be null");

            EnsureCapacity(size + a.Length);
            Array.Copy(a, 0, elementData, size, a.Length);
            size += a.Length;
        }

        public void Clear()
        {
            Array.Clear(elementData, 0, size);
            size = 0;
        }

        public bool Contains(object o)
        {
            if (o is T item)
            {
                return IndexOf(item) >= 0;
            }
            return false;
        }

        public bool ContainsAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Input array cannot be null");

            foreach (var item in a)
            {
                if (IndexOf(item) < 0)
                    return false;
            }
            return true;
        }

        public bool IsEmpty() => size == 0;

        public bool Remove(object o)
        {
            if (!(o is T item))
                return false;

            int index = IndexOf(item);
            if (index >= 0)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }

        public void RemoveAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Input array cannot be null");

            foreach (var item in a)
            {
                int index;
                while ((index = IndexOf(item)) >= 0)
                {
                    RemoveAt(index);
                }
            }
        }

        public void RetainAll(T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Input array cannot be null");

            var retainSet = new HashSet<T>(a);

            int writeIndex = 0;
            for (int readIndex = 0; readIndex < size; readIndex++)
            {
                if (retainSet.Contains(elementData[readIndex]))
                {
                    elementData[writeIndex++] = elementData[readIndex];
                }
            }

            if (writeIndex < size)
            {
                Array.Clear(elementData, writeIndex, size - writeIndex);
                size = writeIndex;
            }
        }

        public int Size() => size;

        public T[] ToArray()
        {
            T[] result = new T[size];
            Array.Copy(elementData, result, size);
            return result;
        }

        public T[] ToArray(T[] a)
        {
            if (a == null)
                return ToArray();

            if (a.Length < size)
            {
                return ToArray();
            }

            Array.Copy(elementData, a, size);

            if (a.Length > size)
            {
                a[size] = default(T);
            }

            return a;
        }

        public void Add(int index, T e)
        {
            CheckIndexForAdd(index);
            EnsureCapacity(size + 1);

            if (index < size)
            {
                Array.Copy(elementData, index, elementData, index + 1, size - index);
            }

            elementData[index] = e;
            size++;
        }

        public void AddAll(int index, T[] a)
        {
            if (a == null)
                throw new ArgumentNullException(nameof(a), "Input array cannot be null");

            CheckIndexForAdd(index);

            int numNew = a.Length;
            EnsureCapacity(size + numNew);

            if (index < size)
            {
                Array.Copy(elementData, index, elementData, index + numNew, size - index);
            }

            Array.Copy(a, 0, elementData, index, numNew);
            size += numNew;
        }

        public T Get(int index)
        {
            CheckIndex(index);
            return elementData[index];
        }

        public int IndexOf(object o)
        {
            if (!(o is T item))
                return -1;

            for (int i = 0; i < size; i++)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                    return i;
            }
            return -1;
        }

        public int LastIndexOf(object o)
        {
            if (!(o is T item))
                return -1;

            for (int i = size - 1; i >= 0; i--)
            {
                if (EqualityComparer<T>.Default.Equals(elementData[i], item))
                    return i;
            }
            return -1;
        }

        public T RemoveAt(int index)
        {
            CheckIndex(index);

            T oldValue = elementData[index];

            int numMoved = size - index - 1;
            if (numMoved > 0)
            {
                Array.Copy(elementData, index + 1, elementData, index, numMoved);
            }

            elementData[--size] = default(T);

            return oldValue;
        }

        public T Set(int index, T e)
        {
            CheckIndex(index);

            T oldValue = elementData[index];
            elementData[index] = e;
            return oldValue;
        }

        public T[] SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || toIndex > size || fromIndex > toIndex)
                throw new ArgumentOutOfRangeException($"Invalid range: fromIndex={fromIndex}, toIndex={toIndex}, size={size}");

            int length = toIndex - fromIndex;
            T[] result = new T[length];
            Array.Copy(elementData, fromIndex, result, 0, length);
            return result;
        }

        private void EnsureCapacity(int minCapacity)
        {
            if (minCapacity > elementData.Length)
            {
                int newCapacity = elementData.Length * 3 / 2 + 1;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;

                T[] newArray = new T[newCapacity];
                Array.Copy(elementData, newArray, size);
                elementData = newArray;
            }
        }

        private void CheckIndex(int index)
        {
            if (index < 0 || index >= size)
                throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is out of range. Size is {size}");
        }

        private void CheckIndexForAdd(int index)
        {
            if (index < 0 || index > size)
                throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is out of range for add operation. Size is {size}");
        }

        public int Capacity => elementData.Length;
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Тестирование MyArrayList");
                
                Console.WriteLine("\n1. Создание пустого списка:");
                var list1 = new MyArrayList<int>();
                Console.WriteLine($"Размер: {list1.Size()}, Пустой: {list1.IsEmpty()}");

                Console.WriteLine("\n2. Добавление элементов:");
                for (int i = 1; i <= 5; i++)
                {
                    list1.Add(i * 10);
                }
                Console.WriteLine($"Размер: {list1.Size()}, Элементы: [{string.Join(", ", list1.ToArray())}]");

                Console.WriteLine("\n3. Добавление элемента по индексу 2:");
                list1.Add(2, 25);
                Console.WriteLine($"Элементы: [{string.Join(", ", list1.ToArray())}]");

                Console.WriteLine("\n4. Получение и замена элемента:");
                Console.WriteLine($"Элемент по индексу 3: {list1.Get(3)}");
                int oldValue = list1.Set(3, 99);
                Console.WriteLine($"Заменен {oldValue} на 99: [{string.Join(", ", list1.ToArray())}]");

                Console.WriteLine("\n5. Поиск элементов:");
                Console.WriteLine($"Индекс 25: {list1.IndexOf(25)}");
                Console.WriteLine($"Содержит 40: {list1.Contains(40)}");
                Console.WriteLine($"Содержит 100: {list1.Contains(100)}");

                Console.WriteLine("\n6. Удаление элементов:");
                Console.WriteLine($"Удаление по индексу 1: {list1.RemoveAt(1)}");
                Console.WriteLine($"Элементы: [{string.Join(", ", list1.ToArray())}]");

                Console.WriteLine($"Удаление значения 99: {list1.Remove(99)}");
                Console.WriteLine($"Элементы: [{string.Join(", ", list1.ToArray())}]");

                Console.WriteLine("\n7. Создание из массива:");
                string[] strings = { "Apple", "Banana", "Cherry" };
                var list2 = new MyArrayList<string>(strings);
                Console.WriteLine($"Список строк: [{string.Join(", ", list2.ToArray())}]");

                Console.WriteLine("\n8. Добавление массива:");
                list2.AddAll(new string[] { "Date", "Elderberry" });
                Console.WriteLine($"После добавления: [{string.Join(", ", list2.ToArray())}]");

                Console.WriteLine("\n9. Получение подсписка:");
                var sublist = list2.SubList(1, 4);
                Console.WriteLine($"Sublist(1, 4): [{string.Join(", ", sublist)}]");

                Console.WriteLine("\n10. Оставление только указанных элементов:");
                list2.RetainAll(new string[] { "Banana", "Date" });
                Console.WriteLine($"После RetainAll: [{string.Join(", ", list2.ToArray())}]");

                Console.WriteLine("\n11. Очистка списка:");
                list2.Clear();
                Console.WriteLine($"Размер после Clear: {list2.Size()}, Пустой: {list2.IsEmpty()}");

                Console.WriteLine("\n12. Тест обработки ошибок:");
                try
                {
                    list1.Get(100);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine($"Ошибка при получении по индексу 100: {ex.Message}");
                }

                try
                {
                    new MyArrayList<int>(-5);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Ошибка при создании с отрицательной емкостью: {ex.Message}");
                }

                Console.WriteLine("\nВсе тесты завершены успешно");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Неожиданная ошибка: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода");
            Console.ReadKey();
        }
    }
}