' Вспомогательные классы, ошибок нет
Class Dog
End Class

Class Cat
End Class

Class Main
    Shared Sub Main()
    End Sub

    Shared Sub Nop()
    End Sub

    ' Арифметика с неподходящими операндами: по одной ошибке на каждый оператор
    ' Ошибка: Operator '+' is not defined for types 'String' and 'Integer'
    ' Ошибка: Operator '-' is not defined for types 'Boolean' and 'Integer'
    ' Ошибка: Operator '*' is not defined for types 'String' and 'Integer'
    ' Ошибка: Operator '/' is not defined for types 'String' and 'Integer'
    ' Ошибка: Operator '\' is not defined for types 'String' and 'Integer'
    ' Ошибка: Operator '^' is not defined for types 'String' and 'Integer'
    ' Ошибка: Operator 'Mod' is not defined for types 'String' and 'Integer'
    Shared Sub Arithmetic(s As String, b As Boolean, n As Integer)
        Dim r1 = s + n
        Dim r2 = b - n
        Dim r3 = s * n
        Dim r4 = s / n
        Dim r5 = s \ n
        Dim r6 = s ^ n
        Dim r7 = s Mod n
    End Sub

    ' Конкатенация & с объектом
    ' Ошибка: Operator '&' is not defined for types 'dog' and 'String'
    Shared Sub Concatenation(d As Dog, s As String)
        Dim r = d & s
    End Sub

    ' Сравнения <, >, <=, >= с неподходящими операндами
    ' Ошибка: Operator '<' is not defined for types 'Boolean' and 'Boolean'
    ' Ошибка: Operator '>' is not defined for types 'dog' and 'dog'
    ' Ошибка: Operator '<=' is not defined for types 'String' and 'Integer'
    ' Ошибка: Operator '>=' is not defined for types 'String' and 'Integer'
    Shared Sub Ordering(b As Boolean, d As Dog, s As String, n As Integer)
        Dim r1 = b < b
        Dim r2 = d > d
        Dim r3 = s <= n
        Dim r4 = s >= n
    End Sub

    ' Равенство и неравенство: объекты сравниваются через Is, строка с числом не сравнивается
    ' Ошибка: Operator '=' is not defined for types 'dog' and 'dog'
    ' Ошибка: Operator '<>' is not defined for types 'dog' and 'cat'
    ' Ошибка: Operator '=' is not defined for types 'String' and 'Integer'
    Shared Sub Equality(d As Dog, c As Cat, s As String, n As Integer)
        Dim r1 = d = d
        Dim r2 = d <> c
        Dim r3 = s = n
    End Sub

    ' Is и IsNot работают только со ссылочными типами из одной ветки наследования
    ' Ошибка: Operator 'Is' requires reference types, got 'Integer' and 'Integer'
    ' Ошибка: Operator 'IsNot' requires reference types, got 'dog' and 'Integer'
    ' Ошибка: Operator 'Is' is not defined for types 'dog' and 'cat'
    ' Ошибка: Operator 'IsNot' is not defined for types 'dog' and 'cat'
    Shared Sub Identity(d As Dog, c As Cat, n As Integer)
        Dim r1 = n Is n
        Dim r2 = d IsNot n
        Dim r3 = d Is c
        Dim r4 = d IsNot c
    End Sub

    ' And и Or: Boolean с Boolean или Integer с Integer
    ' Ошибка: Operator 'And' is not defined for types 'Boolean' and 'Integer'
    ' Ошибка: Operator 'Or' is not defined for types 'Single' and 'Single'
    Shared Sub Logical(b As Boolean, n As Integer, f As Single)
        Dim r1 = b And n
        Dim r2 = f Or f
    End Sub

    ' AndAlso и OrElse: операнды должны приводиться к Boolean
    ' Ошибка: Operator 'AndAlso' is not defined for types 'dog' and 'Boolean'
    ' Ошибка: Operator 'OrElse' is not defined for types 'Boolean' and 'dog'
    Shared Sub ShortCircuit(d As Dog, b As Boolean)
        Dim r1 = d AndAlso b
        Dim r2 = b OrElse d
    End Sub

    ' Унарные операторы
    ' Ошибка: Operator 'Not' is not defined for type 'Single'
    ' Ошибка: Operator '-' is not defined for type 'String'
    ' Ошибка: Operator '+' is not defined for type 'dog'
    Shared Sub Unary(f As Single, s As String, d As Dog)
        Dim r1 = Not f
        Dim r2 = -s
        Dim r3 = +d
    End Sub

    ' CType, CInt и CChar: преобразование невозможно
    ' Ошибка: Cannot convert 'Integer' to 'dog'
    ' Ошибка: Cannot convert 'dog' to 'Integer'
    ' Ошибка: Cannot convert 'Integer' to 'Char'
    ' Ошибка: Cannot convert 'dog' to 'cat'
    Shared Sub Casts(n As Integer, d As Dog)
        Dim r1 = CType(n, Dog)
        Dim r2 = CInt(d)
        Dim r3 = CChar(n)
        Dim r4 = CType(d, Cat)
    End Sub

    ' CType между массивами с несовместимыми элементами
    ' Ошибка: Cannot convert 'Integer()' to 'String()'
    Shared Sub ArrayCastError(ints As Integer())
        Dim r = CType(ints, String())
    End Sub

    ' Условное выражение If(a, b, c)
    ' Ошибка: If: operands of types 'Integer' and 'String' have no common type
    ' Ошибка: If condition must be Boolean, got 'dog'
    Shared Sub ConditionalExpression(b As Boolean, d As Dog, n As Integer, s As String)
        Dim r1 = If(b, n, s)
        Dim r2 = If(d, 1, 2)
    End Sub

    ' Выражение If(a, b): первый операнд обязан быть ссылочным типом, типы должны иметь общий тип
    ' Ошибка: First operand of If(a, b) must be a reference type, not 'Integer'
    ' Ошибка: If: operands of types 'String' and 'dog' have no common type
    Shared Sub Coalesce(n As Integer, s As String, d As Dog)
        Dim r1 = If(n, 1)
        Dim r2 = If(s, d)
    End Sub

    ' Вызов процедуры и имя класса вместо значения в выражении
    ' Ошибка: This expression does not produce a value
    ' Ошибка: 'dog' is a type and cannot be used as an expression
    Shared Sub NotValues()
        Dim r1 = 1 + Nop()
        Dim r2 = Dog + 1
    End Sub

    ' Ошибка в операнде не порождает лишних сообщений: по одной ошибке на необъявленное имя
    ' Ошибка: Name 'a1' is not declared
    ' Ошибка: Name 'a2' is not declared
    ' Ошибка: Name 'a3' is not declared
    ' Ошибка: Name 'a4' is not declared
    ' Ошибка: Name 'a5' is not declared
    ' Ошибка: Name 'a6' is not declared
    ' Ошибка: Name 'a7' is not declared
    ' Ошибка: Name 'a8' is not declared
    ' Ошибка: Name 'a9' is not declared
    Shared Sub ErrorsInOperands(s As String)
        Dim r1 = If(True, a1, 1)
        Dim r2 = If(s, a2)
        Dim r3 = If(a3, 1, 2)
        Dim r4 = -a4
        Dim r5 = Not a5
        Dim r6 = CInt(a6)
        Dim r7 = a7 + 1
        Dim r8 = 1 + a8
        Dim r9 = CType(a9, Dog)
    End Sub
End Class
