using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

public class MyVector<T>
{
    private T[] elementData;
    private int elementCount;
    private int capacityIncrement;

    // Конструктор 1
    public MyVector(int initialCapacity, int capacityIncrement)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Начальная емкость не может быть отрицательной");

        if (capacityIncrement < 0)
            throw new ArgumentOutOfRangeException(nameof(capacityIncrement), "Приращение емкости не может быть отрицательным");

        this.elementData = new T[initialCapacity];
        this.capacityIncrement = capacityIncrement;
        this.elementCount = 0;
    }

    //2)для создания пустого вектора с начальной ёмкостью и значением приращения ёмкости по умолчанию
    public MyVector(int initialCapacity) : this(initialCapacity, 0)
    {
    }

    //3)для создания пустого вектора с начальной ёмкостью по умолчанию(10) и значением приращения ёмкости по умолчанию (0)
    public MyVector() : this(10, 0)
    {
    }

    //4) Конструктор  для создания вектора и заполнения его элементами из передаваемого массива a
    public MyVector(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        this.elementCount = a.Length;
        this.elementData = new T[elementCount];
        this.capacityIncrement = 0;
        Array.Copy(a, elementData, elementCount);
    }

    // Метод для вывода вектора в консоль
    public void Print(string message = null)
    {
        if (!string.IsNullOrEmpty(message))
            Console.Write($"{message}: ");

        Console.Write("[");
        for (int i = 0; i < elementCount; i++)
        {
            Console.Write(elementData[i]);
            if (i < elementCount - 1)
                Console.Write(", ");
        }
        Console.WriteLine("]");
    }

    // Метод для получения строкового представления вектора
    public override string ToString()
    {
        var elements = new string[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            elements[i] = elementData[i]?.ToString() ?? "null";
        }
        return $"[{string.Join(", ", elements)}] (Size: {elementCount}, Capacity: {elementData.Length})";
    }

    // 5) Метод для добавления элемента в конец вектора
    public void Add(T e)
    {
        EnsureCapacity(elementCount + 1);
        elementData[elementCount] = e;
        elementCount++;
    }

    // 6) Метод для добавления элементов из массива.
    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        EnsureCapacity(elementCount + a.Length);
        Array.Copy(a, 0, elementData, elementCount, a.Length);
        elementCount += a.Length;
    }

    // 7) Метод для удаления всех элементов из вектора.
    public void Clear()
    {
        for (int i = 0; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = 0;
    }

    // 8) Метод для проверки, находится ли указанный объект 
    public bool Contains(object o)
    {
        return IndexOf(o) != -1;
    }

    // 9) Метод для проверки, содержатся ли указанные объекты
    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        foreach (var item in a)
        {
            if (IndexOf(item) == -1)
                return false;
        }
        return true;
    }

    // 10) Метод для проверки пустоты
    public bool IsEmpty()
    {
        return elementCount == 0;
    }

    // 11) Метод для удаления указанного объекта
    public bool Remove(T o)
    {
        int index = IndexOf(o);
        if (index != -1)
        {
            RemoveAt(index);
            return true;
        }
        return false;
    }

    // 12) Метод для удаления указанных объектов
    public bool RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        for (int i = 0; i < a.Length; i++)
        {
            if (Remove(a[i]))
                modified = true;
        }
        return modified;
    }

    // 13) Метод для оставления только указанных объектов
    public bool RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));

        bool modified = false;
        var retainSet = new HashSet<T>(a);

        for (int i = elementCount - 1; i >= 0; i--)
        {
            if (!retainSet.Contains(elementData[i]))
            {
                RemoveAt(i);
                modified = true;
            }
        }
        return modified;
    }

    // 14) Метод для получения размера
    public int Size()
    {
        return elementCount;
    }

    // 15) Метод для возвращения массива объектов
    public object[] ToArray()
    {
        object[] array = new object[elementCount];
        for (int i = 0; i < elementCount; i++)
        {
            array[i] = elementData[i];
        }
        return array;
    }

    // 16) Метод для возвращения массива объектов
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        if (a.Length < elementCount)
        {
            T[] result = new T[elementCount];
            Array.Copy(elementData, result, elementCount);
            return result;
        }

        Array.Copy(elementData, a, elementCount);
        if (a.Length > elementCount)
            a[elementCount] = default(T);

        return a;
    }

    // 17) Метод для добавления элемента в указанную позицию
    public void Add(int index, T e)
    {
        if (index < 0 || index > elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        EnsureCapacity(elementCount + 1);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + 1, elementCount - index);
        }
        elementData[index] = e;
        elementCount++;
    }

    // 18) Метод для добавления элементов в указанную позицию
    public void AddAll(int index, T[] a)
    {
        if (index < 0 || index > elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        if (a == null)
            throw new ArgumentNullException(nameof(a));

        if (a.Length == 0)
            return;

        EnsureCapacity(elementCount + a.Length);
        if (index < elementCount)
        {
            Array.Copy(elementData, index, elementData, index + a.Length, elementCount - index);
        }
        Array.Copy(a, 0, elementData, index, a.Length);
        elementCount += a.Length;
    }

    // 19) Метод для возвращения элемента в указанной позиции
    public T Get(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        return elementData[index];
    }
    // 20) Метод для возвращения индекса указанного объекта
    public int IndexOf(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = 0; i < elementCount; i++)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }

    // 21) Метод для нахождения последнего вхождения указанного объекта
    public int LastIndexOf(object o)
    {
        if (o == null)
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (elementData[i] == null)
                    return i;
            }
        }
        else
        {
            for (int i = elementCount - 1; i >= 0; i--)
            {
                if (o.Equals(elementData[i]))
                    return i;
            }
        }
        return -1;
    }

    // 22) Метод для удаления и возвращения элемента в указанной позиции
    public T Remove(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--elementCount] = default(T);
        return oldValue;
    }

    // 23) Метод для замены элемента в указанной позиции
    public T Set(int index, T e)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        T oldValue = elementData[index];
        elementData[index] = e;
        return oldValue;
    }

    // 24) Метод для возвращения части вектора
    public MyVector<T> SubList(int fromIndex, int toIndex)
    {
        if (fromIndex < 0)
            throw new ArgumentOutOfRangeException(nameof(fromIndex), "Начальный индекс не может быть отрицательным");

        if (toIndex > elementCount)
            throw new ArgumentOutOfRangeException(nameof(toIndex), "Конечный индекс превышает размер вектора");

        if (fromIndex > toIndex)
            throw new ArgumentException("Начальный индекс не может быть больше конечного");

        MyVector<T> subVector = new MyVector<T>(toIndex - fromIndex);
        for (int i = fromIndex; i < toIndex; i++)
        {
            subVector.Add(elementData[i]);
        }
        return subVector;
    }

    // 25) Метод для обращения к первому элементу вектора
    public T FirstElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[0];
    }

    // 26) Метод для обращения к последнему элементу
    public T LastElement()
    {
        if (elementCount == 0)
            throw new InvalidOperationException("Вектор пуст");

        return elementData[elementCount - 1];
    }

    // 27) Метод для удаления элемента в заданной позиции
    public void RemoveElementAt(int pos)
    {
        Remove(pos);
    }

    // 28) Метод для удаления нескольких подряд идущих элементов
    public void RemoveRange(int begin, int end)
    {
        if (begin < 0 || begin >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(begin), "Начальный индекс вне диапазона");

        if (end < 0 || end > elementCount)
            throw new ArgumentOutOfRangeException(nameof(end), "Конечный индекс вне диапазона");

        if (begin > end)
            throw new ArgumentException("Начальный индекс не может быть больше конечного");

        if (begin == end)
            return;

        int numMoved = elementCount - end;
        Array.Copy(elementData, end, elementData, begin, numMoved);

        int newSize = elementCount - (end - begin);
        for (int i = newSize; i < elementCount; i++)
        {
            elementData[i] = default(T);
        }
        elementCount = newSize;
    }

    // Вспомогательный метод для увеличения емкости
    private void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > elementData.Length)
        {
            int newCapacity;
            if (capacityIncrement > 0)
            {
                newCapacity = elementData.Length + capacityIncrement;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
            }
            else
            {
                newCapacity = elementData.Length * 2;
                if (newCapacity < minCapacity)
                    newCapacity = minCapacity;
            }

            T[] newArray = new T[newCapacity];
            Array.Copy(elementData, newArray, elementCount);
            elementData = newArray;
        }
    }

    //метод для удаления по индексу
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= elementCount)
            throw new ArgumentOutOfRangeException(nameof(index), "Индекс вне допустимого диапазона");

        int numMoved = elementCount - index - 1;
        if (numMoved > 0)
        {
            Array.Copy(elementData, index + 1, elementData, index, numMoved);
        }
        elementData[--elementCount] = default(T);
    }

    // Свойства для доступа к полям
    public int Capacity => elementData.Length;
    public int ElementCount => elementCount;

    public T this[int index]
    {
        get => Get(index);
        set => Set(index, value);
    }
}

