' Вспомогательный класс, ошибок нет
Class Dog
    Public Shared Sub Run()
    End Sub
End Class

Class Main
    Public Const Limit = 10
    Public Shared Total As Integer

    Shared Sub Main()
    End Sub

    ' Повторное объявление переменной в одном блоке
    ' Ошибка: Variable 'a' is already declared in this method
    Shared Sub DuplicateVariable()
        Dim a As Integer = 1
        Dim a As Integer = 2
    End Sub

    ' Повторное объявление во вложенном блоке: имя ещё видно
    ' Ошибка: Variable 'a' is already declared in this method
    Shared Sub DuplicateInNestedBlock()
        Dim a As Integer = 1
        If True Then
            Dim a As Integer = 2
        End If
    End Sub

    ' Локальная переменная с именем параметра
    ' Ошибка: Variable 'p' is already declared in this method
    Shared Sub DuplicateOfParameter(p As Integer)
        Dim p As Integer = 2
    End Sub

    ' Имя объявлено во вложенном блоке, а затем во внешнем: областью видимости переменной является весь блок
    ' Ошибка: Variable 'y' conflicts with a variable of the same name declared in a nested block
    Shared Sub DeclaredInNestedThenOuter()
        If True Then
            Dim y As Integer = 1
        End If
        Dim y As Integer = 2
    End Sub

    ' То же для переменной цикла For и For Each
    ' Ошибка: Variable 'i' conflicts with a variable of the same name declared in a nested block
    ' Ошибка: Variable 'v' conflicts with a variable of the same name declared in a nested block
    Shared Sub LoopVariableThenOuter(a() As Integer)
        For i As Integer = 1 To 2
        Next
        Dim i As Integer = 5
        For Each v As Integer In a
        Next
        Dim v As Integer = 5
    End Sub

    ' Вложенный блок не обязан быть прямым потомком: имя объявлено через два уровня
    ' Ошибка: Variable 'z' conflicts with a variable of the same name declared in a nested block
    Shared Sub TwoLevelsDeep()
        If True Then
            While True
                Dim z As Integer = 1
            End While
        End If
        Dim z As Integer = 2
    End Sub

    ' То же для блока Select Case и Case
    ' Ошибка: Variable 'r' conflicts with a variable of the same name declared in a nested block
    Shared Sub SelectBlockThenOuter(n As Integer)
        Select Case n
            Case 1
                Dim r As Integer = 1
        End Select
        Dim r As Integer = 2
    End Sub

    ' Блок объявляет имя в самом блоке после того, как оно было объявлено глубже
    ' Ошибка: Variable 'q' conflicts with a variable of the same name declared in a nested block
    Shared Sub InnerBlockThenOwn()
        If True Then
            If True Then
                Dim q As Integer = 1
            End If
            Dim q As Integer = 2
        End If
    End Sub

    ' Переменная из блока не видна после его завершения
    ' Ошибка: Name 'inner' is not declared
    Shared Sub OutOfScope()
        If True Then
            Dim inner As Integer = 1
        End If
        inner = 2
    End Sub

    ' Тип нельзя вывести из Nothing
    ' Ошибка: Cannot infer the type of variable 'x' from Nothing
    Shared Sub InferFromNothing()
        Dim x = Nothing
    End Sub

    ' Константа без начального значения
    ' Ошибка: Constant 'k' requires an initializer
    Shared Sub ConstWithoutValue()
        Const k As Integer
    End Sub

    ' Константа не простого типа
    ' Ошибка: Constant 'o' must have a primitive or String type
    Shared Sub ConstOfClassType()
        Const o As Dog = Nothing
    End Sub

    ' Значение константы не вычисляется при компиляции
    ' Ошибка: Initializer of constant 'k' must be a constant expression
    Shared Sub ConstFromVariable()
        Dim a As Integer = 1
        Const k As Integer = a
    End Sub

    ' Значение константы использует необъявленное имя: дополнительно значение не является константным выражением
    ' Ошибка: Name 'missing' is not declared
    ' Ошибка: Initializer of constant 'k' must be a constant expression
    Shared Sub ConstFromUndeclared()
        Const k As Integer = missing
    End Sub

    ' Присваивание локальной константе: обычное и составное присваивание дают по ошибке
    ' Ошибка: Constant 'k' cannot be the target of an assignment
    ' Ошибка: Constant 'k' cannot be the target of an assignment
    Shared Sub AssignToLocalConst()
        Const k As Integer = 1
        k = 2
        k += 1
    End Sub

    ' Присваивание константе класса и встроенному полю только для чтения
    ' Ошибка: Constant 'limit' cannot be the target of an assignment
    ' Ошибка: Constant 'maxvalue' cannot be the target of an assignment
    ' Ошибка: Constant 'empty' cannot be the target of an assignment
    Shared Sub AssignToConstFields()
        Limit = 5
        Integer.MaxValue = 1
        String.Empty = "x"
    End Sub

    ' Присваивание методу
    ' Ошибка: This expression is a value and cannot be the target of an assignment
    Shared Sub AssignToMethod()
        Run = 1
    End Sub

    Shared Sub Run()
    End Sub

    ' Присваивание символу строки
    ' Ошибка: Characters of a String are read-only
    Shared Sub AssignToStringChar()
        Dim s As String = "abc"
        s(0) = "x"c
    End Sub

    ' Присваивание свойству Length у массива и у строки
    ' Ошибка: 'Length' is read-only
    ' Ошибка: Constant 'length' cannot be the target of an assignment
    Shared Sub AssignToLength()
        Dim a(1) As Integer
        a.Length = 5
        Dim s As String = "abc"
        s.Length = 5
    End Sub

    ' Выражение, которое не является вызовом, как оператор
    ' Ошибка: Expression is not a method call and cannot be used as a statement
    Shared Sub ExpressionAsStatement()
        Dim x As Integer = 1
        x + 1
    End Sub

    ' Выражение-имя переменной как оператор
    ' Ошибка: Expression is not a method call and cannot be used as a statement
    Shared Sub NameAsStatement()
        Dim x As Integer = 1
        x
    End Sub
End Class
