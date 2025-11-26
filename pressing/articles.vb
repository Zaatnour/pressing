Module articles
    Public Structure article
        Dim code As String
        Dim vetement As String
        Dim typedenettoyage As String
        Dim nombre As Integer
        Dim supplement As List(Of Boolean)

        Public Sub initarticle()
            supplement = New List(Of Boolean)({False, False})
        End Sub
    End Structure

    Public listearticle As New List(Of article)

    Public Sub ajoutarticle(A As article)
        A.code = A.vetement.Substring(0, 2) & "_" & listearticle.Count
        listearticle.Add(A)
    End Sub

End Module
