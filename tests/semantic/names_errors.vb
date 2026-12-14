' Вспомогательный класс с членами разной видимости, ошибок нет
Class Dog
    Public Name As String
    Public Shared Count As Integer
    Private Secret As Integer
    Protected Weight As Integer

    Public Sub Speak()
    End Sub

    Public Shared Sub Create()
    End Sub

    Private Sub Hidden()
    End Sub

    Protected Sub Guarded()
    End Sub
End Class

' Класс без предка, ошибок нет
Class NoBase
    Public Sub F()
        ' Ошибка: Class 'nobase' has no base class
        Dim b = MyBase
    End Sub
End Class

' Поля двух инициализаторов зависят друг от друга: тип нельзя вывести
' Ошибка: Type of field 'a' depends on itself
Class Cyclic
    Private a = b
    Private b = a
End Class

Class Main
    Private Value As Integer

    Shared Sub Main()
    End Sub

    ' Присваивание необъявленной переменной
    ' Ошибка: Name 'x' is not declared
    Shared Sub UndeclaredAssign()
        x = 1
    End Sub

    ' Необъявленное имя внутри выражения
    ' Ошибка: Name 'missing' is not declared
    Shared Sub UndeclaredInExpression()
        Dim a = missing + 1
    End Sub

    ' Необъявленный тип в Dim, в New и в CType: по одной ошибке на каждое место
    ' Ошибка: Type 'ghost' is not declared
    ' Ошибка: Type 'ghost' is not declared
    ' Ошибка: Type 'ghost' is not declared
    Shared Sub UndeclaredTypes()
        Dim g As Ghost
        Dim h = New Ghost()
        Dim k = CType(1, Ghost)
    End Sub

    ' Использование пространства имён System, которое не поддерживается
    ' Ошибка: Name 'system' is not declared
    Shared Sub SystemNamespace()
        System.Console.WriteLine("x")
    End Sub

    ' Несуществующий член встроенного класса
    ' Ошибка: 'nosuchmethod' is not a member of 'console'
    Shared Sub UnknownBuiltinMember()
        Console.NoSuchMethod()
    End Sub

    ' Несуществующий член пользовательского класса
    ' Ошибка: 'color' is not a member of 'dog'
    Shared Sub UnknownMember()
        Dim d As New Dog()
        Dim c = d.Color
    End Sub

    ' Несуществующий член массива
    ' Ошибка: 'size' is not a member of 'Integer()'
    Shared Sub UnknownArrayMember()
        Dim a(1) As Integer
        Dim s = a.Size
    End Sub

    ' Несуществующий член простого типа
    ' Ошибка: 'foo' is not a member of 'integer'
    Shared Sub UnknownPrimitiveMember()
        Dim n As Integer = 5
        Dim m = n.Foo
    End Sub

    ' Обращение к члену у Nothing
    ' Ошибка: Cannot access member 'foo' of an expression of type 'Nothing'
    Shared Sub MemberOfNothing()
        Dim x = Nothing.Foo
    End Sub

    ' Закрытое поле другого класса
    ' Ошибка: Field 'secret' is Private and not accessible in this context
    Shared Sub PrivateField()
        Dim d As New Dog()
        Dim s = d.Secret
    End Sub

    ' Закрытый метод другого класса
    ' Ошибка: Method 'hidden' is Private and not accessible in this context
    Shared Sub PrivateMethod()
        Dim d As New Dog()
        d.Hidden()
    End Sub

    ' Защищённые поле и метод недоступны из несвязанного класса
    ' Ошибка: Field 'weight' is Protected and not accessible in this context
    ' Ошибка: Method 'guarded' is Protected and not accessible in this context
    Shared Sub ProtectedMembers()
        Dim d As New Dog()
        Dim w = d.Weight
        d.Guarded()
    End Sub

    ' Поле экземпляра в Shared-методе
    ' Ошибка: Cannot refer to instance field 'value' from a Shared context
    Shared Sub InstanceFieldInShared()
        Value = 1
    End Sub

    ' Me, MyClass и MyBase в Shared-методе
    ' Ошибка: 'Me' cannot be used in a Shared context
    ' Ошибка: 'MyClass' cannot be used in a Shared context
    ' Ошибка: 'MyBase' cannot be used in a Shared context
    Shared Sub MeInShared()
        Dim a = Me
        Dim b = MyClass
        Dim c = MyBase
    End Sub

    ' Поле экземпляра через имя класса
    ' Ошибка: Field 'name' is not Shared; an object reference is required
    Shared Sub InstanceFieldThroughClass()
        Dim n = Dog.Name
    End Sub

    ' Имя класса вместо значения
    ' Ошибка: 'dog' is a type and cannot be used as an expression
    Shared Sub ClassAsValue()
        Dim t = Dog
    End Sub
End Class
