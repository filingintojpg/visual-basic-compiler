' Поля, которые используются в значениях по умолчанию, ошибок нет
Class Main
    Public Shared Limit As Integer
    Public Instance As Integer

    Shared Sub Main()
    End Sub

    ' Функция без единого Return
    ' Ошибка: Function 'noreturn' must return a value of type 'Integer'
    Shared Function NoReturn() As Integer
    End Function

    ' Необъявленный тип результата: дополнительных ошибок о Return нет
    ' Ошибка: Type 'ghost' is not declared
    Shared Function GhostResult() As Ghost
    End Function

    ' Return со значением в процедуре
    ' Ошибка: A Sub or a constructor cannot return a value
    Shared Sub ReturnInSub()
        Return 1
    End Sub

    ' Return без значения в функции: сообщается одна ошибка, пустой Return считается возвратом
    ' Ошибка: Function 'emptyreturn' must return a value
    Shared Function EmptyReturn() As Integer
        Return
    End Function

    ' Значение по умолчанию Optional-параметра не константа
    ' Ошибка: Default value of parameter 'p' must be a constant expression
    Shared Sub OptionalNotConstant(Optional p As Integer = Limit)
    End Sub

    ' Значение по умолчанию Optional-параметра использует поле экземпляра: дополнительно значение не является константой
    ' Ошибка: Cannot refer to instance field 'instance' from a Shared context
    ' Ошибка: Default value of parameter 'p' must be a constant expression
    Shared Sub OptionalInstanceField(Optional p As Integer = Instance)
    End Sub

    ' Значение по умолчанию Optional-параметра использует необъявленное имя: дополнительно значение не является константой
    ' Ошибка: Name 'missing' is not declared
    ' Ошибка: Default value of parameter 'p' must be a constant expression
    Shared Sub OptionalUndeclared(Optional p As Integer = missing)
    End Sub
End Class

' Return со значением в конструкторе
' Ошибка: A Sub or a constructor cannot return a value
Class ReturnInConstructor
    Public Sub New()
        Return 1
    End Sub
End Class

' Return со значением в Shared-конструкторе
' Ошибка: A Sub or a constructor cannot return a value
Class ReturnInSharedConstructor
    Shared Sub New()
        Return 1
    End Sub
End Class
