' Вспомогательные классы, ошибок нет
Class Counter
    Public Total As Integer

    Public Sub Add(n As Integer)
        Total += n
    End Sub
End Class

' Конструктор с Exit Sub
' Ошибок нет
Class WithExit
    Public Sub New(n As Integer)
        If n > 0 Then
            Exit Sub
        End If
    End Sub
End Class

Class Main
    Shared Sub Main()
    End Sub

    ' Объявления переменных и констант
    ' Ошибок нет
    Shared Sub Declarations()
        Dim a As Integer = 1
        Dim b = 2
        Dim c As String
        Dim d As New Counter()
        Dim e(3) As Integer
        Dim x As Integer = 1, y As String = "a"
        Const k = 5
        Const s As String = "text"
        Const t As Single = 1
        Const u = k * 2 + 1
    End Sub

    ' Все виды присваивания
    ' Ошибок нет
    Shared Sub Assignments()
        Dim a As Integer = 0
        a = 1
        a += 2
        a -= 1
        a *= 3
        a \= 2
        a ^= 2
        Dim f As Single = 1
        f /= 2
        f *= a
        Dim s As String = "x"
        s &= "y"
        Dim arr(3) As Integer
        arr(0) = 1
        arr(1) += arr(0)
        Dim c As New Counter()
        c.Total = 5
        c.Total += 1
    End Sub

    ' Условный оператор, в том числе с Integer в условии
    ' Ошибок нет
    Shared Sub Conditions(n As Integer, b As Boolean)
        If n > 0 Then
            n = 1
        ElseIf n < 0 Then
            n = -1
        Else
            n = 0
        End If
        If b Then
        End If
        If n Then
        End If
    End Sub

    ' Циклы While и Do всех видов, Exit и Continue
    ' Ошибок нет
    Shared Sub WhileAndDoLoops(limit As Integer)
        Dim i As Integer = 0
        While i < limit
            i += 1
            If i = 5 Then
                Continue While
            End If
            If i = 8 Then
                Exit While
            End If
        End While
        Do
            i -= 1
            If i < 0 Then
                Exit Do
            End If
        Loop
        Do While i < 3
            i += 1
        Loop
        Do Until i >= 6
            i += 1
        Loop
        Do
            i += 1
            Continue Do
        Loop While i < 9
        Do
            i += 1
        Loop Until i > 12
    End Sub

    ' Циклы For и For Each: новая переменная, существующая переменная, Step, массив, строка
    ' Ошибок нет
    Shared Sub ForLoops()
        Dim i As Integer = 0
        For j = 1 To 10 Step 2
            If j = 3 Then
                Continue For
            End If
            Exit For
        Next
        For k As Integer = 10 To 1 Step -1
        Next
        For i = 0 To 3
        Next
        For x = 0 To 1.5 Step 0.5
        Next
        Dim arr() As Integer = {1, 2, 3}
        For Each v In arr
            i += v
        Next
        For Each w As Integer In arr
        Next
        For Each ch In "abc"
        Next
    End Sub

    ' Select Case: значения, диапазоны, сравнения, строки, символы, Exit Select
    ' Ошибок нет
    Shared Sub Selects(n As Integer, s As String, c As Char, f As Single)
        Select Case n
            Case 1
            Case 2, 3, 4
            Case 5 To 9
            Case Is > 100
            Case < 0
            Case Else
        End Select
        Select Case s
            Case "a", "b"
            Case "c" To "f"
            Case Else
        End Select
        Select Case c
            Case "a"c
            Case Else
        End Select
        Select Case f
            Case 1
            Case 1.5
            Case Is >= 10
        End Select
        Select Case n
            Case 1
                Exit Select
        End Select
    End Sub

    Shared Function Early(n As Integer) As Integer
        If n < 0 Then
            Return 0
        End If
        Return n
    End Function

    ' Функция, которая возвращает значение только через Exit Function
    ' Ошибок нет
    Shared Function ExitOnly(n As Integer) As Integer
        If n > 0 Then
            Exit Function
        End If
    End Function

    ' Exit Sub и вызовы как операторы, в том числе Call и вызов функции без использования результата
    ' Ошибок нет
    Shared Sub CallStatements(n As Integer)
        If n > 0 Then
            Exit Sub
        End If
        Early(n)
        Call Early(n)
        Dim c As New Counter()
        c.Add(1)
        Call c.Add(2)
        Console.WriteLine(Early(1))
    End Sub

    ' Одинаковые имена переменных в разных блоках и повторное использование имени переменной цикла
    ' Ошибок нет
    Shared Sub Scopes(b As Boolean)
        If b Then
            Dim t As Integer = 1
        Else
            Dim t As Integer = 2
        End If
        For i = 1 To 2
            Dim t As Integer = i
        Next
        For i = 1 To 2
        Next
    End Sub
End Class
