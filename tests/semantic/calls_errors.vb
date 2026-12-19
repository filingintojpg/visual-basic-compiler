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

Class Counter
    Public Total As Integer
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

    ' New для простого типа с аргументом: у Integer нет конструкторов с параметрами (массив - это New Integer(5) {})
    ' Ошибка: 'New' cannot be used with type 'Integer'
    Shared Sub NewOfPrimitives()
        Dim a = New Integer(5)
    End Sub

    ' Конструкторы String: подходят только (Char, Integer) и (Char()), остальные наборы аргументов не принимаются
    ' Ошибка: No overload of 'New string' accepts the arguments ()
    ' Ошибка: No overload of 'New string' accepts the arguments (dog)
    ' Ошибка: No overload of 'New string' accepts the arguments (Char)
    ' Ошибка: No overload of 'New string' accepts the arguments (Char, Integer, Integer)
    ' Ошибка: No overload of 'New string' accepts the arguments (Integer, Integer)
    Shared Sub NewStringErrors()
        Dim a = New String()
        Dim b = New String(New Dog())
        Dim c = New String("a"c)
        Dim d = New String("a"c, 1, 2)
        Dim e = New String(65, 3)
    End Sub

    ' Ошибка в аргументе конструктора String не порождает лишних сообщений
    ' Ошибка: Name 'missing' is not declared
    Shared Sub NewStringArgumentError()
        Dim a = New String(missing, 3)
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

    ' Вызов необъявленного имени как метода
    ' Ошибка: Name 'missing' is not declared
    Shared Sub UndeclaredCall()
        Dim r = Missing(1)
    End Sub

    ' Ошибка в аргументе индекса и в аргументе конструктора не порождает лишних сообщений
    ' Ошибка: Name 'missing' is not declared
    ' Ошибка: Name 'ghost' is not declared
    Shared Sub ErrorsInArguments(a() As Integer)
        Dim x = a(missing)
        Dim d = New Dog(ghost)
    End Sub

    ' Индексация поля, которое не является массивом
    ' Ошибка: Expression of type 'Integer' is not an array, a string or a method and cannot be indexed or called
    Shared Sub IndexNonArrayField(c As Counter)
        Dim x = c.Total(1)
    End Sub

    ' Обращение к члену результата процедуры
    ' Ошибка: Cannot access member 'x' of an expression of type 'Void'
    Shared Sub MemberOfVoid()
        Dim x = Nop().X
    End Sub

    ' Неверные аргументы и неверное использование членов встроенных классов
    ' Ошибка: No overload of 'substring' accepts the arguments (dog)
    ' Ошибка: No overload of 'parse' accepts the arguments (Integer, Integer)
    ' Ошибка: No overload of 'readline' accepts the arguments (Integer)
    ' Ошибка: Method 'toupper' is not Shared; an object reference is required
    ' Ошибка: No overload of 'tostring' accepts the arguments (Integer)
    ' Ошибка: No overload of 'isdigit' accepts the arguments (dog)
    ' Ошибка: Expression of type 'Integer' is not an array, a string or a method and cannot be indexed or called
    ' Ошибка: Expression of type 'Integer' is not an array, a string or a method and cannot be indexed or called
    Shared Sub BuiltinMemberErrors(s As String, n As Integer)
        Dim a = s.Substring(New Dog())
        Dim b = Integer.Parse(1, 2)
        Dim c = Console.ReadLine(1)
        Dim d = String.ToUpper()
        Dim e = n.ToString(1)
        Dim f = Char.IsDigit(New Dog())
        Dim g = Integer.MaxValue(1)
        Dim h = s.Length(2)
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

' Два конструктора вызывают друг друга через Me.New: ошибка один раз, в строке вызова у конструктора, на котором цикл замкнулся
' Ошибка: Constructors of class 'mutualctors' call each other in a cycle through Me.New
Class MutualCtors
    Public Sub New()
        Me.New(1)
    End Sub

    Public Sub New(n As Integer)
        Me.New()
    End Sub
End Class

' Цикл из четырёх конструкторов и ветка, которая ведёт в цикл, но сама в нём не участвует
' Ошибка: Constructors of class 'longctorcycle' call each other in a cycle through Me.New
Class LongCtorCycle
    Public Sub New()
        Me.New(1)
    End Sub

    Public Sub New(n As Integer)
        Me.New("a")
    End Sub

    Public Sub New(s As String)
        Me.New(2.5F)
    End Sub

    Public Sub New(f As Single)
        Me.New()
    End Sub

    Public Sub New(a As Integer, b As Integer)
        Me.New(1)
    End Sub
End Class

' Два независимых цикла в одном классе: по ошибке на каждый
' Ошибка: Constructors of class 'twocycles' call each other in a cycle through Me.New
' Ошибка: Constructors of class 'twocycles' call each other in a cycle through Me.New
Class TwoCycles
    Public Sub New()
        Me.New(1)
    End Sub

    Public Sub New(n As Integer)
        Me.New()
    End Sub

    Public Sub New(s As String)
        Me.New(2.5F)
    End Sub

    Public Sub New(f As Single)
        Me.New("a")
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

' Ошибка в аргументе вызова Me.New не порождает лишних сообщений
' Ошибка: Name 'missing' is not declared
Class CtorArgumentError
    Public Sub New()
        Me.New(missing)
    End Sub

    Public Sub New(n As Integer)
    End Sub
End Class

' Конструктор предка не принимает такие аргументы
' Ошибка: No overload of 'needsargument.New' accepts the arguments (Integer, Integer)
Class WrongBaseArguments
    Inherits NeedsArgument

    Public Sub New()
        MyBase.New(1, 2)
    End Sub
End Class

' Me.New подбирает перегрузку: аргумент не подходит ни к одному конструктору
' Ошибка: No overload of 'wrongownarguments.New' accepts the arguments (dog)
Class WrongOwnArguments
    Public Sub New()
        Me.New(New Dog())
    End Sub

    Public Sub New(n As Integer)
    End Sub
End Class
