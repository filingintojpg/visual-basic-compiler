' Единственная точка входа, ошибок нет
Class Main
    Shared Sub Main()
    End Sub
End Class

' Повторное объявление класса
' Ошибка: Class 'twice' is already declared
Class Twice
End Class

Class Twice
End Class

' Наследование от необъявленного класса
' Ошибка: Class 'child' inherits from undefined class 'ghost'
Class Child
    Inherits Ghost
End Class

' Класс наследуется от самого себя
' Ошибка: Class 'selfish' cannot inherit from itself
Class Selfish
    Inherits Selfish
End Class

' Циклическое наследование: ошибка сообщается один раз, для первого класса цикла
' Ошибка: Cyclic inheritance involving class 'first'
Class First
    Inherits Second
End Class

Class Second
    Inherits First
End Class

' Поле с необъявленным типом
' Ошибка: Type 'ghost' is not declared
Class BadFieldType
    Private f As Ghost
End Class

' Необъявленный тип в параметре, в результате функции и в типе массива: по одной ошибке на каждое место
' Ошибка: Type 'ghost' is not declared
' Ошибка: Type 'ghost' is not declared
' Ошибка: Type 'ghost' is not declared
Class BadTypes
    Public Sub P(a As Ghost)
    End Sub

    Public Function F() As Ghost
        Return Nothing
    End Function

    Private Items As Ghost()
End Class

' Два поля с одним именем
' Ошибка: Field 'x' is already declared in class 'duplicatefields'
Class DuplicateFields
    Private x As Integer
    Private x As String
End Class

' Два метода с одинаковыми параметрами: тип результата методы не различает
' Ошибка: Method 'f(Integer)' is already declared in class 'duplicatemethods' with the same signature
Class DuplicateMethods
    Public Function F(a As Integer) As Integer
        Return a
    End Function

    Public Function F(b As Integer) As String
        Return "x"
    End Function
End Class

' Два конструктора с одинаковыми параметрами
' Ошибка: Method 'New(Integer)' is already declared in class 'duplicateconstructors' with the same signature
Class DuplicateConstructors
    Public Sub New(a As Integer)
    End Sub

    Public Sub New(b As Integer)
    End Sub
End Class

' Поле и метод с одним именем
' Ошибка: 'value' is already declared as a field in class 'fieldandmethod'
Class FieldAndMethod
    Private Value As Integer

    Public Sub Value()
    End Sub
End Class

' Два параметра с одним именем
' Ошибка: Parameter 'a' is declared twice in 'twoparams'
Class DuplicateParameters
    Public Sub TwoParams(a As Integer, a As String)
    End Sub
End Class

' Обязательный параметр после Optional
' Ошибка: Parameter 'b': required parameters cannot follow optional ones
Class OptionalOrder
    Public Sub F(Optional a As Integer = 1, b As Integer)
    End Sub
End Class

' Shared Sub New с параметрами
' Ошибка: Shared constructor cannot have parameters
Class SharedConstructorParameters
    Shared Sub New(a As Integer)
    End Sub
End Class
