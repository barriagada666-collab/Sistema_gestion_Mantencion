<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmVerDatosTecnicos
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.grillaDatosTecnicosAsoc = New System.Windows.Forms.DataGridView
        Me.btnExportarExcelVer = New System.Windows.Forms.Button
        Me.btnExportarPdfVer = New System.Windows.Forms.Button
        Me.btnCerrarVer = New System.Windows.Forms.Button
        CType(Me.grillaDatosTecnicosAsoc, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnExportarExcelVer
        '
        Me.btnExportarExcelVer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportarExcelVer.Image = Global.mantencion.My.Resources.Resources.icono_excel1
        Me.btnExportarExcelVer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExportarExcelVer.Location = New System.Drawing.Point(13, 12)
        Me.btnExportarExcelVer.Name = "btnExportarExcelVer"
        Me.btnExportarExcelVer.Size = New System.Drawing.Size(132, 32)
        Me.btnExportarExcelVer.TabIndex = 1
        Me.btnExportarExcelVer.Text = "Exportar XLSX"
        Me.btnExportarExcelVer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExportarExcelVer.UseVisualStyleBackColor = True
        '
        'btnExportarPdfVer
        '
        Me.btnExportarPdfVer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnExportarPdfVer.Image = Global.mantencion.My.Resources.Resources.icono_pdf
        Me.btnExportarPdfVer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExportarPdfVer.Location = New System.Drawing.Point(153, 12)
        Me.btnExportarPdfVer.Name = "btnExportarPdfVer"
        Me.btnExportarPdfVer.Size = New System.Drawing.Size(128, 32)
        Me.btnExportarPdfVer.TabIndex = 2
        Me.btnExportarPdfVer.Text = "Exportar PDF"
        Me.btnExportarPdfVer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExportarPdfVer.UseVisualStyleBackColor = True
        '
        'btnCerrarVer
        '
        Me.btnCerrarVer.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCerrarVer.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCerrarVer.Image = Global.mantencion.My.Resources.Resources.salir
        Me.btnCerrarVer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCerrarVer.Location = New System.Drawing.Point(439, 12)
        Me.btnCerrarVer.Name = "btnCerrarVer"
        Me.btnCerrarVer.Size = New System.Drawing.Size(100, 32)
        Me.btnCerrarVer.TabIndex = 3
        Me.btnCerrarVer.Text = "Cerrar"
        Me.btnCerrarVer.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnCerrarVer.UseVisualStyleBackColor = True
        '
        'grillaDatosTecnicosAsoc
        '
        Me.grillaDatosTecnicosAsoc.AllowUserToAddRows = False
        Me.grillaDatosTecnicosAsoc.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(234, 243, 245)
        Me.grillaDatosTecnicosAsoc.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.grillaDatosTecnicosAsoc.BackgroundColor = System.Drawing.Color.FromArgb(242, 246, 246)
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(2, 94, 135)
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Calibri", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(160, 197, 207)
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grillaDatosTecnicosAsoc.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.grillaDatosTecnicosAsoc.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle5
        Me.grillaDatosTecnicosAsoc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grillaDatosTecnicosAsoc.EnableHeadersVisualStyles = False
        Me.grillaDatosTecnicosAsoc.Location = New System.Drawing.Point(13, 52)
        Me.grillaDatosTecnicosAsoc.Name = "grillaDatosTecnicosAsoc"
        Me.grillaDatosTecnicosAsoc.ReadOnly = True
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(2, 94, 135)
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(160, 197, 207)
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42)
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.grillaDatosTecnicosAsoc.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.grillaDatosTecnicosAsoc.RowHeadersWidth = 20
        Me.grillaDatosTecnicosAsoc.Size = New System.Drawing.Size(526, 319)
        Me.grillaDatosTecnicosAsoc.TabIndex = 0
        '
        'FrmVerDatosTecnicos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(229, 235, 235)
        Me.ClientSize = New System.Drawing.Size(551, 383)
        Me.Controls.Add(Me.btnExportarExcelVer)
        Me.Controls.Add(Me.btnExportarPdfVer)
        Me.Controls.Add(Me.btnCerrarVer)
        Me.Controls.Add(Me.grillaDatosTecnicosAsoc)
        Me.MaximizeBox = False
        Me.Name = "FrmVerDatosTecnicos"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Datos Técnicos Asociados"
        CType(Me.grillaDatosTecnicosAsoc, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grillaDatosTecnicosAsoc As System.Windows.Forms.DataGridView
    Friend WithEvents btnExportarExcelVer As System.Windows.Forms.Button
    Friend WithEvents btnExportarPdfVer As System.Windows.Forms.Button
    Friend WithEvents btnCerrarVer As System.Windows.Forms.Button
End Class