public class MyStack<T> : MyVector<T>
{
    public MyStack(int initialCapacity, int capacityIncrement)
        : base(initialCapacity, capacityIncrement)
    {
    }

    public MyStack(int initialCapacity)
        : base(initialCapacity)
    {
    }

    public MyStack()
        : base()
    {
    }

    public MyStack(T[] a)
        : base(a)
    {
    }

    // 1) Метод для помещения элемента на вершину стека
    public void Push(T item)
    {
        Add(item);
    }

    // 2) Метод для извлечения верхнего элемента из стека
    public T Pop()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Стек пуст");
        }

        // Удаляем и возвращаем последний элемент
        return Remove(Size() - 1);
    }

    // 3) Метод для возвращения верхнего элемента стека без его извлечения
    public T Peek()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Стек пуст");
        }
        return Get(Size() - 1);
    }

    // 4) Метод для проверки, является ли стек пустым
    public bool Empty()
    {
        return IsEmpty();
    }

    // 5) Метод для поиска «глубины» объекта в стеке
    public int Search(T item)
    {
        if (IsEmpty())
        {
            return -1;
        }

        // Поиск с конца (вершины стека)
        // Верхний элемент имеет позицию 1
        int depth = 1;
        for (int i = Size() - 1; i >= 0; i--)
        {
            T current = Get(i);

            if ((item == null && current == null) ||
                (item != null && item.Equals(current)))
            {
                return depth;
            }

            depth++;
        }

        return -1;
    }
    public int Size()
    {
        return base.Size();
    }
    public new void Clear()
    {
        base.Clear();
    }
}

