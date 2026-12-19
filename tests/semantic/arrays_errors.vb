' Вспомогательные классы, ошибок нет
Class Animal
End Class

Class Dog
    Inherits Animal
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

    ' Границы в имени переменной вместе с инициализатором
    ' Ошибка: Array 'a' with explicit bounds cannot have an initializer
    ' Ошибка: Array 'm' with explicit bounds cannot have an initializer
    Shared Sub BoundsWithInitializer()
        Dim a(2) As Integer = {1, 2, 3}
        Dim m(1, 1) As Integer = {{1, 2}, {3, 4}}
    End Sub

    ' Число элементов не совпадает с границей в многомерном массиве: в первом и во втором измерении
    ' Ошибка: Array initializer has 3 element(s) in dimension 1, but the bound 1 requires 2
    ' Ошибка: Array initializer has 3 element(s) in dimension 2, but the bound 1 requires 2
    Shared Sub MatrixBoundMismatch()
        Dim a = New Integer(1, 1) {{1, 2}, {3, 4}, {5, 6}}
        Dim b = New Integer(1, 1) {{1, 2, 3}, {4, 5, 6}}
    End Sub

    ' Граница - константное выражение
    ' Ошибка: Array initializer has 2 element(s), but the bound 2 requires 3
    Shared Sub ConstantBoundMismatch()
        Dim a = New Integer(1 + 1) {1, 2}
    End Sub

    ' Пустой инициализатор допустим, а непустой с отрицательной границей нет
    ' Ошибка: Array initializer has 1 element(s), but the bound -1 requires 0
    Shared Sub NegativeBound()
        Dim a = New Integer(-1) {}
        Dim b = New Integer(-1) {1}
    End Sub

    ' Ошибка в элементе литерала и в границе не порождает лишних сообщений
    ' Ошибка: Name 'missing' is not declared
    ' Ошибка: Name 'ghost' is not declared
    Shared Sub ErrorsInside()
        Dim a = {1, missing}
        Dim b = New Integer(ghost) {}
    End Sub

    ' Плоский список для массива, объявленного как (,)
    ' Ошибка: An initializer of an array with 2 dimensions needs nested {...} lists
    Shared Sub FlatForCommas()
        Dim m(,) As Integer = {1, 2}
    End Sub

    ' Инициализатор New Integer(,) не прямоугольный
    ' Ошибка: Array initializer is not rectangular: lists of 2 and 1 element(s) at the same level
    Shared Sub NewCommasNotRectangular()
        Dim a = New Integer(,) {{1, 2}, {3}}
    End Sub

    ' Элемент инициализатора New Integer(,) не приводится к типу элементов
    ' Ошибка: Cannot implicitly convert 'dog' to 'Integer' in array initializer
    Shared Sub NewCommasElementMismatch()
        Dim a = New Integer(,) {{1, 2}, {3, New Dog()}}
    End Sub

    ' Массив другой размерности нельзя присвоить
    ' Ошибка: Cannot implicitly convert 'Integer(,)' to 'Integer()' in variable initializer
    Shared Sub RankMismatch(m As Integer(,))
        Dim a As Integer() = m
    End Sub

    ' Массив предков нельзя присвоить массиву наследников
    ' Ошибка: Cannot implicitly convert 'animal()' to 'dog()' in variable initializer
    Shared Sub DowncastArray(animals As Animal())
        Dim dogs As Dog() = animals
    End Sub

    ' Индексация многомерного массива: слишком мало индексов
    ' Ошибка: Array of type 'Integer(,)' has 2 dimension(s), but 1 index(es) given
    Shared Sub TooFewIndexes(m As Integer(,))
        Dim x = m(1)
    End Sub
End Class

' Границы в имени поля вместе с инициализатором
' Ошибка: Array 'items' with explicit bounds cannot have an initializer
Class FieldBoundsWithInitializer
    Private Items(2) As Integer = {1, 2, 3}
End Class
