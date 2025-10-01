// 1. 宣告整數變數
int a;

// 2. 宣告並初始化整數
int b = 10;

// 3. 宣告浮點數
float c;

// 4. 宣告並初始化浮點數
float d = 3.14f;

// 5. 宣告雙精度浮點數
double e = 2.71828;

// 6. 宣告字元
char f = 'A';

// 7. 宣告字串
string g = "Hello";

// 8. 宣告布林值
bool h = true;

// 9. 變數賦值
a = 5;

// 10. 變數相加
int sum = a + b;

// 11. 變數相減
int diff = b - a;

// 12. 變數相乘
int prod = a * b;

// 13. 變數相除
int div = b / a;

// 14. 取餘數
int mod = b % a;

// 15. 浮點數相加
float sum2 = d + 1.5f;

// 16. 字串串接
string message = g + " World!";

// 17. 字元轉成整數
int ascii = (int)f;

// 18. 整數轉成字元
char ch = (char)66;

// 19. 型別轉換：int 轉 double
double d2 = (double)a;

// 20. 型別轉換：double 轉 int
int i2 = (int)e;

// 21. 變數自增
a++;

// 22. 變數自減
b--;

// 23. 宣告常數
const double PI = 3.14159;

// 24. 使用 var 自動推斷型別
var x = 100;

// 25. 取得變數型別
Console.WriteLine(x.GetType());

// 26. 變數重新賦值
x = 200;

// 27. 字串插值
string info = $"a={a}, b={b}";

// 28. 讀取使用者輸入
// string input = Console.ReadLine(); // 註解避免執行時停住

// 29. 將字串轉成整數
// int num = int.Parse(input); // 需搭配上面輸入

// 30. 安全轉型 TryParse
string input2 = "123";
bool ok = int.TryParse(input2, out int result);

// 31. 宣告多個變數
int m = 1, n = 2, o = 3;

// 32. 宣告 long 型別
long bigNum = 1234567890123L;

// 33. 宣告 short 型別
short smallNum = 12345;

// 34. 宣告 byte 型別
byte b1 = 255;

// 35. 宣告 sbyte 型別
sbyte b2 = -128;

// 36. 宣告 decimal 型別
decimal money = 99.99m;

// 37. 宣告 uint 型別
uint u1 = 100u;

// 38. 宣告 ulong 型別
ulong u2 = 123456789UL;

// 39. 宣告 ushort 型別
ushort u3 = 65535;

// 40. 字串長度
int len = g.Length;

// 41. 字串轉大寫
string upper = g.ToUpper();

// 42. 字串轉小寫
string lower = g.ToLower();

// 43. 字串取子字串
string sub = g.Substring(0, 2);

// 44. 字串包含判斷
bool hasHello = g.Contains("Hello");

// 45. 字串轉換成字元陣列
char[] arr = g.ToCharArray();

// 46. 字元陣列轉字串
string s2 = new string(arr);

// 47. 變數作用域（區域變數）
{
    int localVar = 10;
}

// 49. 變數命名錯誤（不能用數字開頭）
// int 1stNumber; // 錯誤

// 50. 變數命名區分大小寫
int value = 1;
int Value = 2;

// 51. 使用 null 代表空值（僅限參考型別）
string s3 = null;

// 52. 檢查字串是否為 null 或空
bool isEmpty = string.IsNullOrEmpty(s3);

// 53. 宣告物件型別變數
object obj = "test";

// 54. 物件型別裝箱與拆箱
int i3 = 123;
object box = i3; // 裝箱
int i4 = (int)box; // 拆箱

// 55. 使用 default 關鍵字
int def = default(int);

// 56. 使用 nullable 型別
int? age = null;

// 57. 檢查 nullable 是否有值
bool hasValue = age.HasValue;

// 58. 取得 nullable 的值或預設值
int realAge = age ?? 0;

// 59. 字串格式化
string s4 = string.Format("PI={0}", PI);

// 60. 變數初始化時不可未賦值（區域變數）
// int uninit;
// Console.WriteLine(uninit); // 錯誤

// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