namespace kacd13
{
    public class ExpressionCalculator
    {
        private class OperationInfo
        {
            public string Symbol { get; }
            public int Priority { get; }
            public bool IsBinary { get; }
            public bool IsRightAssociative { get; }

            public OperationInfo(string symbol, int priority, bool isBinary = true, bool isRightAssociative = false)
            {
                Symbol = symbol;
                Priority = priority;
                IsBinary = isBinary;
                IsRightAssociative = isRightAssociative;
            }
        }

        private static readonly Dictionary<string, OperationInfo> Operations = new Dictionary<string, OperationInfo>
        {
            { "(", new OperationInfo("(", 0) },
            { ")", new OperationInfo(")", 0) },

            { "+", new OperationInfo("+", 1) },
            { "-", new OperationInfo("-", 1) },
            { "*", new OperationInfo("*", 2) },
            { "/", new OperationInfo("/", 2) },
            { "%", new OperationInfo("%", 2) }, 
            { "//", new OperationInfo("//", 2) }, 
            { "^", new OperationInfo("^", 4, true, true) }, 
            { "max", new OperationInfo("max", 3) },
            { "min", new OperationInfo("min", 3) },
            
            { "~", new OperationInfo("~", 5, false) }, 
            { "sqrt", new OperationInfo("sqrt", 5, false) }, 
            { "abs", new OperationInfo("abs", 5, false) },
            { "sgn", new OperationInfo("sgn", 5, false) }, 
            { "sin", new OperationInfo("sin", 5, false) }, 
            { "cos", new OperationInfo("cos", 5, false) },
            { "tan", new OperationInfo("tan", 5, false) },
            { "ln", new OperationInfo("ln", 5, false) }, 
            { "log", new OperationInfo("log", 5, false) }, 
            { "exp", new OperationInfo("exp", 5, false) }, 
            { "floor", new OperationInfo("floor", 5, false) } 
        };

