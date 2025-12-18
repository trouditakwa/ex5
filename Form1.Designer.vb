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
        lblres = New Label()
        Button1 = New Button()
        txtnb = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(127, 85)
        Label1.Name = "Label1"
        Label1.Size = New Size(61, 20)
        Label1.TabIndex = 0
        Label1.Text = "nombre"
        ' 
        ' lblres
        ' 
        lblres.AutoSize = True
        lblres.Location = New Point(339, 177)
        lblres.Name = "lblres"
        lblres.Size = New Size(53, 20)
        lblres.TabIndex = 1
        lblres.Text = "Label2"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(136, 168)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 2
        Button1.Text = "afficher"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' txtnb
        ' 
        txtnb.Location = New Point(257, 85)
        txtnb.Name = "txtnb"
        txtnb.Size = New Size(125, 27)
        txtnb.TabIndex = 3
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(txtnb)
        Controls.Add(Button1)
        Controls.Add(lblres)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblres As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents txtnb As TextBox

End Class
