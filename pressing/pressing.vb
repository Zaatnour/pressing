Imports System.Drawing.Text

Public Class pressing
    Private djvarticles As Object

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim Article As article

        Dim test As Boolean = False
        For Each ctrl In GroupBox1.Controls
            If ctrl.checked Then
                Article.vetement = ctrl.text
                test = True
            End If
        Next

        If test = False Then
            ErrorProvider1.SetError(GroupBox1, "veuillez choisir un vetement!")
            Return
        End If

        test = False
        For Each ctrl In GroupBox2.Controls
            If ctrl.checked Then
                Article.typedenettoyage = ctrl.text
                test = True
            End If
        Next

        If test = False Then
            ErrorProvider1.SetError(GroupBox2, "veuillez choisir un type!")
            Return
        End If

        Dim nb As Integer
        nb = CInt(txtnbr.Value)
        If nb = 0 Then
            ErrorProvider1.SetError(txtnbr, "veuillez donner un nombre > 0 !")
            Return
        End If
        Article.nombre = nb

        Article.initarticle()
        If Checkdef.Checked Then
            Article.supplement(0) = True
        End If
        If Checkanti.Checked Then
            Article.supplement(1) = True
        End If
        ajoutarticle(Article)
        'Init()
        MAJ_DGV()

    End Sub

    Private Sub MAJ_DGV()
        DataGridView1.Rows.Clear()

        For Each i In listearticle
            Dim chSupp As String = ""
            If i.supplement(0) = True Then
                chSupp = "Defroissage"
            End If
            If i.supplement(1) = True Then
                chSupp = chSupp & "Anti-tache"
            End If
            DataGridView1.Rows.Add(i.code, i.vetement, i.typedenettoyage, i.nombre, chSupp)
        Next
        DataGridView1.Refresh()
    End Sub
End Class