        private Dictionary<string, double> variables = new Dictionary<string, double>();


        public double CalculateExpression(string expression)
        {
            try
            {
                // Запрашиваем значения переменных
                RequestVariables(expression);

                // Преобразуем выражение в обратную польскую нотацию
                var rpnTokens = ConvertToRPN(expression);

                // Вычисляем значение выражения
                return EvaluateRPN(rpnTokens);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Ошибка при вычислении выражения: {ex.Message}");
            }
        }

        // Метод для запроса значений переменных у пользователя
        private void RequestVariables(string expression)
        {
            var variableNames = new HashSet<string>();

            int i = 0;
            while (i < expression.Length)
            {
                char c = expression[i];

                if (char.IsLetter(c) || c == '_')
                {
                    StringBuilder token = new StringBuilder();

                    while (i < expression.Length && (char.IsLetterOrDigit(expression[i]) || expression[i] == '_'))
                    {
                        token.Append(expression[i]);
                        i++;
                    }

                    string tokenStr = token.ToString();

                    // Проверяем, не является ли это функцией
                    if (!Operations.ContainsKey(tokenStr))
                    {
                        variableNames.Add(tokenStr);
                    }
                }
                else
                {
                    i++;
                }
            }

            foreach (var varName in variableNames)
            {
                if (!variables.ContainsKey(varName))
                {
                    Console.Write($"Введите значение переменной '{varName}': ");
                    string input = Console.ReadLine();

                    if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    {
                        variables[varName] = value;
                    }
                    else
                    {
                        throw new ArgumentException($"Некорректное значение для переменной '{varName}'");
                    }
                }
            }
        }

