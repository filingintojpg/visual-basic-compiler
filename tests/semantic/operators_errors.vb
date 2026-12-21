' Вспомогательные классы, ошибок нет
Class Dog
End Class

Class Cat
End Class

Class Puppy
    Inherits Dog
End Class

Class Main
    Shared Sub Main()
    End Sub

    Shared Sub Nop()
    End Sub

    ' Арифметика с неподходящими операндами: по одной ошибке на каждый оператор
    ' Ошибка: Operator '+' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator '-' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator '*' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator '/' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator '\' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator '^' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator 'Mod' is not defined for types 'Char' and 'Integer'
    Shared Sub Arithmetic(c As Char, n As Integer)
        Dim r1 = c + n
        Dim r2 = c - n
        Dim r3 = c * n
        Dim r4 = c / n
        Dim r5 = c \ n
        Dim r6 = c ^ n
        Dim r7 = c Mod n
    End Sub

    ' Конкатенация & с объектом
    ' Ошибка: Operator '&' is not defined for types 'dog' and 'String'
    Shared Sub Concatenation(d As Dog, s As String)
        Dim r = d & s
    End Sub

    ' Сравнения <, >, <=, >= с неподходящими операндами
    ' Ошибка: Operator '<' is not defined for types 'Char' and 'Boolean'
    ' Ошибка: Operator '>' is not defined for types 'dog' and 'dog'
    ' Ошибка: Operator '<=' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator '>=' is not defined for types 'Char' and 'Integer'
    Shared Sub Ordering(b As Boolean, d As Dog, c As Char, n As Integer)
        Dim r1 = c < b
        Dim r2 = d > d
        Dim r3 = c <= n
        Dim r4 = c >= n
    End Sub

    ' Равенство и неравенство: объекты сравниваются через Is, Char с числом не сравнивается
    ' Ошибка: Operator '=' is not defined for types 'dog' and 'dog'
    ' Ошибка: Operator '<>' is not defined for types 'dog' and 'cat'
    ' Ошибка: Operator '=' is not defined for types 'Char' and 'Integer'
    Shared Sub Equality(d As Dog, c As Cat, ch As Char, n As Integer)
        Dim r1 = d = d
        Dim r2 = d <> c
        Dim r3 = ch = n
    End Sub

    ' Is и IsNot работают только со ссылочными типами из одной ветки наследования
    ' Ошибка: Operator 'Is' requires reference types, got 'Integer' and 'Integer'
    ' Ошибка: Operator 'IsNot' requires reference types, got 'dog' and 'Integer'
    ' Ошибка: Operator 'Is' requires reference types, got 'cat' and 'Integer'
    ' Ошибка: Operator 'IsNot' requires reference types, got 'Integer' and 'cat'
    Shared Sub Identity(d As Dog, c As Cat, n As Integer)
        Dim r1 = n Is n
        Dim r2 = d IsNot n
        Dim r3 = c Is n
        Dim r4 = n IsNot c
    End Sub

    ' And и Or: не определены для Char и объектов
    ' Ошибка: Operator 'And' is not defined for types 'Char' and 'Integer'
    ' Ошибка: Operator 'Or' is not defined for types 'dog' and 'dog'
    Shared Sub Logical(c As Char, n As Integer, d As Dog)
        Dim r1 = c And n
        Dim r2 = d Or d
    End Sub

    ' AndAlso и OrElse: операнды должны приводиться к Boolean
    ' Ошибка: Operator 'AndAlso' is not defined for types 'dog' and 'Boolean'
    ' Ошибка: Operator 'OrElse' is not defined for types 'Boolean' and 'dog'
    Shared Sub ShortCircuit(d As Dog, b As Boolean)
        Dim r1 = d AndAlso b
        Dim r2 = b OrElse d
    End Sub

    ' Унарные операторы
    ' Ошибка: Operator 'Not' is not defined for type 'dog'
    ' Ошибка: Operator '-' is not defined for type 'Char'
    ' Ошибка: Operator '+' is not defined for type 'dog'
    Shared Sub Unary(c As Char, d As Dog)
        Dim r1 = Not d
        Dim r2 = -c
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

    ' Все допустимые операции над парами типов (типы операндов: Integer, Single, Boolean, Char, String,
    ' Dog, Cat, Puppy, Integer(), String(), Integer(,) и литерал Nothing). Ошибок нет
    ' Is и IsNot: любые два ссылочных типа (классы, String, массивы, Nothing), родственные или нет; Integer, Single, Boolean и Char не подходят
    Shared Sub ValidIs(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = s Is s
        Dim r2 = s Is d
        Dim r3 = s Is k
        Dim r4 = s Is p
        Dim r5 = s Is ia
        Dim r6 = s Is sa
        Dim r7 = s Is m
        Dim r8 = s Is Nothing
        Dim r9 = d Is s
        Dim r10 = d Is d
        Dim r11 = d Is k
        Dim r12 = d Is p
        Dim r13 = d Is ia
        Dim r14 = d Is sa
        Dim r15 = d Is m
        Dim r16 = d Is Nothing
        Dim r17 = k Is s
        Dim r18 = k Is d
        Dim r19 = k Is k
        Dim r20 = k Is p
        Dim r21 = k Is ia
        Dim r22 = k Is sa
        Dim r23 = k Is m
        Dim r24 = k Is Nothing
        Dim r25 = p Is s
        Dim r26 = p Is d
        Dim r27 = p Is k
        Dim r28 = p Is p
        Dim r29 = p Is ia
        Dim r30 = p Is sa
        Dim r31 = p Is m
        Dim r32 = p Is Nothing
        Dim r33 = ia Is s
        Dim r34 = ia Is d
        Dim r35 = ia Is k
        Dim r36 = ia Is p
        Dim r37 = ia Is ia
        Dim r38 = ia Is sa
        Dim r39 = ia Is m
        Dim r40 = ia Is Nothing
        Dim r41 = sa Is s
        Dim r42 = sa Is d
        Dim r43 = sa Is k
        Dim r44 = sa Is p
        Dim r45 = sa Is ia
        Dim r46 = sa Is sa
        Dim r47 = sa Is m
        Dim r48 = sa Is Nothing
        Dim r49 = m Is s
        Dim r50 = m Is d
        Dim r51 = m Is k
        Dim r52 = m Is p
        Dim r53 = m Is ia
        Dim r54 = m Is sa
        Dim r55 = m Is m
        Dim r56 = m Is Nothing
        Dim r57 = Nothing Is s
        Dim r58 = Nothing Is d
        Dim r59 = Nothing Is k
        Dim r60 = Nothing Is p
        Dim r61 = Nothing Is ia
        Dim r62 = Nothing Is sa
        Dim r63 = Nothing Is m
        Dim r64 = Nothing Is Nothing
    End Sub

    Shared Sub ValidIsNot(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = s IsNot s
        Dim r2 = s IsNot d
        Dim r3 = s IsNot k
        Dim r4 = s IsNot p
        Dim r5 = s IsNot ia
        Dim r6 = s IsNot sa
        Dim r7 = s IsNot m
        Dim r8 = s IsNot Nothing
        Dim r9 = d IsNot s
        Dim r10 = d IsNot d
        Dim r11 = d IsNot k
        Dim r12 = d IsNot p
        Dim r13 = d IsNot ia
        Dim r14 = d IsNot sa
        Dim r15 = d IsNot m
        Dim r16 = d IsNot Nothing
        Dim r17 = k IsNot s
        Dim r18 = k IsNot d
        Dim r19 = k IsNot k
        Dim r20 = k IsNot p
        Dim r21 = k IsNot ia
        Dim r22 = k IsNot sa
        Dim r23 = k IsNot m
        Dim r24 = k IsNot Nothing
        Dim r25 = p IsNot s
        Dim r26 = p IsNot d
        Dim r27 = p IsNot k
        Dim r28 = p IsNot p
        Dim r29 = p IsNot ia
        Dim r30 = p IsNot sa
        Dim r31 = p IsNot m
        Dim r32 = p IsNot Nothing
        Dim r33 = ia IsNot s
        Dim r34 = ia IsNot d
        Dim r35 = ia IsNot k
        Dim r36 = ia IsNot p
        Dim r37 = ia IsNot ia
        Dim r38 = ia IsNot sa
        Dim r39 = ia IsNot m
        Dim r40 = ia IsNot Nothing
        Dim r41 = sa IsNot s
        Dim r42 = sa IsNot d
        Dim r43 = sa IsNot k
        Dim r44 = sa IsNot p
        Dim r45 = sa IsNot ia
        Dim r46 = sa IsNot sa
        Dim r47 = sa IsNot m
        Dim r48 = sa IsNot Nothing
        Dim r49 = m IsNot s
        Dim r50 = m IsNot d
        Dim r51 = m IsNot k
        Dim r52 = m IsNot p
        Dim r53 = m IsNot ia
        Dim r54 = m IsNot sa
        Dim r55 = m IsNot m
        Dim r56 = m IsNot Nothing
        Dim r57 = Nothing IsNot s
        Dim r58 = Nothing IsNot d
        Dim r59 = Nothing IsNot k
        Dim r60 = Nothing IsNot p
        Dim r61 = Nothing IsNot ia
        Dim r62 = Nothing IsNot sa
        Dim r63 = Nothing IsNot m
        Dim r64 = Nothing IsNot Nothing
    End Sub

    ' & (склейка): подходят String, Char, числа, Boolean и Nothing (Nothing это пустая строка); не подходят классы и массивы
    Shared Sub ValidConcat(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n & n
        Dim r2 = n & f
        Dim r3 = n & b
        Dim r4 = n & c
        Dim r5 = n & s
        Dim r6 = n & Nothing
        Dim r7 = f & n
        Dim r8 = f & f
        Dim r9 = f & b
        Dim r10 = f & c
        Dim r11 = f & s
        Dim r12 = f & Nothing
        Dim r13 = b & n
        Dim r14 = b & f
        Dim r15 = b & b
        Dim r16 = b & c
        Dim r17 = b & s
        Dim r18 = b & Nothing
        Dim r19 = c & n
        Dim r20 = c & f
        Dim r21 = c & b
        Dim r22 = c & c
        Dim r23 = c & s
        Dim r24 = c & Nothing
        Dim r25 = s & n
        Dim r26 = s & f
        Dim r27 = s & b
        Dim r28 = s & c
        Dim r29 = s & s
        Dim r30 = s & Nothing
        Dim r31 = Nothing & n
        Dim r32 = Nothing & f
        Dim r33 = Nothing & b
        Dim r34 = Nothing & c
        Dim r35 = Nothing & s
        Dim r36 = Nothing & Nothing
    End Sub

    ' +: два числа, число со String или Boolean, склейка String и Char, Nothing это 0 или пустая строка
    Shared Sub ValidAdd(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n + n
        Dim r2 = n + f
        Dim r3 = n + b
        Dim r4 = n + s
        Dim r5 = n + Nothing
        Dim r6 = f + n
        Dim r7 = f + f
        Dim r8 = f + b
        Dim r9 = f + s
        Dim r10 = f + Nothing
        Dim r11 = b + n
        Dim r12 = b + f
        Dim r13 = b + b
        Dim r14 = b + s
        Dim r15 = b + Nothing
        Dim r16 = c + c
        Dim r17 = c + s
        Dim r18 = c + Nothing
        Dim r19 = s + n
        Dim r20 = s + f
        Dim r21 = s + b
        Dim r22 = s + c
        Dim r23 = s + s
        Dim r24 = s + Nothing
        Dim r25 = Nothing + n
        Dim r26 = Nothing + f
        Dim r27 = Nothing + b
        Dim r28 = Nothing + c
        Dim r29 = Nothing + s
        Dim r30 = Nothing + Nothing
    End Sub

    ' - * / \ Mod ^: числа, Boolean и String как числа, Nothing это 0; Char, классы и массивы не подходят
    Shared Sub ValidSub(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n - n
        Dim r2 = n - f
        Dim r3 = n - b
        Dim r4 = n - s
        Dim r5 = n - Nothing
        Dim r6 = f - n
        Dim r7 = f - f
        Dim r8 = f - b
        Dim r9 = f - s
        Dim r10 = f - Nothing
        Dim r11 = b - n
        Dim r12 = b - f
        Dim r13 = b - b
        Dim r14 = b - s
        Dim r15 = b - Nothing
        Dim r16 = s - n
        Dim r17 = s - f
        Dim r18 = s - b
        Dim r19 = s - s
        Dim r20 = s - Nothing
        Dim r21 = Nothing - n
        Dim r22 = Nothing - f
        Dim r23 = Nothing - b
        Dim r24 = Nothing - s
        Dim r25 = Nothing - Nothing
    End Sub

    Shared Sub ValidMul(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n * n
        Dim r2 = n * f
        Dim r3 = n * b
        Dim r4 = n * s
        Dim r5 = n * Nothing
        Dim r6 = f * n
        Dim r7 = f * f
        Dim r8 = f * b
        Dim r9 = f * s
        Dim r10 = f * Nothing
        Dim r11 = b * n
        Dim r12 = b * f
        Dim r13 = b * b
        Dim r14 = b * s
        Dim r15 = b * Nothing
        Dim r16 = s * n
        Dim r17 = s * f
        Dim r18 = s * b
        Dim r19 = s * s
        Dim r20 = s * Nothing
        Dim r21 = Nothing * n
        Dim r22 = Nothing * f
        Dim r23 = Nothing * b
        Dim r24 = Nothing * s
        Dim r25 = Nothing * Nothing
    End Sub

    Shared Sub ValidDiv(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n / n
        Dim r2 = n / f
        Dim r3 = n / b
        Dim r4 = n / s
        Dim r5 = n / Nothing
        Dim r6 = f / n
        Dim r7 = f / f
        Dim r8 = f / b
        Dim r9 = f / s
        Dim r10 = f / Nothing
        Dim r11 = b / n
        Dim r12 = b / f
        Dim r13 = b / b
        Dim r14 = b / s
        Dim r15 = b / Nothing
        Dim r16 = s / n
        Dim r17 = s / f
        Dim r18 = s / b
        Dim r19 = s / s
        Dim r20 = s / Nothing
        Dim r21 = Nothing / n
        Dim r22 = Nothing / f
        Dim r23 = Nothing / b
        Dim r24 = Nothing / s
        Dim r25 = Nothing / Nothing
    End Sub

    Shared Sub ValidFloorDiv(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n \ n
        Dim r2 = n \ f
        Dim r3 = n \ b
        Dim r4 = n \ s
        Dim r5 = n \ Nothing
        Dim r6 = f \ n
        Dim r7 = f \ f
        Dim r8 = f \ b
        Dim r9 = f \ s
        Dim r10 = f \ Nothing
        Dim r11 = b \ n
        Dim r12 = b \ f
        Dim r13 = b \ b
        Dim r14 = b \ s
        Dim r15 = b \ Nothing
        Dim r16 = s \ n
        Dim r17 = s \ f
        Dim r18 = s \ b
        Dim r19 = s \ s
        Dim r20 = s \ Nothing
        Dim r21 = Nothing \ n
        Dim r22 = Nothing \ f
        Dim r23 = Nothing \ b
        Dim r24 = Nothing \ s
    End Sub

    Shared Sub ValidMod(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n Mod n
        Dim r2 = n Mod f
        Dim r3 = n Mod b
        Dim r4 = n Mod s
        Dim r5 = n Mod Nothing
        Dim r6 = f Mod n
        Dim r7 = f Mod f
        Dim r8 = f Mod b
        Dim r9 = f Mod s
        Dim r10 = f Mod Nothing
        Dim r11 = b Mod n
        Dim r12 = b Mod f
        Dim r13 = b Mod b
        Dim r14 = b Mod s
        Dim r15 = b Mod Nothing
        Dim r16 = s Mod n
        Dim r17 = s Mod f
        Dim r18 = s Mod b
        Dim r19 = s Mod s
        Dim r20 = s Mod Nothing
        Dim r21 = Nothing Mod n
        Dim r22 = Nothing Mod f
        Dim r23 = Nothing Mod b
        Dim r24 = Nothing Mod s
    End Sub

    Shared Sub ValidPow(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n ^ n
        Dim r2 = n ^ f
        Dim r3 = n ^ b
        Dim r4 = n ^ s
        Dim r5 = n ^ Nothing
        Dim r6 = f ^ n
        Dim r7 = f ^ f
        Dim r8 = f ^ b
        Dim r9 = f ^ s
        Dim r10 = f ^ Nothing
        Dim r11 = b ^ n
        Dim r12 = b ^ f
        Dim r13 = b ^ b
        Dim r14 = b ^ s
        Dim r15 = b ^ Nothing
        Dim r16 = s ^ n
        Dim r17 = s ^ f
        Dim r18 = s ^ b
        Dim r19 = s ^ s
        Dim r20 = s ^ Nothing
        Dim r21 = Nothing ^ n
        Dim r22 = Nothing ^ f
        Dim r23 = Nothing ^ b
        Dim r24 = Nothing ^ s
        Dim r25 = Nothing ^ Nothing
    End Sub

    ' Сравнения = <> < <= > >=: числа, Boolean и String между собой, String с Char, Char с Char, классы и массивы только с Nothing (= и <>)
    Shared Sub ValidEq(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n = n
        Dim r2 = n = f
        Dim r3 = n = b
        Dim r4 = n = s
        Dim r5 = n = Nothing
        Dim r6 = f = n
        Dim r7 = f = f
        Dim r8 = f = b
        Dim r9 = f = s
        Dim r10 = f = Nothing
        Dim r11 = b = n
        Dim r12 = b = f
        Dim r13 = b = b
        Dim r14 = b = s
        Dim r15 = b = Nothing
        Dim r16 = c = c
        Dim r17 = c = s
        Dim r18 = c = Nothing
        Dim r19 = s = n
        Dim r20 = s = f
        Dim r21 = s = b
        Dim r22 = s = c
        Dim r23 = s = s
        Dim r24 = s = Nothing
        Dim r25 = Nothing = n
        Dim r26 = Nothing = f
        Dim r27 = Nothing = b
        Dim r28 = Nothing = c
        Dim r29 = Nothing = s
        Dim r30 = Nothing = Nothing
    End Sub

    Shared Sub ValidNeq(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n <> n
        Dim r2 = n <> f
        Dim r3 = n <> b
        Dim r4 = n <> s
        Dim r5 = n <> Nothing
        Dim r6 = f <> n
        Dim r7 = f <> f
        Dim r8 = f <> b
        Dim r9 = f <> s
        Dim r10 = f <> Nothing
        Dim r11 = b <> n
        Dim r12 = b <> f
        Dim r13 = b <> b
        Dim r14 = b <> s
        Dim r15 = b <> Nothing
        Dim r16 = c <> c
        Dim r17 = c <> s
        Dim r18 = c <> Nothing
        Dim r19 = s <> n
        Dim r20 = s <> f
        Dim r21 = s <> b
        Dim r22 = s <> c
        Dim r23 = s <> s
        Dim r24 = s <> Nothing
        Dim r25 = Nothing <> n
        Dim r26 = Nothing <> f
        Dim r27 = Nothing <> b
        Dim r28 = Nothing <> c
        Dim r29 = Nothing <> s
        Dim r30 = Nothing <> Nothing
    End Sub

    Shared Sub ValidLt(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n < n
        Dim r2 = n < f
        Dim r3 = n < b
        Dim r4 = n < s
        Dim r5 = n < Nothing
        Dim r6 = f < n
        Dim r7 = f < f
        Dim r8 = f < b
        Dim r9 = f < s
        Dim r10 = f < Nothing
        Dim r11 = b < n
        Dim r12 = b < f
        Dim r13 = b < b
        Dim r14 = b < s
        Dim r15 = b < Nothing
        Dim r16 = c < c
        Dim r17 = c < s
        Dim r18 = c < Nothing
        Dim r19 = s < n
        Dim r20 = s < f
        Dim r21 = s < b
        Dim r22 = s < c
        Dim r23 = s < s
        Dim r24 = s < Nothing
        Dim r25 = Nothing < n
        Dim r26 = Nothing < f
        Dim r27 = Nothing < b
        Dim r28 = Nothing < c
        Dim r29 = Nothing < s
        Dim r30 = Nothing < Nothing
    End Sub

    Shared Sub ValidLte(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n <= n
        Dim r2 = n <= f
        Dim r3 = n <= b
        Dim r4 = n <= s
        Dim r5 = n <= Nothing
        Dim r6 = f <= n
        Dim r7 = f <= f
        Dim r8 = f <= b
        Dim r9 = f <= s
        Dim r10 = f <= Nothing
        Dim r11 = b <= n
        Dim r12 = b <= f
        Dim r13 = b <= b
        Dim r14 = b <= s
        Dim r15 = b <= Nothing
        Dim r16 = c <= c
        Dim r17 = c <= s
        Dim r18 = c <= Nothing
        Dim r19 = s <= n
        Dim r20 = s <= f
        Dim r21 = s <= b
        Dim r22 = s <= c
        Dim r23 = s <= s
        Dim r24 = s <= Nothing
        Dim r25 = Nothing <= n
        Dim r26 = Nothing <= f
        Dim r27 = Nothing <= b
        Dim r28 = Nothing <= c
        Dim r29 = Nothing <= s
        Dim r30 = Nothing <= Nothing
    End Sub

    Shared Sub ValidGt(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n > n
        Dim r2 = n > f
        Dim r3 = n > b
        Dim r4 = n > s
        Dim r5 = n > Nothing
        Dim r6 = f > n
        Dim r7 = f > f
        Dim r8 = f > b
        Dim r9 = f > s
        Dim r10 = f > Nothing
        Dim r11 = b > n
        Dim r12 = b > f
        Dim r13 = b > b
        Dim r14 = b > s
        Dim r15 = b > Nothing
        Dim r16 = c > c
        Dim r17 = c > s
        Dim r18 = c > Nothing
        Dim r19 = s > n
        Dim r20 = s > f
        Dim r21 = s > b
        Dim r22 = s > c
        Dim r23 = s > s
        Dim r24 = s > Nothing
        Dim r25 = Nothing > n
        Dim r26 = Nothing > f
        Dim r27 = Nothing > b
        Dim r28 = Nothing > c
        Dim r29 = Nothing > s
        Dim r30 = Nothing > Nothing
    End Sub

    Shared Sub ValidGte(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n >= n
        Dim r2 = n >= f
        Dim r3 = n >= b
        Dim r4 = n >= s
        Dim r5 = n >= Nothing
        Dim r6 = f >= n
        Dim r7 = f >= f
        Dim r8 = f >= b
        Dim r9 = f >= s
        Dim r10 = f >= Nothing
        Dim r11 = b >= n
        Dim r12 = b >= f
        Dim r13 = b >= b
        Dim r14 = b >= s
        Dim r15 = b >= Nothing
        Dim r16 = c >= c
        Dim r17 = c >= s
        Dim r18 = c >= Nothing
        Dim r19 = s >= n
        Dim r20 = s >= f
        Dim r21 = s >= b
        Dim r22 = s >= c
        Dim r23 = s >= s
        Dim r24 = s >= Nothing
        Dim r25 = Nothing >= n
        Dim r26 = Nothing >= f
        Dim r27 = Nothing >= b
        Dim r28 = Nothing >= c
        Dim r29 = Nothing >= s
        Dim r30 = Nothing >= Nothing
    End Sub

    ' And и Or: два Boolean, Boolean со String, числа побитово; Char, классы и массивы не подходят
    Shared Sub ValidAnd(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n And n
        Dim r2 = n And f
        Dim r3 = n And b
        Dim r4 = n And s
        Dim r5 = n And Nothing
        Dim r6 = f And n
        Dim r7 = f And f
        Dim r8 = f And b
        Dim r9 = f And s
        Dim r10 = f And Nothing
        Dim r11 = b And n
        Dim r12 = b And f
        Dim r13 = b And b
        Dim r14 = b And s
        Dim r15 = b And Nothing
        Dim r16 = s And n
        Dim r17 = s And f
        Dim r18 = s And b
        Dim r19 = s And s
        Dim r20 = s And Nothing
        Dim r21 = Nothing And n
        Dim r22 = Nothing And f
        Dim r23 = Nothing And b
        Dim r24 = Nothing And s
        Dim r25 = Nothing And Nothing
    End Sub

    Shared Sub ValidOr(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n Or n
        Dim r2 = n Or f
        Dim r3 = n Or b
        Dim r4 = n Or s
        Dim r5 = n Or Nothing
        Dim r6 = f Or n
        Dim r7 = f Or f
        Dim r8 = f Or b
        Dim r9 = f Or s
        Dim r10 = f Or Nothing
        Dim r11 = b Or n
        Dim r12 = b Or f
        Dim r13 = b Or b
        Dim r14 = b Or s
        Dim r15 = b Or Nothing
        Dim r16 = s Or n
        Dim r17 = s Or f
        Dim r18 = s Or b
        Dim r19 = s Or s
        Dim r20 = s Or Nothing
        Dim r21 = Nothing Or n
        Dim r22 = Nothing Or f
        Dim r23 = Nothing Or b
        Dim r24 = Nothing Or s
        Dim r25 = Nothing Or Nothing
    End Sub

    ' AndAlso и OrElse: операнды приводятся к Boolean (числа, строки), Char, классы и массивы не подходят
    Shared Sub ValidAndAlso(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n AndAlso n
        Dim r2 = n AndAlso f
        Dim r3 = n AndAlso b
        Dim r4 = n AndAlso s
        Dim r5 = n AndAlso Nothing
        Dim r6 = f AndAlso n
        Dim r7 = f AndAlso f
        Dim r8 = f AndAlso b
        Dim r9 = f AndAlso s
        Dim r10 = f AndAlso Nothing
        Dim r11 = b AndAlso n
        Dim r12 = b AndAlso f
        Dim r13 = b AndAlso b
        Dim r14 = b AndAlso s
        Dim r15 = b AndAlso Nothing
        Dim r16 = s AndAlso n
        Dim r17 = s AndAlso f
        Dim r18 = s AndAlso b
        Dim r19 = s AndAlso s
        Dim r20 = s AndAlso Nothing
        Dim r21 = Nothing AndAlso n
        Dim r22 = Nothing AndAlso f
        Dim r23 = Nothing AndAlso b
        Dim r24 = Nothing AndAlso s
        Dim r25 = Nothing AndAlso Nothing
    End Sub

    Shared Sub ValidOrElse(n As Integer, f As Single, b As Boolean, c As Char, s As String, d As Dog, k As Cat, p As Puppy, ia As Integer(), sa As String(), m As Integer(,))
        Dim r1 = n OrElse n
        Dim r2 = n OrElse f
        Dim r3 = n OrElse b
        Dim r4 = n OrElse s
        Dim r5 = n OrElse Nothing
        Dim r6 = f OrElse n
        Dim r7 = f OrElse f
        Dim r8 = f OrElse b
        Dim r9 = f OrElse s
        Dim r10 = f OrElse Nothing
        Dim r11 = b OrElse n
        Dim r12 = b OrElse f
        Dim r13 = b OrElse b
        Dim r14 = b OrElse s
        Dim r15 = b OrElse Nothing
        Dim r16 = s OrElse n
        Dim r17 = s OrElse f
        Dim r18 = s OrElse b
        Dim r19 = s OrElse s
        Dim r20 = s OrElse Nothing
        Dim r21 = Nothing OrElse n
        Dim r22 = Nothing OrElse f
        Dim r23 = Nothing OrElse b
        Dim r24 = Nothing OrElse s
        Dim r25 = Nothing OrElse Nothing
    End Sub

    ' Унарные - + Not: числа, Boolean, String и Nothing; Char, классы и массивы не подходят
    Shared Sub ValidUnary(n As Integer, f As Single, b As Boolean, s As String)
        Dim r1 = - n
        Dim r2 = - f
        Dim r3 = - b
        Dim r4 = - s
        Dim r5 = - Nothing
        Dim r6 = + n
        Dim r7 = + f
        Dim r8 = + b
        Dim r9 = + s
        Dim r10 = + Nothing
        Dim r11 = Not n
        Dim r12 = Not f
        Dim r13 = Not b
        Dim r14 = Not s
        Dim r15 = Not Nothing
    End Sub
End Class
