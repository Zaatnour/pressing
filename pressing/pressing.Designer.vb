<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class pressing
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Rpant = New System.Windows.Forms.RadioButton()
        Me.Rrobe = New System.Windows.Forms.RadioButton()
        Me.Rche = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Rnet = New System.Windows.Forms.RadioButton()
        Me.Rrap = New System.Windows.Forms.RadioButton()
        Me.Rlav = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Checkdef = New System.Windows.Forms.CheckBox()
        Me.Checkanti = New System.Windows.Forms.CheckBox()
        Me.txtnbr = New System.Windows.Forms.NumericUpDown()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Code = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Vetement = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.T_nettoyage = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.supplement = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.quantite = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.txtnbr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Rpant
        '
        Me.Rpant.AutoSize = True
        Me.Rpant.Location = New System.Drawing.Point(6, 86)
        Me.Rpant.Name = "Rpant"
        Me.Rpant.Size = New System.Drawing.Size(84, 20)
        Me.Rpant.TabIndex = 0
        Me.Rpant.TabStop = True
        Me.Rpant.Text = "Pantallon"
        Me.Rpant.UseVisualStyleBackColor = True
        '
        'Rrobe
        '
        Me.Rrobe.AutoSize = True
        Me.Rrobe.Location = New System.Drawing.Point(6, 32)
        Me.Rrobe.Name = "Rrobe"
        Me.Rrobe.Size = New System.Drawing.Size(62, 20)
        Me.Rrobe.TabIndex = 1
        Me.Rrobe.TabStop = True
        Me.Rrobe.Text = "Robe"
        Me.Rrobe.UseVisualStyleBackColor = True
        '
        'Rche
        '
        Me.Rche.AutoSize = True
        Me.Rche.Location = New System.Drawing.Point(6, 137)
        Me.Rche.Name = "Rche"
        Me.Rche.Size = New System.Drawing.Size(81, 20)
        Me.Rche.TabIndex = 2
        Me.Rche.TabStop = True
        Me.Rche.Text = "Chemise"
        Me.Rche.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Rrobe)
        Me.GroupBox1.Controls.Add(Me.Rche)
        Me.GroupBox1.Controls.Add(Me.Rpant)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 26)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(200, 193)
        Me.GroupBox1.TabIndex = 3
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Choix Vetement"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Rnet)
        Me.GroupBox2.Controls.Add(Me.Rrap)
        Me.GroupBox2.Controls.Add(Me.Rlav)
        Me.GroupBox2.Location = New System.Drawing.Point(254, 26)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(200, 193)
        Me.GroupBox2.TabIndex = 4
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Type de Nettoyage"
        '
        'Rnet
        '
        Me.Rnet.AutoSize = True
        Me.Rnet.Location = New System.Drawing.Point(6, 32)
        Me.Rnet.Name = "Rnet"
        Me.Rnet.Size = New System.Drawing.Size(127, 20)
        Me.Rnet.TabIndex = 1
        Me.Rnet.TabStop = True
        Me.Rnet.Text = "Nettoyage à sec"
        Me.Rnet.UseVisualStyleBackColor = True
        '
        'Rrap
        '
        Me.Rrap.AutoSize = True
        Me.Rrap.Location = New System.Drawing.Point(6, 137)
        Me.Rrap.Name = "Rrap"
        Me.Rrap.Size = New System.Drawing.Size(100, 20)
        Me.Rrap.TabIndex = 2
        Me.Rrap.TabStop = True
        Me.Rrap.Text = "Rapassage"
        Me.Rrap.UseVisualStyleBackColor = True
        '
        'Rlav
        '
        Me.Rlav.AutoSize = True
        Me.Rlav.Location = New System.Drawing.Point(6, 86)
        Me.Rlav.Name = "Rlav"
        Me.Rlav.Size = New System.Drawing.Size(74, 20)
        Me.Rlav.TabIndex = 0
        Me.Rlav.TabStop = True
        Me.Rlav.Text = "Lavage"
        Me.Rlav.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.Checkanti)
        Me.GroupBox3.Controls.Add(Me.Checkdef)
        Me.GroupBox3.Location = New System.Drawing.Point(12, 240)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(442, 60)
        Me.GroupBox3.TabIndex = 5
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Supplements"
        '
        'Checkdef
        '
        Me.Checkdef.AutoSize = True
        Me.Checkdef.Location = New System.Drawing.Point(44, 34)
        Me.Checkdef.Name = "Checkdef"
        Me.Checkdef.Size = New System.Drawing.Size(103, 20)
        Me.Checkdef.TabIndex = 6
        Me.Checkdef.Text = "Défroissage"
        Me.Checkdef.UseVisualStyleBackColor = True
        '
        'Checkanti
        '
        Me.Checkanti.AutoSize = True
        Me.Checkanti.Location = New System.Drawing.Point(278, 34)
        Me.Checkanti.Name = "Checkanti"
        Me.Checkanti.Size = New System.Drawing.Size(93, 20)
        Me.Checkanti.TabIndex = 7
        Me.Checkanti.Text = "Anti Tache"
        Me.Checkanti.UseVisualStyleBackColor = True
        '
        'txtnbr
        '
        Me.txtnbr.Location = New System.Drawing.Point(460, 222)
        Me.txtnbr.Name = "txtnbr"
        Me.txtnbr.Size = New System.Drawing.Size(258, 22)
        Me.txtnbr.TabIndex = 6
        '
        'Label1
        '
        Me.Label1.Location = New System.Drawing.Point(460, 192)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(201, 27)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Nombre d'article"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Code, Me.Vetement, Me.T_nettoyage, Me.supplement, Me.quantite})
        Me.DataGridView1.Location = New System.Drawing.Point(463, 33)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.RowTemplate.Height = 24
        Me.DataGridView1.Size = New System.Drawing.Size(722, 150)
        Me.DataGridView1.TabIndex = 8
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(780, 206)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(88, 52)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Ajouter"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(948, 206)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(88, 52)
        Me.Button2.TabIndex = 10
        Me.Button2.Text = "Annuler"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Code
        '
        Me.Code.HeaderText = "Code"
        Me.Code.MinimumWidth = 6
        Me.Code.Name = "Code"
        Me.Code.Width = 125
        '
        'Vetement
        '
        Me.Vetement.HeaderText = "vetement"
        Me.Vetement.MinimumWidth = 6
        Me.Vetement.Name = "Vetement"
        Me.Vetement.Width = 125
        '
        'T_nettoyage
        '
        Me.T_nettoyage.HeaderText = "Type de nettoyage"
        Me.T_nettoyage.MinimumWidth = 6
        Me.T_nettoyage.Name = "T_nettoyage"
        Me.T_nettoyage.Width = 125
        '
        'supplement
        '
        Me.supplement.HeaderText = "supplément"
        Me.supplement.MinimumWidth = 6
        Me.supplement.Name = "supplement"
        Me.supplement.Width = 125
        '
        'quantite
        '
        Me.quantite.HeaderText = "Qauntite"
        Me.quantite.MinimumWidth = 6
        Me.quantite.Name = "quantite"
        Me.quantite.Width = 125
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'pressing
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1300, 492)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtnbr)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "pressing"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.txtnbr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Rpant As RadioButton
    Friend WithEvents Rrobe As RadioButton
    Friend WithEvents Rche As RadioButton
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Rnet As RadioButton
    Friend WithEvents Rrap As RadioButton
    Friend WithEvents Rlav As RadioButton
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Checkanti As CheckBox
    Friend WithEvents Checkdef As CheckBox
    Friend WithEvents txtnbr As NumericUpDown
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Code As DataGridViewTextBoxColumn
    Friend WithEvents Vetement As DataGridViewTextBoxColumn
    Friend WithEvents T_nettoyage As DataGridViewTextBoxColumn
    Friend WithEvents supplement As DataGridViewTextBoxColumn
    Friend WithEvents quantite As DataGridViewTextBoxColumn
    Friend WithEvents ErrorProvider1 As ErrorProvider
End Class
