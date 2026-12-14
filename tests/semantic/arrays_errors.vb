' Вспомогательный класс, ошибок нет
Class Dog
End Class

Class Main
    Shared Sub Main()
    End Sub

    ' Тип пустого литерала нельзя вывести
    ' Ошибка: Cannot infer the element type of an empty array literal
    Shared Sub EmptyLiteral()
        Dim a = {}
    End Sub

    ' Значения и вложенные списки в одном литерале
    ' Ошибка: Array literal mixes values and nested {...} lists
    Shared Sub MixedLiteral()
        Dim a = {1, {2}}
    End Sub

    ' Вложенные списки разной глубины
    ' Ошибка: Nested array literals have different numbers of dimensions
    Shared Sub DifferentDepth()
        Dim a = {{1}, {{2}}}
    End Sub

    ' Внутренние списки разной длины
    ' Ошибка: Array initializer is not rectangular: lists of 2 and 1 element(s) at the same level
    Shared Sub NotRectangular()
        Dim a = {{1, 2}, {3}}
    End Sub

    ' У значений литерала нет общего типа
    ' Ошибка: Cannot infer the element type of the array literal
    Shared Sub NoCommonType()
        Dim a = {1, "a"}
    End Sub

    ' Тип нельзя вывести из одних Nothing
    ' Ошибка: Cannot infer the element type of the array literal from Nothing
    Shared Sub OnlyNothing()
        Dim a = {Nothing}
    End Sub

    ' Плоский список для двумерного массива
    ' Ошибка: An initializer of an array with 2 dimensions needs nested {...} lists
    Shared Sub FlatForTwoDimensions()
        Dim m As Integer(,) = {1, 2}
    End Sub

    ' Элемент литерала не приводится к типу элементов массива
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in array initializer
    Shared Sub ElementTypeMismatch()
        Dim a As Integer() = {1, New Dog()}
    End Sub

    ' Число элементов при New не совпадает с границей: больше и меньше
    ' Ошибка: Array initializer has 3 element(s), but the bound 1 requires 2
    ' Ошибка: Array initializer has 2 element(s), but the bound 3 requires 4
    Shared Sub BoundMismatch()
        Dim a = New Integer(1) {1, 2, 3}
        Dim b = New Integer(3) {1, 2}
    End Sub

    ' Граница массива в New и в Dim не Integer
    ' Ошибка: array bound must be Integer, got 'dog'
    ' Ошибка: array bound must be Integer, got 'dog'
    Shared Sub BoundType()
        Dim a = New Integer(New Dog()) {}
        Dim b(New Dog()) As Integer
    End Sub

    ' Элементы вложенного литерала не приводятся к типу массива
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in array initializer
    Shared Sub NestedElementMismatch()
        Dim m As Integer(,) = {{1, 2}, {3, New Dog()}}
    End Sub
End Class
