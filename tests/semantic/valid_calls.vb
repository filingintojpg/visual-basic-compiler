' Предок: поля разной видимости, конструкторы с цепочкой Me.New, перегрузки, Optional-параметры
Class Animal
    Public Name As String
    Protected Age As Integer
    Protected Shared Population As Integer
    Public Items() As Integer = {1, 2, 3}
    Public Shared Count As Integer

    Public Sub New()
    End Sub

    Public Sub New(name As String)
        Me.Name = name
    End Sub

    Public Sub New(name As String, age As Integer)
        Me.New(name)
        Me.Age = age
        Population += 1
    End Sub

    Public Function Speak() As String
        Return "..."
    End Function

    Public Function Describe(Optional prefix As String = "a ", Optional suffix As String = "") As String
        Return prefix & Name & suffix
    End Function

    Public Function Pick(n As Integer) As String
        Return "Integer"
    End Function

    Public Function Pick(f As Single) As String
        Return "Single"
    End Function

    Public Function Pick(s As String) As String
        Return "String"
    End Function

    Public Function Pick(a As Animal) As String
        Return "Animal"
    End Function

    Public Function Total(n As Integer) As Integer
        Return n
    End Function

    Public Function Total(n As Integer, Optional extra As Integer = 1) As Integer
        Return n + extra
    End Function

    Public Sub Hello()
    End Sub

    Public Function Same(other As Animal) As Boolean
        Return other.Secret() = Secret()
    End Function

    Protected Function Secret() As Integer
        Return Age
    End Function

    Public Shared Function Create() As Animal
        Return New Animal()
    End Function
End Class

' Наследник: метод с тем же именем и другим типом результата скрывает метод предка, доступ к Protected членам
Class Dog
    Inherits Animal

    Public Sub New()
        MyBase.New("dog", 3)
    End Sub

    Public Sub New(name As String)
        MyBase.New(name)
    End Sub

    Public Function Speak() As Integer
        Return 1
    End Function

    Public Function Reveal() As Integer
        Return Age + Secret() + Population + MyBase.Secret() + MyClass.Age + Me.Age
    End Function

    Public Function Compare(other As Dog) As Boolean
        Return other.Age = Age
    End Function

    Public Shared Function Make() As Dog
        Return New Dog()
    End Function
End Class

Class Cat
    Inherits Animal
End Class

