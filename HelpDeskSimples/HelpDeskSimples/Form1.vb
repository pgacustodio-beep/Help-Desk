Public Class Form1
    Private Sub btnAbrirChamado_Click(sender As Object, e As EventArgs) Handles btnAbrirChamado.Click
        ' Adiciona novo chamado
        dgvChamados.Rows.Add(txtTitulo.Text, txtDescricao.Text, "Aberto")

        ' Limpa os campos
        txtTitulo.Clear()
        txtDescricao.Clear()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configura colunas do DataGridView
        dgvChamados.Columns.Add("Titulo", "Título")
        dgvChamados.Columns.Add("Descricao", "Descrição")
        dgvChamados.Columns.Add("Status", "Status")
    End Sub

    Private Sub btnFecharChamado_Click(sender As Object, e As EventArgs) Handles btnFecharChamado.Click
        ' Fecha o chamado selecionado
        If dgvChamados.CurrentRow IsNot Nothing Then
            dgvChamados.CurrentRow.Cells("Status").Value = "Fechado"
        End If
    End Sub

    Private Sub dgvChamados_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvChamados.CellContentClick

    End Sub
End Class
