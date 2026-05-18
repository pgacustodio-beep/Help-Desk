<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        txtDescricao = New TextBox()
        btnAbrirChamado = New Button()
        btnFecharChamado = New Button()
        txtTitulo = New TextBox()
        dgvChamados = New DataGridView()
        CType(dgvChamados, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(65, 73)
        Label1.Name = "Label1"
        Label1.Size = New Size(37, 15)
        Label1.TabIndex = 0
        Label1.Text = "Título"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(65, 165)
        Label2.Name = "Label2"
        Label2.Size = New Size(58, 15)
        Label2.TabIndex = 1
        Label2.Text = "Descrição"
        ' 
        ' txtDescricao
        ' 
        txtDescricao.Location = New Point(65, 200)
        txtDescricao.Multiline = True
        txtDescricao.Name = "txtDescricao"
        txtDescricao.Size = New Size(100, 23)
        txtDescricao.TabIndex = 2
        ' 
        ' btnAbrirChamado
        ' 
        btnAbrirChamado.Location = New Point(129, 313)
        btnAbrirChamado.Name = "btnAbrirChamado"
        btnAbrirChamado.Size = New Size(138, 23)
        btnAbrirChamado.TabIndex = 3
        btnAbrirChamado.Text = "Abrir Chamado"
        btnAbrirChamado.UseVisualStyleBackColor = True
        ' 
        ' btnFecharChamado
        ' 
        btnFecharChamado.Location = New Point(341, 313)
        btnFecharChamado.Name = "btnFecharChamado"
        btnFecharChamado.Size = New Size(136, 23)
        btnFecharChamado.TabIndex = 4
        btnFecharChamado.Text = "Fechar Chamado"
        btnFecharChamado.UseVisualStyleBackColor = True
        ' 
        ' txtTitulo
        ' 
        txtTitulo.Location = New Point(65, 102)
        txtTitulo.Name = "txtTitulo"
        txtTitulo.Size = New Size(100, 23)
        txtTitulo.TabIndex = 5
        ' 
        ' dgvChamados
        ' 
        dgvChamados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvChamados.Location = New Point(208, 73)
        dgvChamados.Name = "dgvChamados"
        dgvChamados.Size = New Size(529, 150)
        dgvChamados.TabIndex = 6
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(dgvChamados)
        Controls.Add(txtTitulo)
        Controls.Add(btnFecharChamado)
        Controls.Add(btnAbrirChamado)
        Controls.Add(txtDescricao)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        CType(dgvChamados, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtDescricao As TextBox
    Friend WithEvents btnAbrirChamado As Button
    Friend WithEvents btnFecharChamado As Button
    Friend WithEvents txtTitulo As TextBox
    Friend WithEvents dgvChamados As DataGridView

End Class
