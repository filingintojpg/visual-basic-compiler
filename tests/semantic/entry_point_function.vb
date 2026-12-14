' Main объявлен как Function, а не как Sub
' Ошибка: Entry point is missing: 'Main' must be a Shared Sub with no parameters or one String() parameter
Class Program
    Shared Function Main() As Integer
        Return 0
    End Function
End Class
