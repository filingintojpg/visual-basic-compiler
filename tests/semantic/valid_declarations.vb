' Предок с полями, перегрузками и конструкторами; Protected и Shared члены; ошибок нет
Class Animal
    Protected Name As String
    Public Shared Count As Integer
    Public Const Legs = 4
    Private Secret = 7

    Shared Sub New()
        Count = 0
    End Sub

    Public Sub New()
        Me.New("unknown")
    End Sub

    Public Sub New(name As String)
        Me.Name = name
        Count += 1
    End Sub

    Public Function Speak() As String
        Return "..."
    End Function

    Public Function Speak(times As Integer) As String
        Return Name
    End Function

    Public Function Describe(Optional prefix As String = "a ", Optional suffix As String = "") As String
        Return prefix & Name & suffix
    End Function

    Public Function GetSecret() As Integer
        Return Secret
    End Function

    Public Shared Function Total() As Integer
        Return Count
    End Function
End Class

' Наследник: метод с тем же именем скрывает методы предка, доступ к Protected полю, MyBase и MyClass
Class Dog
    Inherits Animal

    Public Sub New()
        MyBase.New("dog")
    End Sub

    Public Sub New(name As String, age As Integer)
        MyBase.New(name)
        Me.Age = age
    End Sub

    Public Age As Integer

    Public Function Speak(loud As Boolean) As String
        If loud Then
            Return MyBase.Speak() & Name
        End If
        Return MyClass.Name
    End Function
End Class

' Класс без конструкторов получает конструктор по умолчанию; конструктор наследника вызывает конструктор по умолчанию предка неявно
Class Puppy
    Inherits Dog

    Public Sub New(name As String)
        Me.Name = name
    End Sub
End Class

' Ссылки на классы и методы, объявленные ниже, и рекурсия
Class ForwardReferences
    Private Later As LaterClass = New LaterClass()

    Public Shared Function Factorial(n As Integer) As Integer
        If n <= 1 Then
            Return 1
        End If
        Return n * Factorial(n - 1)
    End Function

    Public Shared Function CallsBelow() As Integer
        Return Below() + Factorial(3)
    End Function

    Public Shared Function Below() As Integer
        Return 1
    End Function
End Class

Class LaterClass
End Class

' Поля: тип выводится из значения, ссылки на другие поля и константы, массивы, значения по умолчанию
Class Fields
    Private Const Base = 10
    Private Shared Total = Base * 2
    Private Doubled = Total * 2
    Private Items(4) As Integer
    Private Names() As String = {"a", "b"}
    Private Matrix As Integer(,) = {{1, 2}, {3, 4}}
    Private Ratio As Single = 1
    Private Flag As Boolean = Nothing
    Private Dog1 As Dog = New Dog()
    Private Dog2 As New Dog("x", 1)
    Public Shared Message = "text"
    Public Const Pi As Single = 3.14F
    Dim Plain As Integer
    Dim Shared PlainShared As Integer
    Protected Shared ProtectedShared As Integer
End Class

' Точка входа с параметром String()
Class Main
    Shared Sub Main(args() As String)
        Dim d As New Dog("rex", 3)
        Console.WriteLine(d.Speak(True))
        Console.WriteLine(Animal.Legs)
        Console.WriteLine(Animal.Total())
        Console.WriteLine(args.Length)
    End Sub
End Class

' Константы и поля, объявленные ниже тех, что их используют, но без цикла
Class ForwardConstants
    Public Const A = B + 1
    Public Const B = C + 1
    Public Const C = 1
    Public Shared X = Y
    Public Shared Y = 5
End Class

' Вызов Me.New и MyBase.New без скобок
Class BaseForParentheses
End Class

Class WithoutParentheses
    Inherits BaseForParentheses

    Public Sub New()
        Me.New(1)
    End Sub

    Public Sub New(n As Integer)
        MyBase.New
    End Sub

    Public Sub New(s As String)
        Me.New
    End Sub
End Class

' Конструктор, первая команда которого не вызов другого конструктора
Class StartsWithCall
    Public Sub New()
        Me.Init()
        Console.WriteLine("created")
    End Sub

    Public Sub Init()
    End Sub
End Class

' Перегрузки, различающиеся Optional-параметром, и метод наследника с другим типом результата
Class Overloads
    Public Sub F()
    End Sub

    Public Sub F(Optional a As Integer = 1)
    End Sub

    Public Function G() As Integer
        Return 1
    End Function
End Class

Class OverloadsChild
    Inherits Overloads

    Public Function G() As Boolean
        Return True
    End Function
End Class

' Shared-конструктор с модификатором доступа и константа класса
Class Holder2
    Private Shared Sub New()
    End Sub

    Public Const Limit = 3
End Class

' Nothing как значение Optional-параметра (ссылочного типа, String и Integer) и как значение константы String
Class NothingDefaults
    Public Const Empty As String = Nothing
    Public Const Text As String = Empty

    Public Sub F(Optional d As NothingDefaults = Nothing, Optional s As String = Nothing, Optional n As Integer = Nothing)
    End Sub

    Public Sub G()
        F()
        F(New NothingDefaults())
        F(Nothing, "text")
        F(Nothing, Nothing, 5)
    End Sub
End Class

' Цепочка конструкторов через Me.New без цикла и константы, ссылающиеся друг на друга без цикла
Class ChainedConstructors
    Public Const A As Integer = B + C
    Public Const B As Integer = C * 2
    Public Const C As Integer = 1

    Public Sub New()
        Me.New(1)
    End Sub

    Public Sub New(n As Integer)
        Me.New("a")
    End Sub

    Public Sub New(s As String)
    End Sub

    Public Sub New(a As Integer, b As Integer)
        Me.New(a)
    End Sub
End Class