        private MyVector<string> ConvertToRPN(string expression)
        {
            MyVector<string> output = new MyVector<string>();
            MyStack<string> operators = new MyStack<string>();

            int i = 0;
            bool expectUnary = true; 

            while (i < expression.Length)
            {
                char c = expression[i];

                // Пропускаем пробелы
                if (char.IsWhiteSpace(c))
                {
                    i++;
                    continue;
                }

                // Обработка чисел
                if (char.IsDigit(c) || c == '.')
                {
                    StringBuilder number = new StringBuilder();
                    bool hasDot = false;
                    bool hasExponent = false;

                    while (i < expression.Length)
                    {
                        char currentChar = expression[i];

                        if (char.IsDigit(currentChar))
                        {
                            number.Append(currentChar);
                            i++;
                        }
                        else if (currentChar == '.' && !hasDot)
                        {
                            number.Append(currentChar);
                            hasDot = true;
                            i++;
                        }
                        else if (char.ToLower(currentChar) == 'e' && !hasExponent)
                        {
                            number.Append(currentChar);
                            hasExponent = true;
                            i++;

                            if (i < expression.Length && (expression[i] == '+' || expression[i] == '-'))
                            {
                                number.Append(expression[i]);
                                i++;
                            }
                        }
                        else
                        {
                            break;
                        }
                    }

                    output.Add(number.ToString());
                    expectUnary = false;
                    continue;
                }

                // Обработка переменных и функций
                if (char.IsLetter(c) || c == '_')
                {
                    StringBuilder token = new StringBuilder();

                    while (i < expression.Length && (char.IsLetterOrDigit(expression[i]) || expression[i] == '_'))
                    {
                        token.Append(expression[i]);
                        i++;
                    }

                    string tokenStr = token.ToString();

                    // Проверяем, является ли это функцией
                    if (Operations.ContainsKey(tokenStr))
                    {
                        operators.Push(tokenStr);
                        expectUnary = true; // После функции может быть унарная операция
                    }
                    else
                    {
                        // Это переменная
                        output.Add("VAR:" + tokenStr);
                        expectUnary = false;
                    }
                    continue;
                }

                if (IsOperator(c.ToString()) || c == '(' || c == ')')
                {
                    // Обработка двухсимвольных операций
                    string op;
                    if (i + 1 < expression.Length &&
                        Operations.ContainsKey(expression.Substring(i, 2)))
                    {
                        op = expression.Substring(i, 2);
                        i += 2;
                    }
                    else
                    {
                        op = c.ToString();
                        i++;
                    }

                    if (op == "(")
                    {
                        operators.Push(op);
                        expectUnary = true; // После открывающей скобки может быть унарная операция
                    }
                    else if (op == ")")
                    {
                        while (!operators.Empty() && operators.Peek() != "(")
                        {
                            output.Add(operators.Pop());
                        }

                        if (operators.Empty())
                            throw new ArgumentException("Несбалансированные скобки");

                        operators.Pop(); // Удаляем открывающую скобку

                        if (!operators.Empty() && Operations.ContainsKey(operators.Peek()) && !Operations[operators.Peek()].IsBinary)
                        {
                            output.Add(operators.Pop());
                        }
                        expectUnary = false;
                    }
                    else
                    {
                        if (expectUnary && (op == "+" || op == "-"))
                        {
                            if (op == "+")
                            {
                                continue;
                            }
                            else if (op == "-")
                            {
                                operators.Push("~");
                            }
                        }
                        else
                        {
                            var currentOp = Operations[op];

                            while (!operators.Empty() && operators.Peek() != "(")
                            {
                                var topOp = operators.Peek();

                                if (!Operations.ContainsKey(topOp))
                                    break;

                                var topOpInfo = Operations[topOp];

                                if ((!currentOp.IsRightAssociative && currentOp.Priority <= topOpInfo.Priority) ||
                                    (currentOp.IsRightAssociative && currentOp.Priority < topOpInfo.Priority))
                                {
                                    output.Add(operators.Pop());
                                }
                                else
                                {
                                    break;
                                }
                            }

                            operators.Push(op);
                        }
                        expectUnary = true; 
                    }
                    continue;
                }

                throw new ArgumentException($"Некорректный символ в выражении: '{c}'");
            }

            while (!operators.Empty())
            {
                if (operators.Peek() == "(" || operators.Peek() == ")")
                    throw new ArgumentException("Несбалансированные скобки");

                output.Add(operators.Pop());
            }

            return output;
        }

        // Метод для вычисления выражения в обратной польской нотации
        private double EvaluateRPN(MyVector<string> rpnTokens)
        {
            MyStack<double> stack = new MyStack<double>();

            for (int i = 0; i < rpnTokens.Size(); i++)
            {
                string token = rpnTokens.Get(i);

                // Если  начинается с "VAR:" - это переменная
                if (token.StartsWith("VAR:"))
                {
                    string varName = token.Substring(4);
                    if (variables.ContainsKey(varName))
                    {
                        stack.Push(variables[varName]);
                    }
                    else
                    {
                        throw new ArgumentException($"Неизвестная переменная: '{varName}'");
                    }
                }
                // Если токен - число
                else if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    stack.Push(number);
                }
                // Если токен - операция
                else
                {
                    if (token == "~") 
                    {
                        if (stack.Empty())
                            throw new ArgumentException("Недостаточно операндов для унарного минуса");

                        double operand = stack.Pop();
                        stack.Push(-operand);
                    }
                    else if (Operations.ContainsKey(token) && !Operations[token].IsBinary)
                    {
                        if (stack.Empty())
                            throw new ArgumentException($"Недостаточно операндов для операции '{token}'");

                        double operand = stack.Pop();
                        double result = ApplyUnaryOperation(token, operand);
                        stack.Push(result);
                    }
                    // Обработка бинарных операций
                    else
                    {
                        if (stack.Size() < 2)
                            throw new ArgumentException($"Недостаточно операндов для операции '{token}'");

                        double right = stack.Pop();
                        double left = stack.Pop();
                        double result = ApplyBinaryOperation(token, left, right);
                        stack.Push(result);
                    }
                }
            }

