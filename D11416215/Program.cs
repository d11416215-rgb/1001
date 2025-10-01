// 列舉型別必須宣告在最上層
enum Color { Red, Green, Blue };

// 類別型別必須宣告在最上層
class Person { public string Name; public int Age; }

// 將所有程式內容包進 Main 方法
class Program
{
    static void Main()
    {
        // 資管系 C# 變數與資料型別學習重點與範例
        // 1. 變數宣告與初始化
        int a = 10;
        Console.WriteLine($"int a = {a}");

        // 2. 浮點數型別
        float b = 3.14f;
        Console.WriteLine($"float b = {b}");

        double c = 2.71828;
        Console.WriteLine($"double c = {c}");

        decimal d = 1.6180339887m;
        Console.WriteLine($"decimal d = {d}");

        // 3. 字元型別
        char e = 'A';
        Console.WriteLine($"char e = {e}");

        // 4. 字串型別
        string f = "Hello, C#";
        Console.WriteLine($"string f = {f}");

        // 5. 布林型別
        bool g = true;
        Console.WriteLine($"bool g = {g}");

        // 6. 常數
        const int h = 100;
        Console.WriteLine($"const int h = {h}");

        // 7. var 自動型別推斷
        var i = 123;
        Console.WriteLine($"var i = {i} (type: {i.GetType()})");

        // 8. Nullable 型別
        int? j = null;
        Console.WriteLine($"int? j = {j}");

        // 9. 陣列
        int[] k = {1, 2, 3};
        Console.WriteLine($"int[] k = {{{string.Join(", ", k)}}}");

        // 10. 多維陣列
        int[,] l = new int[2,2] {{1,2},{3,4}};
        Console.WriteLine($"int[,] l = {{ {l[0,0]}, {l[0,1]}, {l[1,0]}, {l[1,1]} }}");

        // 11. 列舉型別
        Color m = Color.Green;
        Console.WriteLine($"enum Color m = {m}");

        // 12. 類別與物件
        Person n = new Person { Name = "Tom", Age = 20 };
        Console.WriteLine($"Person n: Name={n.Name}, Age={n.Age}");

        // 13. 物件型別
        object o = "物件型別";
        Console.WriteLine($"object o = {o}");

        // 14. 型別轉換
        int p = (int)3.99;
        Console.WriteLine($"int p = (int)3.99 -> {p}");

        // 15. ToString()
        double q = 5.5;
        string qs = q.ToString();
        Console.WriteLine($"double q.ToString() = {qs}");

        // 16. Parse()
        string r = "123";
        int ri = int.Parse(r);
        Console.WriteLine($"int.Parse(\"123\") = {ri}");

        // 17. TryParse()
        bool s = int.TryParse("abc", out int so);
        Console.WriteLine($"int.TryParse(\"abc\") = {s}, out = {so}");

        // 18. 字串插值
        string t = $"a={a}, b={b}";
        Console.WriteLine($"string t = {t}");

        // 19. 字串連接
        string u = "Hello" + " World";
        Console.WriteLine($"string u = {u}");

        // 20. 字串長度
        string v = "資管";
        Console.WriteLine($"string v.Length = {v.Length}");

        // 21. 字串分割
        string[] w = "A,B,C".Split(',');
        Console.WriteLine($"string[] w = {{{string.Join(", ", w)}}}");

        // 22. 字串轉大寫
        string x = "abc".ToUpper();
        Console.WriteLine($"string x = {x}");

        // 23. 字串轉小寫
        string y = "ABC".ToLower();
        Console.WriteLine($"string y = {y}");

        // 24. 字串取代
        string z = "12345".Replace("3", "三");
        Console.WriteLine($"string z = {z}");

        // 25. 字串去空白
        string aa = "  test  ".Trim();
        Console.WriteLine($"string aa = '{aa}'");

        // 26. 字串包含
        bool ab = "apple".Contains("pp");
        Console.WriteLine($"bool ab = {ab}");

        // 27. 字串起始
        bool ac = "banana".StartsWith("ba");
        Console.WriteLine($"bool ac = {ac}");

        // 28. 字串結尾
        bool ad = "banana".EndsWith("na");
        Console.WriteLine($"bool ad = {ad}");

        // 29. 字串索引
        int ae = "hello".IndexOf('e');
        Console.WriteLine($"int ae = {ae}");

        // 30. 字串子字串
        string af = "abcdef".Substring(2,3);
        Console.WriteLine($"string af = {af}");

        // 31. 字串轉字元陣列
        char[] ag = "hi".ToCharArray();
        Console.WriteLine($"char[] ag = {{{string.Join(", ", ag)}}}");

        // 32. 字元轉int
        int ah = (int)'A';
        Console.WriteLine($"int ah = {ah}");

        // 33. int轉字元
        char ai = (char)66;
        Console.WriteLine($"char ai = {ai}");

        // 34. bool運算
        bool aj = (a > 5) && (b < 10);
        Console.WriteLine($"bool aj = {aj}");

        // 35. 整數運算
        int ak = 7 + 3 * 2;
        Console.WriteLine($"int ak = {ak}");

        // 36. 浮點數運算
        double al = 7.0 / 2;
        Console.WriteLine($"double al = {al}");

        // 37. 餘數運算
        int am = 10 % 3;
        Console.WriteLine($"int am = {am}");

        // 38. 遞增遞減
        int an = 5;
        an++;
        Console.WriteLine($"int an++ = {an}");

        // 39. 複合指定運算
        int ao = 10;
        ao += 5;
        Console.WriteLine($"int ao += 5 -> {ao}");

        // 40. 陣列長度
        int[] ap = {1,2,3,4};
        Console.WriteLine($"int[] ap.Length = {ap.Length}");

        // 41. 陣列元素存取
        Console.WriteLine($"ap[2] = {ap[2]}");

        // 42. 陣列迴圈
        foreach(var item in ap) Console.Write($"{item} ");
        Console.WriteLine();

        // 43. 陣列排序
        Array.Sort(ap);
        Console.WriteLine($"ap sorted = {{{string.Join(", ", ap)}}}");

        // 44. 陣列反轉
        Array.Reverse(ap);
        Console.WriteLine($"ap reversed = {{{string.Join(", ", ap)}}}");

        // 45. 陣列尋找
        int aq = Array.IndexOf(ap, 2);
        Console.WriteLine($"Array.IndexOf(ap, 2) = {aq}");

        // 46. 陣列複製
        int[] ar = new int[ap.Length];
        ap.CopyTo(ar, 0);
        Console.WriteLine($"ar = {{{string.Join(", ", ar)}}}");

        // 47. 陣列清空
        Array.Clear(ar, 0, ar.Length);
        Console.WriteLine($"ar cleared = {{{string.Join(", ", ar)}}}");

        // 48. 陣列初始化
        int[] as1 = new int[5];
        Console.WriteLine($"new int[5] = {{{string.Join(", ", as1)}}}");

        // 49. 陣列多型
        object[] at = {1, "hi", true};
        Console.WriteLine($"object[] at = {{{string.Join(", ", at)}}}");

        // 50. 陣列foreach
        foreach(var x1 in at) Console.Write($"{x1} ");
        Console.WriteLine();

        // 51. 型別推斷與自動轉型
        var au = 1.23;
        Console.WriteLine($"var au = {au} (type: {au.GetType()})");

        // 52. 字串與數字轉換
        string av = 456.ToString();
        int aw = int.Parse("789");
        Console.WriteLine($"string av = {av}, int aw = {aw}");

        // 53. 字串插值複合
        string ax = $"{a} + {b} = {a + b}";
        Console.WriteLine($"string ax = {ax}");

        // 54. 字串格式化
        string ay = string.Format("{0}*{1}={2}", 2, 3, 2*3);
        Console.WriteLine($"string ay = {ay}");

        // 55. 字串判斷空值
        string az = null;
        Console.WriteLine($"string az is null? {az == null}");

        // 56. 字串判斷空或空白
        string ba = " ";
        Console.WriteLine($"string.IsNullOrWhiteSpace(ba) = {string.IsNullOrWhiteSpace(ba)}");

        // 57. 字串合併
        string[] bb = {"A", "B", "C"};
        string bc = string.Join("-", bb);
        Console.WriteLine($"string bc = {bc}");

        // 58. 字串分割
        string[] bd = bc.Split('-');
        Console.WriteLine($"string[] bd = {{{string.Join(", ", bd)}}}");

        // 59. 字串插入
        string be = "Hello".Insert(5, " World");
        Console.WriteLine($"string be = {be}");

        // 60. 字串移除
        string bf = "abcdef".Remove(2,2);
        Console.WriteLine($"string bf = {bf}");
    }
}
