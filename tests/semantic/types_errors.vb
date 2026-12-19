' Вспомогательные классы, ошибок нет
Class Animal
End Class

Class Dog
    Inherits Animal
End Class

Class Cat
End Class

' То же в инициализаторе поля
' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in field initializer
Class FieldInit
    Private Shared Field As Integer = New Dog()
End Class

Class Main
    Shared Sub Main()
    End Sub

    ' Объект класса нельзя привести к Integer
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in variable initializer
    Shared Sub ClassToInteger()
        Dim n As Integer = New Dog()
    End Sub

    ' Integer нельзя привести к классу
    ' Ошибка: Cannot implicitly convert 'Integer' to 'dog' in variable initializer
    Shared Sub IntegerToClass()
        Dim d As Dog = 5
    End Sub

    ' Integer нельзя привести к массиву
    ' Ошибка: Cannot implicitly convert 'Integer' to 'Integer()' in variable initializer
    Shared Sub IntegerToArray()
        Dim a() As Integer = 5
    End Sub

    ' Несвязанные классы нельзя привести друг к другу
    ' Ошибка: Cannot implicitly convert 'dog' to 'cat' in variable initializer
    Shared Sub UnrelatedClasses()
        Dim c As Cat = New Dog()
    End Sub

    ' То же при присваивании
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in assignment
    Shared Sub InAssignment()
        Dim n As Integer = 0
        n = New Dog()
    End Sub

    ' То же в Return
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in Return
    Shared Function InReturn() As Integer
        Return New Dog()
    End Function

    ' То же в значении Optional-параметра: дополнительно значение не является константой
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in default value of an optional parameter
    ' Ошибка: Default value of parameter 'p' must be a constant expression
    Shared Sub InOptionalDefault(Optional p As Integer = New Dog())
    End Sub

    ' То же в элементе литерала массива
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in array initializer
    Shared Sub InArrayLiteral()
        Dim a() As Integer = {New Dog()}
    End Sub

    ' Граница массива должна быть Integer
    ' Ошибка: array bound must be Integer, got 'dog'
    Shared Sub ArrayBound()
        Dim a(New Dog()) As Integer
    End Sub

    ' Нельзя привести массив к другому типу элементов
    ' Ошибка: Cannot implicitly convert 'Integer()' to 'String()' in variable initializer
    Shared Sub ArrayOfOtherType()
        Dim ints() As Integer = {1, 2}
        Dim strs() As String = ints
    End Sub

    ' Значение, которое ничего не возвращает, нельзя использовать как значение
    ' Ошибка: This expression does not produce a value
    Shared Sub SubAsValue()
        Dim x = Nothing2()
    End Sub

    Shared Sub Nothing2()
    End Sub

    ' Объект нельзя привести к строке и к Boolean
    ' Ошибка: Cannot implicitly convert 'dog' to 'String' in variable initializer
    ' Ошибка: Cannot implicitly convert 'dog' to 'Boolean' in variable initializer
    Shared Sub ObjectToPrimitive(d As Dog)
        Dim s As String = d
        Dim b As Boolean = d
    End Sub

    ' Массив нельзя привести к простому типу и к строке
    ' Ошибка: Cannot implicitly convert 'Integer()' to 'Integer' in variable initializer
    ' Ошибка: Cannot implicitly convert 'Integer()' to 'String' in variable initializer
    Shared Sub ArrayToPrimitive(a() As Integer)
        Dim n As Integer = a
        Dim s As String = a
    End Sub

    ' Присваивание неподходящего типа элементу массива и полю
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in assignment
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in assignment
    Shared Sub AssignToElementAndField(a() As Integer, d As Dog)
        a(0) = d
        Total = d
    End Sub

    Shared Total As Integer

    ' Составное присваивание с неподходящим типом
    ' Ошибка: Operator '+' is not defined for types 'Integer' and 'dog'
    Shared Sub CompoundAssignmentType(d As Dog)
        Dim n As Integer = 0
        n += d
    End Sub
End Class
