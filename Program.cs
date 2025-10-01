using System;

class Program
{
    static void Main()
    {
        // 1. 整數型別 int
        int a = 10;
        Console.WriteLine($"int: {a}");

        // 2. 浮點數型別 double
        double b = 3.14;
        Console.WriteLine($"double: {b}");

        // 3. 字串型別 string
        string c = "Hello";
        Console.WriteLine($"string: {c}");

        // 4. 布林型別 bool
        bool d = true;
        Console.WriteLine($"bool: {d}");

        // 5. 字元型別 char
        char e = 'A';
        Console.WriteLine($"char: {e}");

        // 6. 長整數 long
        long f = 1234567890L;
        Console.WriteLine($"long: {f}");

        // 7. 短整數 short
        short g = 32767;
        Console.WriteLine($"short: {g}");

        // 8. 單精度浮點數 float
        float h = 1.23F;
        Console.WriteLine($"float: {h}");

        // 9. 無號整數 uint
        uint i = 100u;
        Console.WriteLine($"uint: {i}");

        // 10. 無號長整數 ulong
        ulong j = 123456789UL;
        Console.WriteLine($"ulong: {j}");

        // 11. 無號短整數 ushort
        ushort k = 65535;
        Console.WriteLine($"ushort: {k}");

        // 12. 位元組 byte
        byte l = 255;
        Console.WriteLine($"byte: {l}");

        // 13. 有號位元組 sbyte
        sbyte m = -128;
        Console.WriteLine($"sbyte: {m}");

        // 14. 常數 const
        const double PI = 3.14159;
        Console.WriteLine($"const: {PI}");

        // 15. 變數宣告後賦值
        int n;
        n = 20;
        Console.WriteLine($"宣告後賦值: {n}");

        // 16. 多重宣告
        int x = 1, y = 2, z = 3;
        Console.WriteLine($"{x}, {y}, {z}");

        // 17. 變數命名規則
        int myVariable = 5;
        Console.WriteLine($"命名規則: {myVariable}");

        // 18. 變數可重新賦值
        myVariable = 10;
        Console.WriteLine($"重新賦值: {myVariable}");

        // 19. 隱含型別 var
        var autoType = 100;
        Console.WriteLine($"var: {autoType}");

        // 20. 轉型 int 轉 double
        int intValue = 7;
        double doubleValue = intValue;
        Console.WriteLine($"int 轉 double: {doubleValue}");

        // 21. 轉型 double 轉 int (需強制轉型)
        double dValue = 8.9;
        int iValue = (int)dValue;
        Console.WriteLine($"double 轉 int: {iValue}");

        // 22. 字串轉 int
        string strNum = "123";
        int num = int.Parse(strNum);
        Console.WriteLine($"string 轉 int: {num}");

        // 23. int 轉 string
        int number = 456;
        string str = number.ToString();
        Console.WriteLine($"int 轉 string: {str}");

        // 24. bool 運算
        bool isTrue = (5 > 3);
        Console.WriteLine($"bool 運算: {isTrue}");

        // 25. 字元與整數互轉
        char ch = 'B';
        int chNum = (int)ch;
        Console.WriteLine($"char 轉 int: {chNum}");

        // 26. int 轉 char
        int ascii = 67;
        char ch2 = (char)ascii;
        Console.WriteLine($"int 轉 char: {ch2}");

        // 27. 字串串接
        string s1 = "Hello";
        string s2 = "World";
        string s3 = s1 + " " + s2;
        Console.WriteLine($"字串串接: {s3}");

        // 28. 字串插值
        string name = "Mary";
        int age = 20;
        Console.WriteLine($"字串插值: {name} is {age} years old.");

        // 29. 變數作用域
        {
            int inner = 99;
            Console.WriteLine($"區塊作用域: {inner}");
        }

        // 30. 變數初始化
        int init = 0;
        Console.WriteLine($"初始化: {init}");

        // 31. null 參考型別
        string nullStr = null;
        Console.WriteLine($"null 字串: {nullStr}");

        // 32. Nullable 型別
        int? nullableInt = null;
        Console.WriteLine($"Nullable int: {nullableInt}");

        // 33. 判斷 Nullable 是否有值
        if (nullableInt.HasValue)
            Console.WriteLine("有值");
        else
            Console.WriteLine("無值");

        // 34. 常見運算符
        int sum = 1 + 2;
        Console.WriteLine($"加法: {sum}");

        // 35. 減法
        int diff = 5 - 3;
        Console.WriteLine($"減法: {diff}");

        // 36. 乘法
        int prod = 2 * 3;
        Console.WriteLine($"乘法: {prod}");

        // 37. 除法
        int div = 10 / 2;
        Console.WriteLine($"除法: {div}");

        // 38. 餘數
        int mod = 7 % 3;
        Console.WriteLine($"餘數: {mod}");

        // 39. 遞增
        int inc = 5;
        inc++;
        Console.WriteLine($"遞增: {inc}");

        // 40. 遞減
        int dec = 5;
        dec--;
        Console.WriteLine($"遞減: {dec}");

        // 41. 複合運算
        int comp = 10;
        comp += 5;
        Console.WriteLine($"複合運算: {comp}");

        // 42. 比較運算
        bool cmp = (3 == 3);
        Console.WriteLine($"比較運算: {cmp}");

        // 43. 邏輯運算
        bool logic = (true && false);
        Console.WriteLine($"邏輯運算: {logic}");

        // 44. 三元運算子
        int ternary = (5 > 3) ? 1 : 0;
        Console.WriteLine($"三元運算: {ternary}");

        // 45. 取得型別
        Console.WriteLine($"型別: {a.GetType()}");

        // 46. 變數命名不可用關鍵字
        // int int = 5; // 錯誤

        // 47. 變數不可未初始化直接使用
        // int uninit;
        // Console.WriteLine(uninit); // 錯誤

        // 48. 變數可用下底線開頭
        int _score = 100;
        Console.WriteLine($"下底線命名: {_score}");

        // 49. 變數可用 Unicode 字元
        int 數字 = 50;
        Console.WriteLine($"Unicode 命名: {數字}");

        // 50. 變數可用科學記號
        double sci = 1.23e2;
        Console.WriteLine($"科學記號: {sci}");
    }
}
