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

    ' Ошибка в значении константы не порождает сообщения о константном выражении
    ' Ошибка: Name 'missing' is not declared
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
