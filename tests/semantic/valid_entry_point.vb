' Неправильно объявленные Main не мешают, если где-то есть правильный: Function, Main без Shared и Main с параметром Integer
' Ошибок нет
Class Helper
    Shared Function Main() As Integer
        Return 0
    End Function

    Sub Main(n As Integer)
    End Sub
End Class

Class Program
    Shared Sub Main(args() As String)
        Console.WriteLine(args.Length)
    End Sub
End Class