            if (stack.Size() != 1)
                throw new ArgumentException("Некорректное выражение");

            return stack.Pop();
        }

        private double ApplyUnaryOperation(string operation, double operand)
        {
            switch (operation)
            {
                case "~": 
                    return -operand;

                case "sqrt":
                    if (operand < 0)
                        throw new ArgumentException("Квадратный корень из отрицательного числа");
                    return Math.Sqrt(operand);

                case "abs":
                    return Math.Abs(operand);

                case "sgn":
                    return Math.Sign(operand);

                case "sin":
                    return Math.Sin(operand);

                case "cos":
                    return Math.Cos(operand);

                case "tan":
                    return Math.Tan(operand);

                case "ln":
                    if (operand <= 0)
                        throw new ArgumentException("Логарифм неположительного числа");
                    return Math.Log(operand);

                case "log":
                    if (operand <= 0)
                        throw new ArgumentException("Логарифм неположительного числа");
                    return Math.Log10(operand);

                case "exp":
                    return Math.Exp(operand);

                case "floor":
                    return Math.Floor(operand);

                default:
                    throw new ArgumentException($"Неизвестная унарная операция: '{operation}'");
            }
        }

        private double ApplyBinaryOperation(string operation, double left, double right)
        {
            switch (operation)
            {
                case "+":
                    return left + right;

                case "-":
                    return left - right;

                case "*":
                    return left * right;

                case "/":
                    if (Math.Abs(right) < double.Epsilon)
                        throw new DivideByZeroException("Деление на ноль");
                    return left / right;

                case "^":
                    return Math.Pow(left, right);

                case "%":
                    if (Math.Abs(right) < double.Epsilon)
                        throw new DivideByZeroException("Деление на ноль при взятии остатка");
                    return left % right;

                case "//":
                    if (Math.Abs(right) < double.Epsilon)
                        throw new DivideByZeroException("Деление на ноль при взятии частного");
                    return Math.Floor(left / right);

                case "max":
                    return Math.Max(left, right);

                case "min":
                    return Math.Min(left, right);

                default:
                    throw new ArgumentException($"Неизвестная бинарная операция: '{operation}'");
            }
        }
        private bool IsOperator(string s)
        {
            return s.Length == 1 &&
                   (s == "+" || s == "-" || s == "*" || s == "/" || s == "^" ||
                    s == "%" || s == "(" || s == ")");
        }

        // Метод для парсинга аргументов командной строки
        public void ParseArguments(string[] args)
        {
            if (args.Length == 0)
                return;

            // Первый аргумент - выражение
            string expression = args[0];

            // Остальные аргументы - переменные
            for (int i = 1; i < args.Length; i++)
            {
                string[] parts = args[i].Split('=');
                if (parts.Length == 2)
                {
                    string varName = parts[0].Trim();
                    if (double.TryParse(parts[1].Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
                    {
                        variables[varName] = value;
                    }
                    else
                    {
                        Console.WriteLine($"Некорректное значение для переменной '{varName}': {parts[1]}");
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                ExpressionCalculator calculator = new ExpressionCalculator();

                string expression;

                if (args.Length > 0)
                {

                    calculator.ParseArguments(args);
                    expression = args[0];
                }
                else
                {
                    Console.WriteLine("Введите математическое выражение:");
                    expression = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(expression))
                    {
                        Console.WriteLine("Выражение не может быть пустым.");
                        return;
                    }
                }

                // Вычисляем выражение
                double result = calculator.CalculateExpression(expression);

                // Выводим результат
                Console.WriteLine($"Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}