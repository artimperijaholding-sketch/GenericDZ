using System.Numerics;

namespace DZ
{
    internal class Program
    {
        static T Max<T>(T a, T b, T c) where T : IComparable<T>
        {
            return a.CompareTo(b) > 0 ? a : b.CompareTo(c) > 0 ? b : c;
        }
        static T Min<T>(T a, T b, T c) where T : IComparable<T>
        {
            return a.CompareTo(b) < 0 ? a : b.CompareTo(c) < 0 ? b : c;
        }
        static T SumArr<T>(T[] arr) where T : INumber<T>
        {
            T sum = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            return sum;
        }
        static void PrintFilterCriteria<T>(T[]arr,Predicate<T> crit1,Predicate<T> crit2) 
        {
            foreach (var item in arr)
            {
                if(crit1(item)&&crit2(item))
                {
                    Console.WriteLine(item+" ");
                }
            }
            
        }


        static void Main(string[] args)
        {
            #region MyStack
            //MyStack<int> stack = new MyStack<int>(5);
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);
            //stack.Push(4);
            //stack.Push(5);
            //stack.Print();
            //stack.Pop();
            //Console.WriteLine();
            //stack.Print();
            //Console.WriteLine();
            //Console.WriteLine(stack.Peek());
            #endregion
            #region Vlastivosti Max Min...
            //Console.WriteLine(Max<int>(1, 22, 3));
            //Console.WriteLine(Min<int>(1, 22, 3));
            //int [] arr = new int[] { 1, 2, 3, 4, 5, 6 };
            //Console.WriteLine(SumArr(arr));
            #endregion
            #region MyQueue
            //MyQueue<int> queue = new MyQueue<int>(5);
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);
            //queue.Enqueue(4);
            //queue.Enqueue(5);
            //Console.WriteLine(queue.Count);
            //queue.Print();
            //Console.WriteLine();
            //Console.WriteLine(queue.Dequeue());

            //Console.WriteLine();
            //queue.Print();
            //Console.WriteLine();
            //Console.WriteLine(queue.Peek());
            #endregion
            int[] num = { 1, 3, 5, 6, 7, -8, 9, 11, 12, 13, 14, 15, 16,-2,-10 };
            PrintFilterCriteria(num, x => x % 2 == 0, x => x >= 0);
            string [] arr = {"art","bob","car","dav","ert","fgh","ahi","hij","ijk","jkl","klm","amn","mno","nop","opq","pqr","qrs","rst","atu","tuv","uvw","vwx","wxy","xyz"};
            PrintFilterCriteria(arr, x => x.Length == 3, x => x.Contains("t"));

        }
    }
    class MyStack<T>
    {
        int Size {  get; set; }
         public int Count { get; set; }
        T[] arr;
        public MyStack(int n)
        { 
            arr = new T[n];
            Size = n;
            Count = 0;
        }
        public void  Push(T item)
        {
            if (Count < Size)
            {
                arr[Count] = item;
                Count++;
                
            }
            else
            {
                throw new Exception("Stack is full");
            }
        }
        public T Pop()
        {
            if (Count > 0)
            {
                Count--;
                T item = arr[Count];
                arr[Count] = default(T);
                return item;
                //return arr[Count];
            }
            else
            {
                throw new Exception("Stack is empty");
            }
        }
        public T Peek()
        {
            if (Count > 0)
            {
                return arr[Count - 1];
            }
            else
            {
                throw new Exception("Stack is empty");
            }
        }
        public void Print()
        {
            for (int i =0; i< Count;  i++)
            {
                Console.Write($"{arr[i]}  ");
            }
        }
    }
    class MyQueue<T>
    {
        T[] arr;
        int head;
        int tail;
        int count;
        public int Count => count;
        public  MyQueue (int n)
        {
            arr = new T[n];
            head = 0;
            tail = 0;
            count = 0;
        }
        void Resize(int newSize)
        {
            T[] newArr = new T[newSize];
            for (int i = 0; i < count; i++)
            {
                newArr[i] = arr[(head + i) % arr.Length];
            }
            arr = newArr;
            head = 0;
            tail = count;
        }
        public void Enqueue(T item)
        {
            if (count == arr.Length)
            {
                Resize(arr.Length * 2);
            }
            arr[tail] = item;
            tail = (tail + 1) % arr.Length;
            count++;
        }
        public T Dequeue()
        {
            if (count == 0)
            {
                throw new Exception("Queue is empty");
            }
            T item = arr[head];
            arr[head] = default(T);
            head = (head + 1) % arr.Length;
            count--;
            return item;
        }
        public T Peek()
        {
            if (count == 0)
            {
                throw new Exception("Queue is empty");
            }
            return arr[head];
        }
        public void Print()
        {
            for (int i = 0; i < count; i++)
            {
                Console.Write($"{arr[(head + i) % arr.Length]}  ");
            }
        }
    }

}
