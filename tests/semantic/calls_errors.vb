' Вспомогательные классы, ошибок нет
Class Animal
    Public Sub Speak()
    End Sub

    Private Sub Secret()
    End Sub

    Public Shared Sub Create()
    End Sub
End Class

Class Dog
    Inherits Animal
End Class

Class Cat
End Class

Class Locked
    Private Sub New()
    End Sub
End Class

Class TwoConstructors
    Public Sub New(n As Integer)
    End Sub

    Public Sub New(s As String)
    End Sub
End Class

Class Main
    Shared Sub Main()
    End Sub

    Shared Function Twice(n As Integer) As Integer
        Return n * 2
    End Function

    Shared Sub Pick(n As Integer)
    End Sub

    Shared Sub Pick(s As String)
    End Sub

    Shared Sub Choose(d As Dog)
    End Sub

    Shared Sub Choose(c As Cat)
    End Sub

    Shared Sub Nop()
    End Sub

    Sub Instance()
    End Sub

    ' Неверное число аргументов
    ' Ошибка: No overload of 'twice' accepts the arguments (Integer, Integer)
    Shared Sub WrongCount()
        Dim r = Twice(1, 2)
    End Sub

    ' Аргумент неподходящего типа
    ' Ошибка: No overload of 'twice' accepts the arguments (dog)
    Shared Sub WrongType()
        Dim r = Twice(New Dog())
    End Sub

    ' Ошибка в аргументе не порождает лишних сообщений о вызове
    ' Ошибка: Name 'missing' is not declared
    Shared Sub ErrorInArgument()
        Dim r = Twice(missing)
    End Sub

    ' Две перегрузки подходят одинаково хорошо
    ' Ошибка: Call to 'pick' is ambiguous between 'pick(Integer)' and 'pick(String)'
    ' Ошибка: Call to 'choose' is ambiguous between 'choose(dog)' and 'choose(cat)'
    Shared Sub Ambiguous()
        Pick(1.5)
        Choose(Nothing)
    End Sub

    ' Нет подходящей перегрузки встроенного метода
    ' Ошибка: No overload of 'writeline' accepts the arguments (dog)
    Shared Sub BuiltinOverload()
        Console.WriteLine(New Dog())
    End Sub

    ' Метод экземпляра через имя класса и по простому имени из Shared-метода
    ' Ошибка: Method 'speak' is not Shared; an object reference is required
    ' Ошибка: Method 'instance' is not Shared; an object reference is required
    Shared Sub InstanceMethodFromShared()
        Animal.Speak()
        Instance()
    End Sub

    ' Закрытый метод предка
    ' Ошибка: Method 'secret' is Private and not accessible in this context
    Shared Sub PrivateMethod(d As Dog)
        d.Secret()
    End Sub

    ' Процедура как значение
    ' Ошибка: This expression does not produce a value
    Shared Sub SubAsValue()
        Dim x = Nop()
    End Sub

    ' Вызов имени класса как функции
    ' Ошибка: 'dog' is a type and cannot be called; use New to create an object
    Shared Sub CallClassName()
        Dim d = Dog(1)
    End Sub

    ' Конструктор с неподходящими аргументами
    ' Ошибка: No overload of 'New dog' accepts the arguments (Integer, Integer)
    Shared Sub ConstructorWrongArguments()
        Dim d = New Dog(1, 2)
    End Sub

    ' Закрытый конструктор
    ' Ошибка: Constructor 'locked' is Private and not accessible in this context
    Shared Sub PrivateConstructor()
        Dim l = New Locked()
    End Sub

    ' Два конструктора подходят одинаково хорошо
    ' Ошибка: Call to 'New twoconstructors' is ambiguous between 'New(Integer)' and 'New(String)'
    Shared Sub AmbiguousConstructor()
        Dim t = New TwoConstructors(1.5)
    End Sub

    ' New для простых типов с аргументами и для String
    ' Ошибка: 'New' cannot be used with type 'Integer'
    ' Ошибка: 'New' cannot be used with type 'String'
    Shared Sub NewOfPrimitives()
        Dim a = New Integer(5)
        Dim b = New String()
    End Sub

    ' Индексация массива: неверное число индексов и индекс не Integer
    ' Ошибка: Array of type 'Integer()' has 1 dimension(s), but 2 index(es) given
    ' Ошибка: Array index must be Integer, got 'dog'
    Shared Sub ArrayIndexErrors(a() As Integer)
        Dim x = a(1, 2)
        Dim y = a(New Dog())
    End Sub

    ' Индексация строки
    ' Ошибка: String index must be a single Integer
    ' Ошибка: String index must be a single Integer
    Shared Sub StringIndexErrors(s As String)
        Dim x = s(New Dog())
        Dim y = s(1, 2)
    End Sub

    ' Индексация и вызов того, что не является массивом, строкой или методом
    ' Ошибка: Expression of type 'Integer' is not an array, a string or a method and cannot be indexed or called
    ' Ошибка: 'Length' is an Integer and cannot be indexed or called
    Shared Sub NotIndexable(n As Integer, a() As Integer)
        Dim x = n(1)
        Dim y = a.Length(0)
    End Sub
End Class

' Me.New вне конструктора
' Ошибка: Me.New and MyBase.New can be used only inside an instance constructor
Class MeNewOutside
    Public Sub F()
        Me.New()
    End Sub
End Class

' Вызов конструктора не первой командой
' Ошибка: A constructor call must be the first statement of a constructor
Class MeNewNotFirst
    Public Sub New()
        Dim x As Integer = 1
        Me.New(1)
    End Sub

    Public Sub New(n As Integer)
    End Sub
End Class

' Конструктор вызывает сам себя
' Ошибка: A constructor cannot call itself
Class MeNewItself
    Public Sub New(n As Integer)
        Me.New(n)
    End Sub
End Class

' MyBase.New у класса без предка
' Ошибка: Class 'alone' has no base class
Class Alone
    Public Sub New()
        MyBase.New()
    End Sub
End Class

' Закрытый конструктор предка при явном вызове MyBase.New
' Ошибка: Constructor 'privatebase' is Private and not accessible in this context
Class PrivateBase
    Private Sub New()
    End Sub
End Class

Class PrivateBaseChild
    Inherits PrivateBase

    Public Sub New()
        MyBase.New()
    End Sub
End Class

' У предка нет конструктора без аргументов: в явном конструкторе наследника и в конструкторе по умолчанию
' Ошибка: Class 'needsargument' has no constructor that can be called without arguments; call MyBase.New explicitly
' Ошибка: Class 'needsargument' has no constructor that can be called without arguments; call MyBase.New explicitly
Class NeedsArgument
    Public Sub New(n As Integer)
    End Sub
End Class

Class ChildWithConstructor
    Inherits NeedsArgument

    Public Sub New()
    End Sub
End Class

Class ChildWithoutConstructor
    Inherits NeedsArgument
End Class

' Конструктор предка закрыт, а наследник его вызывает неявно
' Ошибка: Constructor of the base class 'privatebase' is Private and not accessible
Class ImplicitPrivateChild
    Inherits PrivateBase
End Class
