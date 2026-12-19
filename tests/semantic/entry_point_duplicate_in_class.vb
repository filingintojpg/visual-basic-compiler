' Main() и Main(String()) в одном классе: точек входа две
' Ошибка: Too many entry points: the program must have one Shared Sub Main
Class Program
    Shared Sub Main()
    End Sub

    Shared Sub Main(args() As String)
    End Sub
End Class
