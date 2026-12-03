<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
<Global.System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726")> _
Partial Class Login
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.UsernameLabel = New System.Windows.Forms.Label
        Me.PasswordLabel = New System.Windows.Forms.Label
        Me.User = New System.Windows.Forms.TextBox
        Me.Password = New System.Windows.Forms.TextBox
        Me.OK = New System.Windows.Forms.Button
        Me.Cancel = New System.Windows.Forms.Button
        Me.pnlLateral = New System.Windows.Forms.Panel
        Me.lblDestinoConexion = New System.Windows.Forms.Label
        Me.cmbEntornoDestino = New System.Windows.Forms.ComboBox
        Me.btnConfigServidor = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'pnlLateral
        '
        Me.pnlLateral.BackColor = System.Drawing.Color.FromArgb(2, 94, 135)
        Me.pnlLateral.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlLateral.Location = New System.Drawing.Point(0, 0)
        Me.pnlLateral.Name = "pnlLateral"
        Me.pnlLateral.Size = New System.Drawing.Size(148, 224)
        Me.pnlLateral.TabIndex = 8
        '
        'UsernameLabel
        '
        Me.UsernameLabel.BackColor = System.Drawing.Color.Transparent
        Me.UsernameLabel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UsernameLabel.ForeColor = System.Drawing.Color.FromArgb(15, 45, 68)
        Me.UsernameLabel.Location = New System.Drawing.Point(168, 16)
        Me.UsernameLabel.Name = "UsernameLabel"
        Me.UsernameLabel.Size = New System.Drawing.Size(240, 20)
        Me.UsernameLabel.TabIndex = 0
        Me.UsernameLabel.Text = "&Usuario"
        Me.UsernameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PasswordLabel
        '
        Me.PasswordLabel.BackColor = System.Drawing.Color.Transparent
        Me.PasswordLabel.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PasswordLabel.ForeColor = System.Drawing.Color.FromArgb(15, 45, 68)
        Me.PasswordLabel.Location = New System.Drawing.Point(168, 66)
        Me.PasswordLabel.Name = "PasswordLabel"
        Me.PasswordLabel.Size = New System.Drawing.Size(240, 20)
        Me.PasswordLabel.TabIndex = 2
        Me.PasswordLabel.Text = "&Contraseña"
        Me.PasswordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'User
        '
        Me.User.Location = New System.Drawing.Point(170, 36)
        Me.User.Name = "User"
        Me.User.Size = New System.Drawing.Size(238, 24)
        Me.User.TabIndex = 1
        '
        'Password
        '
        Me.Password.Location = New System.Drawing.Point(170, 86)
        Me.Password.Name = "Password"
        Me.Password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.Password.Size = New System.Drawing.Size(238, 24)
        Me.Password.TabIndex = 3
        '
        'lblDestinoConexion
        '
        Me.lblDestinoConexion.BackColor = System.Drawing.Color.Transparent
        Me.lblDestinoConexion.Font = New System.Drawing.Font("Segoe UI", 8.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDestinoConexion.ForeColor = System.Drawing.Color.FromArgb(15, 45, 68)
        Me.lblDestinoConexion.Location = New System.Drawing.Point(168, 118)
        Me.lblDestinoConexion.Name = "lblDestinoConexion"
        Me.lblDestinoConexion.Size = New System.Drawing.Size(240, 18)
        Me.lblDestinoConexion.TabIndex = 4
        Me.lblDestinoConexion.Text = "Conectarse a:"
        Me.lblDestinoConexion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'cmbEntornoDestino
        '
        Me.cmbEntornoDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbEntornoDestino.FormattingEnabled = True
        Me.cmbEntornoDestino.Location = New System.Drawing.Point(170, 138)
        Me.cmbEntornoDestino.Name = "cmbEntornoDestino"
        Me.cmbEntornoDestino.Size = New System.Drawing.Size(204, 24)
        Me.cmbEntornoDestino.TabIndex = 5
        Me.cmbEntornoDestino.TabStop = False
        '
        'btnConfigServidor
        '
        Me.btnConfigServidor.Image = Global.mantencion.My.Resources.Resources.operations
        Me.btnConfigServidor.Location = New System.Drawing.Point(378, 137)
        Me.btnConfigServidor.Name = "btnConfigServidor"
        Me.btnConfigServidor.Size = New System.Drawing.Size(30, 25)
        Me.btnConfigServidor.TabIndex = 6
        Me.btnConfigServidor.TabStop = False
        Me.btnConfigServidor.Text = ""
        '
        'OK
        '
        Me.OK.Image = Global.mantencion.My.Resources.Resources.icono_usuarios
        Me.OK.Location = New System.Drawing.Point(170, 178)
        Me.OK.Name = "OK"
        Me.OK.Size = New System.Drawing.Size(114, 30)
        Me.OK.TabIndex = 7
        Me.OK.Text = "&Ingresar"
        '
        'Cancel
        '
        Me.Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Cancel.Image = Global.mantencion.My.Resources.Resources._16__Exit_
        Me.Cancel.Location = New System.Drawing.Point(294, 178)
        Me.Cancel.Name = "Cancel"
        Me.Cancel.Size = New System.Drawing.Size(114, 30)
        Me.Cancel.TabIndex = 9
        Me.Cancel.Text = "&Cancelar"
        '
        'Login
        '
        Me.AcceptButton = Me.OK
        Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.Color.FromArgb(242, 246, 246)
        Me.CancelButton = Me.Cancel
        Me.ClientSize = New System.Drawing.Size(428, 224)
        Me.Controls.Add(Me.btnConfigServidor)
        Me.Controls.Add(Me.cmbEntornoDestino)
        Me.Controls.Add(Me.lblDestinoConexion)
        Me.Controls.Add(Me.Cancel)
        Me.Controls.Add(Me.OK)
        Me.Controls.Add(Me.Password)
        Me.Controls.Add(Me.User)
        Me.Controls.Add(Me.PasswordLabel)
        Me.Controls.Add(Me.UsernameLabel)
        Me.Controls.Add(Me.pnlLateral)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Login"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Inicio de Sesión"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents UsernameLabel As System.Windows.Forms.Label
    Friend WithEvents PasswordLabel As System.Windows.Forms.Label
    Friend WithEvents User As System.Windows.Forms.TextBox
    Friend WithEvents Password As System.Windows.Forms.TextBox
    Friend WithEvents OK As System.Windows.Forms.Button
    Friend WithEvents Cancel As System.Windows.Forms.Button
    Friend WithEvents pnlLateral As System.Windows.Forms.Panel
    Friend WithEvents lblDestinoConexion As System.Windows.Forms.Label
    Friend WithEvents cmbEntornoDestino As System.Windows.Forms.ComboBox
    Friend WithEvents btnConfigServidor As System.Windows.Forms.Button

End Class
