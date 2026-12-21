' Вспомогательные классы, ошибок нет
Class Animal
End Class

Class Dog
    Inherits Animal

    Public Name As String
End Class

Class Main
    Shared Sub Main()
    End Sub

    ' Арифметика: Integer с Integer, смешанные Integer и Single, деление и возведение в степень дают Single
    ' Ошибок нет
    Shared Sub Arithmetic(n As Integer, f As Single)
        Dim a As Integer = n + 1 - 2 * 3
        Dim b As Single = n * f + 1
        Dim c As Single = n / 2
        Dim d As Integer = n \ 2
        Dim e As Integer = n Mod 3
        Dim g As Single = f ^ 2
        Dim h As Integer = -n + (+n)
        Dim i As Integer = (n + 1) * (n - 1)
    End Sub

    ' Строки и символы: конкатенация с любыми простыми типами, индексация, члены String, константы vb
    ' Ошибок нет
    Shared Sub Strings(s As String, c As Char, n As Integer)
        Dim a As String = s & "x" & n & c & 1.5 & True
        Dim b As String = s + "y"
        Dim ch As Char = s(0)
        Dim len As Integer = s.Length
        Dim up As String = s.ToUpper().Trim()
        Dim part As String = "abc".Substring(1, 2)
        Dim idx As Integer = s.IndexOf("a")
        Dim empty As String = String.Empty
        Dim lit As Char = "x"c
        Dim codes As String = vbLf & vbTab & vbCrLf & vbNewLine & vbCr
        Dim num As Integer = Integer.Parse("42")
        Dim conv As String = n.ToString()
    End Sub

    ' Сравнения и логические операции
    ' Ошибок нет
    Shared Sub Comparisons(n As Integer, f As Single, s As String, c As Char, b As Boolean, d As Dog)
        Dim r1 As Boolean = (n < f)
        Dim r2 As Boolean = (s = "a")
        Dim r3 As Boolean = (c = "a"c)
        Dim r4 As Boolean = (c = s)
        Dim r5 As Boolean = (b = True)
        Dim r6 As Boolean = (s <> Nothing)
        Dim r7 As Boolean = (d Is Nothing)
        Dim r8 As Boolean = (d IsNot Nothing)
        Dim r9 As Boolean = b And r1 Or Not r2
        Dim r10 As Boolean = b AndAlso r1 OrElse r2
        Dim r11 As Integer = n And 3 Or 4
        Dim r12 As Boolean = n >= 1 AndAlso n <= 10
        Dim r13 As Boolean = (s < "b")
        Dim r14 As Boolean = (c <= "z"c)
    End Sub

    ' Неявные приведения между простыми типами
    ' Ошибок нет
    Shared Sub ImplicitConversions(n As Integer, f As Single, b As Boolean, c As Char)
        Dim a As Single = n
        Dim b1 As Integer = f
        Dim c1 As String = n
        Dim d As Integer = "42"
        Dim e As Boolean = n
        Dim g As Char = "x"
        Dim h As String = c
        Dim i As Boolean = "True"
        Dim j As Single = "1.5"
        Dim k As Integer = b
        Dim m As String = b
    End Sub

    ' Nothing для типов-значений означает значение по умолчанию
    ' Ошибок нет
    Shared Function NothingForValueTypes() As Integer
        Dim a As Integer = Nothing
        Dim b As Boolean = Nothing
        Dim c As Char = Nothing
        Dim d As Single = Nothing
        Dim e As String = Nothing
        Dim f As Dog = Nothing
        Dim g() As Integer = Nothing
        Return Nothing
    End Function

    Shared Function Twice(x As Single) As Single
        Return x * 2
    End Function

    ' Приведения в аргументах и в Return
    ' Ошибок нет
    Shared Function ReturnsConverted(n As Integer) As Single
        Dim a As Single = Twice(n)
        Dim b As Single = Twice(2)
        Dim c As Single = Twice("1.5")
        Return n
    End Function

    ' Явные приведения
    ' Ошибок нет
    Shared Sub Casts(s As String, f As Single, d As Dog)
        Dim a1 As Integer = CInt(f)
        Dim a2 As Integer = CInt(s)
        Dim a3 As Boolean = CBool(1)
        Dim a4 As Char = CChar("x")
        Dim a5 As String = CStr(f)
        Dim a6 As Single = CSng(5)
        Dim a7 As Integer = CType(f, Integer)
        Dim a8 As Dog = CType(d, Dog)
    End Sub

    ' Условные выражения If(a, b, c) и If(a, b)
    ' Ошибок нет
    Shared Sub Conditional(b As Boolean, n As Integer, f As Single, s As String, d As Dog)
        Dim a As Single = If(b, n, f)
        Dim c As String = If(s, "default")
        Dim e As Dog = If(b, d, Nothing)
        Dim g As Integer = If(n > 0, n, -n)
    End Sub

    ' Массивы: размеры, литералы, вывод типа, многомерные массивы, индексация
    ' Ошибок нет
    Shared Sub Arrays(n As Integer)
        Dim a(4) As Integer
        Dim b() As Integer = {1, 2, 3}
        Dim c = {1, 2.5}
        Dim d As Integer(,) = {{1, 2}, {3, 4}}
        Dim e = New Integer() {1, 2, 3}
        Dim f = New Integer(2) {1, 2, 3}
        Dim g(1, 2) As Integer
        Dim h As Single() = {1, 2, 3}
        Dim i As String() = {"a", "b"}
        Dim j = New Integer(1, 1) {{1, 2}, {3, 4}}
        a(0) = b(1)
        c(1) = a(0)
        g(1, 2) = d(0, 1)
        a(n) += 1
        Dim total As Integer = a.Length + e(0) + f(1) + j(1, 1)
    End Sub

    ' New: объект, значение по умолчанию простого типа
    ' Ошибок нет
    Shared Sub NewExpressions()
        Dim a As New Dog()
        Dim b = New Dog()
        Dim c As Integer = New Integer()
        Dim d = New Boolean()
        Dim e As Dog = New Dog()
        Dim f As String = New Dog().Name
    End Sub

    ' Вызовы Console
    ' Ошибок нет
    Shared Sub ConsoleCalls(n As Integer, f As Single, s As String, c As Char, b As Boolean)
        Console.WriteLine()
        Console.WriteLine(n)
        Console.WriteLine(f)
        Console.WriteLine(s)
        Console.WriteLine(c)
        Console.WriteLine(b)
        Console.WriteLine("{0} and {1}", n, s)
        Console.Write(s & vbLf)
        Dim line As String = Console.ReadLine()
    End Sub

    ' Is и IsNot: предок и наследник, массивы, Nothing с любой стороны
    ' Ошибок нет
    Shared Sub IdentityComparisons(a As Animal, d As Dog, x() As Integer, y() As Integer, s As String)
        Dim r1 As Boolean = a Is d
        Dim r2 As Boolean = d IsNot a
        Dim r3 As Boolean = x Is y
        Dim r4 As Boolean = x IsNot Nothing
        Dim r5 As Boolean = Nothing Is Nothing
        Dim r6 As Boolean = Nothing Is s
    End Sub

    ' Явные приведения массивов: массив предков в массив наследников и обратно
    ' Ошибок нет
    Shared Sub ArrayCasts(animals As Animal(), dogs As Dog())
        Dim a As Dog() = CType(animals, Dog())
        Dim b As Animal() = CType(dogs, Animal())
    End Sub

    ' Арифметика, конкатенация и сравнения со смешанными типами операндов
    ' Ошибок нет
    Shared Sub MixedOperands(n As Integer, f As Single, c As Char, s As String, b As Boolean)
        Dim a1 As Single = n + f
        Dim a2 As Single = f - n
        Dim a3 As Single = n * f / 2
        Dim a4 As Single = f Mod 2
        Dim a5 As Integer = c & 1
        Dim a6 As String = c & s & b
        Dim a7 As Boolean = (c < s) And (s > c)
        Dim a8 As Boolean = (n = f) Or (f <> n)
    End Sub

    ' And, Or и Not с Boolean, Integer, Single и String: Boolean с Boolean остаётся Boolean,
    ' Boolean со String тоже Boolean, остальное это побитовые операции над целыми
    ' Ошибок нет
    Shared Sub MixedLogic(b As Boolean, n As Integer, f As Single, s As String)
        Dim a1 As Boolean = b And b
        Dim a2 As Boolean = b Or s
        Dim a3 As Boolean = s And b
        Dim a4 As Integer = b And n
        Dim a5 As Integer = n Or b
        Dim a6 As Integer = n And f
        Dim a7 As Integer = f Or f
        Dim a8 As Integer = n Or s
        Dim a9 As Integer = s And s
        Dim a10 As Integer = b And f
        Dim a11 As Integer = Not f
        Dim a12 As Integer = Not s
        Dim a13 As Integer = Not n
        Dim a14 As Boolean = Not b
        Dim a15 As Boolean = b AndAlso n
        Dim a16 As Boolean = n OrElse s
    End Sub

    ' + с Char и String в любой комбинации склеивает строки
    ' Ошибок нет
    Shared Sub CharConcatenation(c As Char, s As String)
        Dim a1 As String = c + c
        Dim a2 As String = c + s
        Dim a3 As String = s + c
        Dim a4 As String = "a"c + "b"c
    End Sub

    ' Строка в арифметике (Option Strict Off): строка приводится к числу, результат Single
    ' Ошибок нет
    Shared Sub StringArithmetic(s As String, n As Integer, f As Single)
        Dim a1 As Single = s + n
        Dim a2 As String = s + n
        Dim a3 As Single = n - s
        Dim a4 As Single = s * s
        Dim a5 As Single = s / n
        Dim a6 As Integer = s \ n
        Dim a7 As Single = s Mod 2
        Dim a8 As Single = "5" ^ 2
        Dim a9 As Single = "abc" + 1
        Dim a10 As String = s + s
        Dim a11 As Single = f + s
    End Sub

    ' Строка с числом в сравнениях (Option Strict Off): строка приводится к числу
    ' Ошибок нет
    Shared Sub StringNumberComparison(s As String, n As Integer, f As Single)
        Dim a1 As Boolean = s = n
        Dim a2 As Boolean = n <> s
        Dim a3 As Boolean = s < n
        Dim a4 As Boolean = f >= s
        Dim a5 As Boolean = "10" > 9
        Dim a6 As Boolean = "abc" = 1
        Dim a7 As Boolean = s <= f
        Dim a8 As Boolean = (s = n) And (n > s)
        Dim a9 As Boolean = s = s
    End Sub

    ' Boolean в арифметике и сравнениях с числами и строками: False это 0, True это -1
    ' Ошибок нет
    Shared Sub BooleanOperands(b As Boolean, n As Integer, f As Single, s As String)
        Dim a1 As Integer = b + n
        Dim a2 As Integer = b + b
        Dim a3 As Single = b * f
        Dim a4 As Single = b / n
        Dim a5 As Integer = b \ n
        Dim a6 As Integer = n Mod b
        Dim a7 As Single = b ^ 2
        Dim a8 As Single = b + s
        Dim a9 As Boolean = b = n
        Dim a10 As Boolean = n <> b
        Dim a11 As Boolean = b < n
        Dim a12 As Boolean = f >= b
        Dim a13 As Boolean = b = s
        Dim a14 As Boolean = s <> b
        Dim a15 As Boolean = b < s
        Dim a16 As Boolean = b < b
        Dim a17 As Boolean = b >= b
        Dim a18 As Boolean = "abc" = b
    End Sub
End Class
