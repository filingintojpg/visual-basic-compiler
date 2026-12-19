' Вспомогательные классы, ошибок нет
Class Animal
    Public Name As String
End Class

Class Dog
    Inherits Animal
End Class

Class Holder
    Public Items() As Integer = {1, 2, 3}
    Public Shared Table As Integer(,) = {{1, 2}, {3, 4}}
    Public Dogs As Dog() = New Dog() {}
End Class

Class Main
    Shared Sub Main()
    End Sub

    ' Одномерные массивы: размер в имени, пустые скобки в имени и в типе, размер из выражения
    ' Ошибок нет
    Shared Sub OneDimensionalDeclarations(n As Integer)
        Dim a(4) As Integer
        Dim b() As Integer
        Dim c As Integer()
        Dim d(n) As Integer
        Dim e(n + 1) As String
        Dim f(0) As Boolean
        Dim g(2) As Single
        Dim h(2) As Dog
    End Sub

    ' Многомерные массивы: размеры, запятые в имени и в типе, до трёх измерений
    ' Ошибок нет
    Shared Sub MultiDimensionalDeclarations(n As Integer)
        Dim a(1, 2) As Integer
        Dim b(,) As Integer
        Dim c(,,) As Integer
        Dim d As Integer(,)
        Dim e As Integer(,,)
        Dim f(n, n + 1, 2) As Single
    End Sub

    ' Инициализаторы: литерал в имени, в типе и с выводом типа, вложенные литералы
    ' Ошибок нет
    Shared Sub Initializers()
        Dim a() As Integer = {1, 2, 3}
        Dim b As Integer() = {1, 2, 3}
        Dim c = {1, 2, 3}
        Dim d(,) As Integer = {{1, 2}, {3, 4}}
        Dim e As Integer(,) = {{1, 2}, {3, 4}}
        Dim f = {{1, 2}, {3, 4}}
        Dim g(,,) As Integer = {{{1}, {2}}, {{3}, {4}}}
        Dim h As Integer(,,) = {{{1, 2}}, {{3, 4}}}
        Dim i = {1.5, 2}
        Dim j = {"a", "b"}
        Dim k = {New Dog(), New Dog()}
        Dim l As Single() = {1, 2, 3}
        Dim m As String() = {"a", Nothing}
        Dim n = {{"a", "b"}, {"c", "d"}}
        Dim o = {New Dog(), New Animal()}
    End Sub

    ' New: с границей, без границ, с запятыми, пустой инициализатор, отрицательная граница, массив классов
    ' Ошибок нет
    Shared Sub NewForms()
        Dim a = New Integer(2) {}
        Dim b = New Integer(2) {1, 2, 3}
        Dim c = New Integer() {1, 2, 3}
        Dim d = New Integer(1, 2) {}
        Dim e = New Integer(1, 1) {{1, 2}, {3, 4}}
        Dim f = New Integer(,) {{1, 2}, {3, 4}}
        Dim g = New Integer(-1) {}
        Dim h As Integer() = New Integer(2) {}
        Dim i() As Integer = New Integer(2) {}
        Dim j(,) As Integer = New Integer(1, 1) {}
        Dim k = New Integer(1 + 1) {1, 2, 3}
        Dim m = New String(1) {"a", "b"}
        Dim n = New Dog(1) {}
        Dim o = New Integer(,,) {{{1}}}
        Dim p = New Integer(,,) {{{1, 2}, {3, 4}}, {{5, 6}, {7, 8}}}
    End Sub

    ' Массив без значения и Nothing
    ' Ошибок нет
    Shared Sub NullArrays()
        Dim a As Integer() = Nothing
        Dim b() As Integer = Nothing
        Dim c As Integer(,) = Nothing
        Dim d As Integer()
        Dim e As Dog() = Nothing
    End Sub

    ' Индексация, присваивание и составное присваивание элементам, Length
    ' Ошибок нет
    Shared Sub Elements(n As Integer)
        Dim a(4) As Integer
        Dim m(1, 2) As Integer
        Dim cube(1, 1, 1) As Integer
        a(0) = 1
        a(n) += 2
        a(a(0)) = a(1) * 2
        m(1, 2) = a(0)
        m(0, n) -= 1
        cube(1, 0, 1) = m(1, 1)
        a(n * 2 + 1) = 5
        Dim total As Integer = a.Length + m.Length + cube(0, 0, 0)
    End Sub

    ' Массивы классов: массив наследников присваивается массиву предков, Nothing в элементах
    ' Ошибок нет
    Shared Sub ClassArrays(dogs As Dog())
        Dim animals As Animal() = dogs
        Dim a As Animal() = New Dog() {}
        Dim b As Animal() = {New Dog(), New Animal()}
        Dim name As String = animals(0).Name
        animals(0) = New Dog()
        animals(1) = Nothing
        Dim c = New Animal(1) {}
    End Sub

    Shared Function Make(n As Integer) As Integer()
        Return New Integer(n) {}
    End Function

    Shared Function Matrix() As Integer(,)
        Return {{1, 2}, {3, 4}}
    End Function

    Shared Function Sum(a() As Integer, m(,) As Integer, c As Integer(), d As Integer(,)) As Integer
        Return a(0) + m(0, 0) + c.Length + d.Length
    End Function

    ' Массивы как значения: результат функции, поле, поле-массив через объект и через имя класса, параметры
    ' Ошибок нет
    Shared Sub ArrayValues()
        Dim h As New Holder()
        Dim a As Integer = Make(3)(0)
        Dim b As Integer = Matrix()(1, 1)
        Dim c As Integer = h.Items(1)
        Dim d As Integer = Holder.Table(0, 1)
        Dim e As Integer = h.Items.Length
        h.Items(0) = 5
        Holder.Table(1, 1) += 1
        Dim f As Integer = Sum(Make(1), Matrix(), h.Items, Holder.Table)
        Dim g As Integer = (h.Items)(0)
        Dim i As Integer = h.Dogs.Length
    End Sub

    ' For Each по одномерному, многомерному массиву и по массиву классов, переменная с типом и без
    ' Ошибок нет
    Shared Sub ForEachArrays(a() As Integer, m As Integer(,), c As Integer(,,), dogs As Dog())
        For Each x In a
        Next
        For Each y In m
        Next
        For Each z As Integer In c
        Next
        For Each d As Animal In dogs
        Next
        For Each s As Single In a
        Next
        Dim total As Integer = 0
        For Each v In m
            total += v
        Next
    End Sub

    ' Индексация литерала массива, в том числе в скобках и в составном присваивании
    ' Ошибок нет
    Shared Sub IndexingLiterals()
        Dim a As Integer = {1, 2, 3}(0)
        Dim b As Integer = {{1, 2}, {3, 4}}(1, 0)
        ({1, 2})(0) += 1
    End Sub
End Class
