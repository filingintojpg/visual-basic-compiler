Class Main
    Shared Sub Main()
    End Sub

    ' Целый литерал не помещается в Integer: десятичный
    ' Ошибка: Integer literal 2147483648 is out of range for type 'Integer'
    ' Ошибка: Integer literal 300000000000 is out of range for type 'Integer'
    Shared Sub DecimalLiteralTooBig()
        Dim a As Integer = 2147483648
        Dim b As Integer = 300000000000
    End Sub

    ' То же для шестнадцатеричного, восьмеричного и двоичного литерала: больше 32 бит
    ' Ошибка: Integer literal 4294967296 is out of range for type 'Integer'
    ' Ошибка: Integer literal 4294967296 is out of range for type 'Integer'
    ' Ошибка: Integer literal 4294967296 is out of range for type 'Integer'
    Shared Sub RadixLiteralTooBig()
        Dim a As Integer = &H100000000
        Dim b As Integer = &O40000000000
        Dim c As Integer = &B100000000000000000000000000000000
    End Sub

    ' Литерал не помещается даже в 64 бита: значение в сообщении не приводится
    ' Ошибка: Integer literal is out of range for type 'Integer'
    Shared Sub LiteralBeyondLong()
        Dim a As Integer = 99999999999999999999999
    End Sub

    ' Минус разрешает только литерал 2147483648: -2147483649 по-прежнему не помещается
    ' Ошибка: Integer literal 2147483649 is out of range for type 'Integer'
    Shared Sub NegatedLiteralTooBig()
        Dim a As Integer = -2147483649
    End Sub

    ' Литерал 2147483648 без минуса, в том числе в скобках и как операнд другой операции
    ' Ошибка: Integer literal 2147483648 is out of range for type 'Integer'
    ' Ошибка: Integer literal 2147483648 is out of range for type 'Integer'
    Shared Sub MinValueMagnitudeWithoutMinus()
        Dim a As Integer = 5 - 2147483648
        Dim b As Integer = 2147483648 - 5
    End Sub

    ' Вещественный литерал не помещается в Single
    ' Ошибка: Single literal is out of range for type 'Single'
    ' Ошибка: Single literal is out of range for type 'Single'
    ' Ошибка: Single literal is out of range for type 'Single'
    Shared Sub SingleLiteralTooBig()
        Dim a As Single = 1E50
        Dim b As Single = 1E500
        Dim c As Single = -1E50
    End Sub

    ' Литерал вне диапазона в границе массива, аргументе вызова и условии
    ' Ошибка: Integer literal 3000000000 is out of range for type 'Integer'
    ' Ошибка: Integer literal 3000000000 is out of range for type 'Integer'
    ' Ошибка: Integer literal 3000000000 is out of range for type 'Integer'
    Shared Sub LiteralInContexts()
        Dim a(3000000000) As Integer
        Console.WriteLine(3000000000)
        If 3000000000 > 1 Then
        End If
    End Sub

    ' Деление на константный ноль: целочисленное деление и Mod
    ' Ошибка: Division by zero occurred while evaluating this expression
    ' Ошибка: Division by zero occurred while evaluating this expression
    Shared Sub DivisionByZero()
        Dim a As Integer = 1 \ 0
        Dim b As Integer = 5 Mod 0
    End Sub

    ' Нулевой делитель вычисляется: разность, произведение и вещественный литерал, округляемый до нуля
    ' Ошибка: Division by zero occurred while evaluating this expression
    ' Ошибка: Division by zero occurred while evaluating this expression
    ' Ошибка: Division by zero occurred while evaluating this expression
    ' Ошибка: Division by zero occurred while evaluating this expression
    Shared Sub ComputedZero()
        Dim a As Integer = 1 \ (2 - 2)
        Dim b As Integer = 7 Mod (3 * 0)
        Dim c As Integer = 1 \ 0.4
        Dim d As Integer = 1 \ 0.5
    End Sub

    ' Деление на ноль в константе и в границе массива
    ' Ошибка: Division by zero occurred while evaluating this expression
    ' Ошибка: Division by zero occurred while evaluating this expression
    Shared Sub DivisionByZeroInContexts()
        Const k As Integer = 10 \ 0
        Dim a(1 \ 0) As Integer
    End Sub

    ' Унарный плюс не скрывает константу: делитель +0 и значение +2147483647 + 1
    ' Ошибка: Division by zero occurred while evaluating this expression
    ' Ошибка: Constant expression is not representable in type 'Integer'
    Shared Sub UnaryPlusConstants()
        Dim a As Integer = 1 \ +0
        Dim b As Integer = +2147483647 + 1
    End Sub

    ' Сложение, вычитание и умножение выходят за диапазон Integer
    ' Ошибка: Constant expression is not representable in type 'Integer'
    ' Ошибка: Constant expression is not representable in type 'Integer'
    ' Ошибка: Constant expression is not representable in type 'Integer'
    Shared Sub ArithmeticOverflow()
        Dim a As Integer = 2147483647 + 1
        Dim b As Integer = -2147483647 - 2
        Dim c As Integer = 65536 * 65536
    End Sub

    ' Деление наименьшего Integer на -1 и минус наименьшего Integer
    ' Ошибка: Constant expression is not representable in type 'Integer'
    ' Ошибка: Constant expression is not representable in type 'Integer'
    Shared Sub MinValueOverflow()
        Dim a As Integer = (-2147483648) \ -1
        Dim b As Integer = -(-2147483648)
    End Sub

    ' Вещественный литерал после округления не помещается в Integer
    ' Ошибка: Constant expression is not representable in type 'Integer'
    Shared Sub FloatLiteralToIntegerOverflow()
        Dim a As Integer = 3.0E10
    End Sub

    ' Переполнение константы и границы массива
    ' Ошибка: Constant expression is not representable in type 'Integer'
    ' Ошибка: Constant expression is not representable in type 'Integer'
    Shared Sub OverflowInContexts()
        Const k As Integer = 2147483647 + 1
        Dim a(2147483647 + 1) As Integer
    End Sub

    ' Ошибка внутри выражения сообщается один раз, во внешних операциях она не повторяется
    ' Ошибка: Constant expression is not representable in type 'Integer'
    ' Ошибка: Division by zero occurred while evaluating this expression
    Shared Sub ErrorIsReportedOnce()
        Dim a As Integer = 2147483647 * 2 \ 0
        Dim b As Integer = 5 + 1 \ 0 - 3
    End Sub
End Class
