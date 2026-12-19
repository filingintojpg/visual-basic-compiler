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

' Два метода с двумя одинаковыми параметрами: в сообщении перечислены все типы
' Ошибка: Method 'f(Integer, String)' is already declared in class 'duplicatetwoparams' with the same signature
Class DuplicateTwoParams
    Public Sub F(a As Integer, b As String)
    End Sub

    Public Sub F(x As Integer, y As String)
    End Sub
End Class

' Наследование от встроенного класса
' Ошибка: Class 'inheritsbuiltin' inherits from undefined class 'console'
Class InheritsBuiltin
    Inherits Console
End Class

' Константа-поле без значения
' Ошибка: Constant 'x' requires an initializer
Class ConstFieldWithoutValue
    Public Const X As Integer
End Class

' Константа-поле не простого типа
' Ошибка: Constant 'o' must have a primitive or String type
Class ConstFieldOfClassType
    Public Const O As ConstFieldWithoutValue = Nothing
End Class

' Значение константы-поля не вычисляется при компиляции
' Ошибка: Initializer of constant 'k' must be a constant expression
Class ConstFieldFromField
    Public Shared Total As Integer
    Public Const K As Integer = Total
End Class

' Константы-поля без типа зависят друг от друга по кругу: ошибка сообщается один раз, для первой константы цикла
' Ошибка: Type of field 'c' depends on itself
Class ConstCycle
    Public Const C = D
    Public Const D = C
End Class

' Константы с объявленным типом зависят друг от друга по кругу: ошибка один раз, для первой константы цикла
' Ошибка: Constant 'a' cannot depend on its own value
Class TypedConstCycle
    Public Const A As Integer = B
    Public Const B As Integer = A
End Class

' Константа с объявленным типом ссылается на саму себя
' Ошибка: Constant 'a' cannot depend on its own value
Class TypedConstSelf
    Public Const A As Integer = A
End Class

' Цикл из трёх констант через арифметику и If: ошибка один раз, остальные константы не затрагиваются
' Ошибка: Constant 'a' cannot depend on its own value
Class TypedConstLongCycle
    Public Const A As Integer = B + 1
    Public Const B As Integer = C * 2
    Public Const C As Integer = If(True, A, 1)
    Public Const Ok As Integer = 5
    Public Const Fine As Integer = Ok + 1
End Class

' Цикл из константы с типом и константы без типа
' Ошибка: Constant 'a' cannot depend on its own value
Class MixedConstCycle
    Public Const A As Integer = B
    Public Const B = A
End Class

' Цикл между константами разных классов
' Ошибка: Constant 'a' cannot depend on its own value
Class ConstCycleOne
    Public Const A As Integer = ConstCycleTwo.B
End Class

Class ConstCycleTwo
    Public Const B As Integer = ConstCycleOne.A
End Class

' Значение поля Shared использует поле экземпляра, Me и метод экземпляра
' Ошибка: Cannot refer to instance field 'x' from a Shared context
' Ошибка: 'Me' cannot be used in a Shared context
' Ошибка: Method 'foo' is not Shared; an object reference is required
Class SharedFieldInitializers
    Public x As Integer
    Public Shared A As Integer = x
    Public Shared B As Integer = Me.x
    Public Shared C As Integer = Foo()

    Public Function Foo() As Integer
        Return 1
    End Function
End Class

' Значение поля Shared использует поле-массив экземпляра
' Ошибка: Cannot refer to instance field 'items' from a Shared context
Class SharedFieldUsesArray
    Public Items(2) As Integer
    Public Shared First As Integer = Items(0)
End Class

' Конструктор наследника не вызывает конструктор предка, а у предка нет конструктора без аргументов
' Ошибка: Class 'needsargument2' has no constructor that can be called without arguments; call MyBase.New explicitly
Class NeedsArgument2
    Public Sub New(n As Integer)
    End Sub
End Class

Class SilentChild
    Inherits NeedsArgument2

    Public Sub New()
        Dim x As Integer = 1
    End Sub
End Class
