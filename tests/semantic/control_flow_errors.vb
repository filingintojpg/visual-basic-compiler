' Вспомогательный класс, ошибок нет
Class Dog
End Class

Class LoopFieldBase
    Protected Step2 As Integer
    Private Secret As Integer
End Class

Class LoopField
    Inherits LoopFieldBase

    Private i As Integer
    Private Const Limit As Integer = 3
    Private Name As String
    Private Owner As LoopField

    ' Поле экземпляра как переменная цикла For без As в Shared-процедуре
    ' Ошибка: Cannot refer to instance field 'i' from a Shared context
    Public Shared Sub RunShared()
        For i = 1 To 3
        Next
    End Sub

    ' Константа как переменная цикла: счётчик цикла изменяется
    ' Ошибка: Constant 'limit' cannot be the target of an assignment
    Public Sub RunConstant()
        For Limit = 1 To 3
        Next
    End Sub

    ' Поле не числового типа как переменная цикла: строка и объект
    ' Ошибка: Loop variable 'name' must be numeric, got 'String'
    ' Ошибка: Loop variable 'owner' must be numeric, got 'loopfield'
    Public Sub RunNonNumeric()
        For Name = 1 To 3
        Next
        For Owner = 1 To 3
        Next
    End Sub

    ' Private-поле предка недоступно в наследнике
    ' Ошибка: Field 'secret' is Private and not accessible in this context
    Public Sub RunInaccessible()
        For Secret = 1 To 3
        Next
    End Sub
End Class

