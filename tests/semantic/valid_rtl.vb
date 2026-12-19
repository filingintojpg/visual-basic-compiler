Class Main
    Shared Sub Main()
    End Sub

    ' Console: все перегрузки Write и WriteLine, форматная строка с аргументами, ReadLine
    ' Ошибок нет
    Shared Sub ConsoleMembers(n As Integer, f As Single, b As Boolean, c As Char, s As String)
        Console.Write(n)
        Console.Write(f)
        Console.Write(b)
        Console.Write(c)
        Console.Write(s)
        Console.WriteLine(n)
        Console.WriteLine(f)
        Console.WriteLine(b)
        Console.WriteLine(c)
        Console.WriteLine(s)
        Console.WriteLine()
        Console.Write("{0}", n)
        Console.WriteLine("{0} {1} {2}", n, f, s)
        Console.WriteLine("{0}{1}{2}{3}", b, c, s, n + 1)
        Dim line As String = Console.ReadLine()
        Dim upper As String = Console.ReadLine().ToUpper()
    End Sub

    ' String: поля, все методы, статические методы через имя класса, члены литерала и выражения
    ' Ошибок нет
    Shared Sub StringMembers(s As String)
        Dim a As Integer = s.Length
        Dim b As String = String.Empty
        Dim c As String = s.ToUpper()
        Dim d As String = s.ToLower()
        Dim e As String = s.Trim()
        Dim f As String = s.ToString()
        Dim g As String = s.Substring(1)
        Dim h As String = s.Substring(1, 2)
        Dim i As Integer = s.IndexOf("a")
        Dim j As Boolean = s.Contains("a")
        Dim k As String = s.Replace("a", "b")
        Dim l As Boolean = String.IsNullOrEmpty(s)
        Dim m As Integer = "literal".Length
        Dim n As Integer = (s & s).Length
        Dim o As String = s.Trim().ToUpper().Substring(0, 1)
        Dim p As Char = s(0)
    End Sub

    ' Integer: границы, Parse, ToString у значения и у выражения
    ' Ошибок нет
    Shared Sub IntegerMembers(n As Integer)
        Dim a As Integer = Integer.MaxValue
        Dim b As Integer = Integer.MinValue
        Dim c As Integer = Integer.Parse("42")
        Dim d As String = n.ToString()
        Dim e As String = (n + 1).ToString()
    End Sub

    ' Single: границы, Parse, ToString
    ' Ошибок нет
    Shared Sub SingleMembers(f As Single)
        Dim a As Single = Single.MaxValue
        Dim b As Single = Single.MinValue
        Dim c As Single = Single.Parse("1.5")
        Dim d As String = f.ToString()
        Dim e As String = (f * 2).ToString()
    End Sub

    ' Boolean: строки True и False, Parse, ToString
    ' Ошибок нет
    Shared Sub BooleanMembers(b As Boolean)
        Dim a As String = Boolean.TrueString
        Dim c As String = Boolean.FalseString
        Dim d As Boolean = Boolean.Parse("True")
        Dim e As String = b.ToString()
        Dim f As String = (b And True).ToString()
    End Sub

    ' Char: границы, проверки IsDigit и IsLetter, ToString
    ' Ошибок нет
    Shared Sub CharMembers(c As Char)
        Dim a As Char = Char.MaxValue
        Dim b As Char = Char.MinValue
        Dim d As Boolean = Char.IsDigit(c)
        Dim e As Boolean = Char.IsLetter(c)
        Dim f As String = c.ToString()
        Dim g As Boolean = Char.IsDigit("5"c) AndAlso Char.IsLetter("x"c)
    End Sub

    ' Глобальные константы vb...
    ' Ошибок нет
    Shared Sub GlobalConstants()
        Dim a As String = vbLf & vbCr & vbCrLf & vbNewLine
        Dim b As String = vbTab & vbBack & vbFormFeed & vbVerticalTab
        Dim c As String = vbNullChar & vbNullString
        Dim d As String = VBLF
    End Sub

    ' Конструкторы String: символ и количество повторов, массив символов; результат как обычная строка
    ' Ошибок нет
    Shared Sub StringConstructors(chars() As Char, c As Char, n As Integer)
        Dim a As String = New String("a"c, 3)
        Dim b = New String(chars)
        Dim d As New String("x"c, 2)
        Dim e As String = New String(c, n)
        Dim f As Integer = New String("-"c, 10).Length
        Dim g = New String({"a"c, "b"c})
        Dim h = New String("ab", 2)
        Dim i As String = New String(chars) & New String(c, n)
        Console.WriteLine(New String("=", 20))
    End Sub

    ' New для простых типов без аргументов даёт значение по умолчанию, в том числе в Dim As New
    ' Ошибок нет
    Shared Sub DefaultValuesOfPrimitives()
        Dim a = New Integer()
        Dim b As New Integer()
        Dim c = New Boolean()
        Dim d As New Single()
        Dim e = New Char()
        Dim f As Integer = New Integer() + 1
        Dim g As Single = New Single() + New Integer()
    End Sub
End Class
