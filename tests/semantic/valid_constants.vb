Class Main
    Public Const Big = 2147483647
    Public Const Small = -2147483648
    Private Const A = 10
    Private Const B = A * 2 + 1
    Private Const Name = "x" & "y"
    Private Const Ratio As Single = 1.5
    Private Const Letter As Char = "a"c
    Private Const Flag As Boolean = True And Not False
    Private Const Choice = If(True, 1, 2)
    Private Const Rounded = CInt(2.5)
    Private Const Negated = -A
    Private Const Inverted = Not 5
    Private Const FromOther = Big - 1
    Private Const FromBuiltin = Integer.MaxValue
    Private Const Empty = String.Empty

    Shared Sub Main()
    End Sub

    ' Границы Integer: наибольшее и наименьшее значение, шестнадцатеричная, восьмеричная и двоичная запись, суффикс
    ' Ошибок нет
    Shared Sub IntegerBoundaries()
        Dim a As Integer = 2147483647
        Dim b As Integer = -2147483648
        Dim c As Integer = &H7FFFFFFF
        Dim d As Integer = &H80000000
        Dim e As Integer = &HFFFFFFFF
        Dim f As Integer = &O17777777777
        Dim g As Integer = &O37777777777
        Dim h As Integer = &B11111111111111111111111111111111
        Dim i As Integer = - 2147483648
        Dim j As Integer = 1_000_000
        Dim k As Integer = 5I
        Dim l As Integer = +2147483647
        Dim m As Integer = 32767
        Dim n As Integer = 32768
        Dim o As Integer = -32768
        Dim p As Integer = -32769
        Dim q As Integer = 100000
    End Sub

    ' Вещественные литералы: границы Single, очень маленькие значения, суффикс F, экспонента
    ' Ошибок нет
    Shared Sub SingleLiterals()
        Dim a As Single = 3.4E38
        Dim b As Single = -3.4E38
        Dim c As Single = 1E-50
        Dim d As Single = 1.5F
        Dim e As Single = 0.5
        Dim f As Single = 2.5E-3
        Dim g As Single = 1E10
        Dim h As Single = 0
        Dim i As Single = 1
        Dim j As Single = 2
    End Sub

    ' Константные выражения в пределах Integer
    ' Ошибок нет
    Shared Sub ConstantArithmetic()
        Dim a As Integer = 2147483646 + 1
        Dim b As Integer = -2147483647 - 1
        Dim c As Integer = 46340 * 46340
        Dim d As Integer = 10 \ 3 + 7 Mod 4 - -2
        Dim e As Integer = -7 \ 2
        Dim f As Integer = 7 Mod -3
        Dim g As Integer = 1 \ 1.5
        Dim h As Integer = 1 \ 2.5
        Dim i As Integer = (-2147483647 - 1) \ 1
        Dim j As Integer = -(2147483647)
        Dim k As Integer = 2147483647 - 2147483647
        Dim l As Integer = 0 \ 5
        Dim m As Integer = 2147483647 Mod 2
        Dim n As Integer = 3 * -715827882
        Dim o As Integer = 3.4 \ 2
    End Sub

    ' Деление на ноль, значение которого не известно при компиляции, и вещественное деление на ноль не являются ошибками
    ' Ошибок нет
    Shared Sub NonConstantDivision(x As Integer)
        Dim a As Integer = x \ 0
        Dim b As Integer = x Mod 0
        Dim c As Single = 5 / 0
        Dim d As Single = 1.5 Mod 0
        Dim e As Single = x / 0
        Dim f As Integer = 5 \ x
    End Sub

    ' Переполнение, значение которого не известно при компиляции, не является ошибкой
    ' Ошибок нет
    Shared Sub NonConstantOverflow(x As Integer)
        Dim a As Integer = x + 2147483647
        Dim b As Integer = x * 65536 * 65536
        Dim c As Integer = Big + x
    End Sub

    ' Константы класса и локальные константы в выражениях
    ' Ошибок нет
    Shared Sub UsingConstants()
        Const local = A + B
        Const text As String = Name & "z"
        Dim a As Integer = Big \ A
        Dim b As Integer = local * 2
        Dim c As String = text & Empty
        Dim d As Single = Ratio * 2
        Dim e As Char = Letter
        Dim f As Boolean = Flag
        Dim g As Integer = Choice + Rounded + Negated + Inverted + FromOther + FromBuiltin + Small
    End Sub
End Class