Class Main
    Public Counter As Integer

    Shared Sub Main()
    End Sub

    Shared Function Echo(a As Animal) As Animal
        Return a
    End Function

    Shared Function EchoDog(d As Dog) As Animal
        Return d
    End Function

    Shared Function Twice(n As Integer) As Integer
        Return n * 2
    End Function

    Shared Sub Nop()
    End Sub

    ' Выбор перегрузки: точное совпадение лучше приведения, класс-наследник подходит к параметру-предку
    ' Ошибок нет
    Shared Sub OverloadResolution(a As Animal, d As Dog, n As Integer, f As Single, s As String)
        Dim r1 As String = a.Pick(n)
        Dim r2 As String = a.Pick(f)
        Dim r3 As String = a.Pick(s)
        Dim r4 As String = a.Pick(d)
        Dim r5 As String = a.Pick(a)
        Dim r6 As String = a.Pick(1)
        Dim r7 As String = a.Pick(1.5)
        Dim r8 As String = a.Pick("x")
    End Sub

    ' Пропущенные Optional-аргументы; перегрузка без Optional предпочтительнее
    ' Ошибок нет
    Shared Sub OptionalArguments(a As Animal)
        Dim r1 As String = a.Describe()
        Dim r2 As String = a.Describe("x")
        Dim r3 As String = a.Describe("x", "y")
        Dim r4 As Integer = a.Total(1)
        Dim r5 As Integer = a.Total(1, 2)
    End Sub

    ' Конструкторы: без аргументов, с одним и с двумя, с неявным приведением аргумента
    ' Ошибок нет
    Shared Sub Constructors()
        Dim a As New Animal()
        Dim b As New Animal("x")
        Dim c As New Animal("x", 2)
        Dim d = New Animal(5)
        Dim e = New Dog()
        Dim f = New Dog("rex")
        Dim g = New Cat()
    End Sub

    ' Присваивание, передача и возврат объектов наследников как предков
    ' Ошибок нет
    Shared Sub Polymorphism(d As Dog, c As Cat, b As Boolean)
        Dim a As Animal = d
        Dim e As Animal = Echo(d)
        Dim f As Animal = EchoDog(d)
        Dim g As Animal = Nothing
        Dim h As Animal = If(b, d, c)
        Dim i As Animal = If(b, c, d)
        Dim j = If(b, d, d)
        Dim k As Animal = Dog.Make()
        Dim l As Animal = New Dog()
        a = c
        a = Create2()
    End Sub

    Shared Function Create2() As Animal
        Return New Dog()
    End Function

    ' Приведение предка к наследнику разрешено неявно, как и явное приведение в обе стороны
    ' Ошибок нет
    Shared Sub Downcasts(a As Animal, d As Dog)
        Dim x As Dog = a
        Dim y As Dog = CType(a, Dog)
        Dim z As Animal = CType(d, Animal)
    End Sub

    ' Метод с тем же именем в наследнике скрывает метод предка: тип результата зависит от типа переменной
    ' Ошибок нет
    Shared Sub HidingMethod(d As Dog, a As Animal)
        Dim i As Integer = d.Speak()
        Dim s As String = a.Speak()
        Dim t As String = d.Describe()
    End Sub

    ' Вызовы без скобок, Call и вызов функции как оператор
    ' Ошибок нет
    Shared Sub CallForms(a As Animal)
        Dim s As String = a.Speak
        a.Hello
        a.Hello()
        Call a.Hello()
        a.Total(1)
        Call Twice(1)
        Twice(2)
        Nop
        Nop()
        Call Nop()
        Animal.Create()
        Animal.Create().Hello()
    End Sub

    ' Цепочки вызовов, члены результата вызова и New
    ' Ошибок нет
    Shared Sub Chains()
        Dim a As String = Animal.Create().Speak()
        Dim b As Integer = New Dog().Reveal()
        Dim c As String = Animal.Create().Name
        Dim d As Integer = Animal.Create().Items(0)
        Dim e As Integer = Dog.Make().Reveal() + New Dog("x").Speak()
        Dim f As Boolean = New Dog().Compare(Dog.Make())
        Dim g As Boolean = Animal.Create().Same(New Cat())
    End Sub

    ' Shared-члены через имя класса и через объект
    ' Ошибок нет
    Shared Sub SharedMembers(a As Animal)
        Dim x As Integer = Animal.Count
        Animal.Count = 5
        Animal.Count += 1
        Dim y As Integer = a.Count
        Dim z As Integer = Dog.Count
    End Sub

    ' Instance-метод вызывает методы и поля экземпляра по простому имени, через Me и MyClass
    ' Ошибок нет
    Sub InstanceMethod(a As Animal)
        Dim x As Integer = Counter
        Dim y As Integer = Me.Counter
        Dim z As Integer = MyClass.Counter
        Instance2()
        Me.Instance2()
        MyClass.Instance2()
        Dim w As Integer = Twice(1)
        Dim v As Main = Me
    End Sub

    Sub Instance2()
    End Sub
End Class

' Класс, у которого есть и свои поля, и обращения к ним из другого экземпляра того же класса
Class Account
    Private Balance As Integer
    Private Shared Total As Integer
    Public Sub New(start As Integer)
        Balance = start
        Total += start
    End Sub

    Public Function CanPay(other As Account) As Boolean
        Return other.Balance >= Balance
    End Function

    Private Function Peek() As Integer
        Return Balance
    End Function

    Public Function PeekOther(other As Account) As Integer
        Return other.Peek() + Total
    End Function
End Class