Class Main
    Shared Sub Main()
    End Sub

    ' Условия If и ElseIf не приводятся к Boolean
    ' Ошибка: If condition must be Boolean, got 'dog'
    ' Ошибка: ElseIf condition must be Boolean, got 'dog'
    Shared Sub IfConditions(d As Dog)
        If d Then
        ElseIf d Then
        End If
    End Sub

    ' Условие While не приводится к Boolean
    ' Ошибка: While condition must be Boolean, got 'dog'
    Shared Sub WhileCondition(d As Dog)
        While d
        End While
    End Sub

    ' Условия Do While, Do Until, Loop While и Loop Until не приводятся к Boolean
    ' Ошибка: While condition must be Boolean, got 'dog'
    ' Ошибка: Until condition must be Boolean, got 'dog'
    ' Ошибка: While condition must be Boolean, got 'dog'
    ' Ошибка: Until condition must be Boolean, got 'dog'
    Shared Sub DoConditions(d As Dog)
        Do While d
        Loop
        Do Until d
        Loop
        Do
        Loop While d
        Do
        Loop Until d
    End Sub

    ' Границы и шаг цикла For должны быть числами
    ' Ошибка: For bounds and step must be numeric, got 'String'
    ' Ошибка: For bounds and step must be numeric, got 'dog'
    ' Ошибка: For bounds and step must be numeric, got 'Boolean'
    Shared Sub ForBounds(d As Dog)
        For i As Integer = "a" To 3
        Next
        For j As Integer = 1 To d
        Next
        For k As Integer = 1 To 3 Step True
        Next
    End Sub

    ' Переменная цикла For не числового типа: объявленная с As и уже существующая
    ' Ошибка: Loop variable 's' must be numeric, got 'String'
    ' Ошибка: Loop variable 't' must be numeric, got 'String'
    Shared Sub ForVariableType()
        For s As String = 1 To 3
        Next
        Dim t As String = "a"
        For t = 1 To 3
        Next
    End Sub

    ' Переменная цикла For уже объявлена
    ' Ошибка: Variable 'i' is already declared in this method
    Shared Sub ForVariableRedeclared()
        Dim i As Integer = 0
        For i As Integer = 1 To 3
        Next
    End Sub

    ' Переменная цикла не видна после цикла
    ' Ошибка: Name 'j' is not declared
    Shared Sub ForVariableOutOfScope()
        For j = 1 To 3
        Next
        j = 5
    End Sub

    ' For Each: перебирать можно только массив или строку
    ' Ошибка: For Each can be applied only to arrays and strings, got 'Integer'
    ' Ошибка: For Each can be applied only to arrays and strings, got 'dog'
    Shared Sub ForEachContainer(n As Integer, d As Dog)
        For Each x In n
        Next
        For Each y In d
        Next
    End Sub

    ' Ошибка в выражении For Each не порождает лишних сообщений
    ' Ошибка: Name 'missing' is not declared
    Shared Sub ForEachContainerError()
        For Each x In missing
        Next
    End Sub

    ' Тип элемента многомерного массива не приводится к типу переменной For Each
    ' Ошибка: Cannot convert the element type 'Integer' to the type 'dog' of the loop variable
    Shared Sub ForEachMatrixVariableType(m As Integer(,))
        For Each d As Dog In m
        Next
    End Sub

    ' Ошибка в границе цикла For не порождает лишних сообщений
    ' Ошибка: Name 'missing' is not declared
    Shared Sub ForBoundError()
        For i As Integer = 1 To missing
        Next
    End Sub

    ' Тип элемента не приводится к типу переменной For Each
    ' Ошибка: Cannot convert the element type 'Integer' to the type 'dog' of the loop variable
    Shared Sub ForEachVariableType(a() As Integer)
        For Each d As Dog In a
        Next
    End Sub

    ' Select Case по значению, которое не является простым типом
    ' Ошибка: Select Case supports only Integer, Single, Boolean, Char and String, got 'dog'
    Shared Sub SelectSubject(d As Dog)
        Select Case d
            Case 1
        End Select
    End Sub

    ' Значение Case не сравнивается с выбираемым значением (ошибки Case сообщаются со строкой Select,
    ' поэтому каждый Select с ошибкой вынесен в отдельную процедуру)
    ' Ошибка: Case value of type 'dog' is not comparable with 'Integer'
    Shared Sub CaseValueType(n As Integer, d As Dog)
        Select Case n
            Case d
        End Select
    End Sub

    ' То же для границы диапазона
    ' Ошибка: Case value of type 'dog' is not comparable with 'Integer'
    Shared Sub CaseRangeType(n As Integer, d As Dog)
        Select Case n
            Case 1 To d
        End Select
    End Sub

    ' То же для сравнения с Is
    ' Ошибка: Case value of type 'dog' is not comparable with 'Integer'
    Shared Sub CaseIsType(n As Integer, d As Dog)
        Select Case n
            Case Is > d
        End Select
    End Sub

    ' Строка не сравнивается с объектом
    ' Ошибка: Case value of type 'dog' is not comparable with 'String'
    Shared Sub CaseStringWithObject(s As String, d As Dog)
        Select Case s
            Case d
        End Select
    End Sub

    ' У Boolean нет порядка: диапазон
    ' Ошибка: Boolean values cannot be compared with this operator
    Shared Sub CaseBooleanRange(b As Boolean)
        Select Case b
            Case False To True
        End Select
    End Sub

    ' У Boolean нет порядка: сравнение с Is
    ' Ошибка: Boolean values cannot be compared with this operator
    Shared Sub CaseBooleanIs(b As Boolean)
        Select Case b
            Case Is < True
        End Select
    End Sub

    ' Ошибка в выбираемом значении и в значении Case не порождает лишних сообщений
    ' Ошибка: Name 'missing' is not declared
    ' Ошибка: Name 'ghost' is not declared
    Shared Sub SelectErrors(n As Integer)
        Select Case missing
            Case 1
        End Select
        Select Case n
            Case ghost
        End Select
    End Sub

    ' Exit и Continue вне подходящего цикла
    ' Ошибка: This statement is not inside a For loop
    ' Ошибка: This statement is not inside a While loop
    ' Ошибка: This statement is not inside a Do loop
    ' Ошибка: 'Exit Select' is not inside a Select Case
    ' Ошибка: This statement is not inside a For loop
    ' Ошибка: This statement is not inside a While loop
    ' Ошибка: This statement is not inside a Do loop
    Shared Sub JumpsOutsideLoops()
        Exit For
        Exit While
        Exit Do
        Exit Select
        Continue For
        Continue While
        Continue Do
    End Sub

    ' Exit другого вида цикла внутри цикла не считается
    ' Ошибка: This statement is not inside a While loop
    ' Ошибка: This statement is not inside a For loop
    Shared Sub WrongKindOfLoop()
        For i = 1 To 3
            Exit While
        Next
        While True
            Exit For
        End While
    End Sub

    ' Exit Function в процедуре и Exit Sub в функции
    ' Ошибка: 'Exit Function' can be used only in a Function
    Shared Sub ExitFunctionInSub()
        Exit Function
    End Sub

    ' Ошибка: 'Exit Sub' can be used only in a Sub
    ' Ошибка: Function 'exitsubinfunction' must return a value of type 'Integer'
    Shared Function ExitSubInFunction() As Integer
        Exit Sub
    End Function
End Class
