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
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        rbMale = New RadioButton()
        txtUsername = New TextBox()
        txtEmail = New TextBox()
        txtPassword = New TextBox()
        btnSubmit = New Button()
        rbFemale = New RadioButton()
        lblDisplayUsername = New Label()
        lblDisplayGender = New Label()
        lblDisplayEmail = New Label()
        lblDisplayPassword = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(235, 35)
        Label1.Name = "Label1"
        Label1.Size = New Size(110, 28)
        Label1.TabIndex = 0
        Label1.Text = "User Input"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(76, 112)
        Label2.Name = "Label2"
        Label2.Size = New Size(75, 20)
        Label2.TabIndex = 1
        Label2.Text = "Username"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(76, 157)
        Label3.Name = "Label3"
        Label3.Size = New Size(57, 20)
        Label3.TabIndex = 2
        Label3.Text = "Gender"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(76, 210)
        Label4.Name = "Label4"
        Label4.Size = New Size(46, 20)
        Label4.TabIndex = 3
        Label4.Text = "Email"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(76, 263)
        Label5.Name = "Label5"
        Label5.Size = New Size(70, 20)
        Label5.TabIndex = 4
        Label5.Text = "Password"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(480, 112)
        Label6.Name = "Label6"
        Label6.Size = New Size(75, 20)
        Label6.TabIndex = 5
        Label6.Text = "Username"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(480, 157)
        Label7.Name = "Label7"
        Label7.Size = New Size(57, 20)
        Label7.TabIndex = 6
        Label7.Text = "Gender"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(480, 210)
        Label8.Name = "Label8"
        Label8.Size = New Size(46, 20)
        Label8.TabIndex = 7
        Label8.Text = "Email"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(480, 263)
        Label9.Name = "Label9"
        Label9.Size = New Size(70, 20)
        Label9.TabIndex = 8
        Label9.Text = "Password"
        ' 
        ' rbMale
        ' 
        rbMale.AutoSize = True
        rbMale.Location = New Point(173, 157)
        rbMale.Name = "rbMale"
        rbMale.Size = New Size(63, 24)
        rbMale.TabIndex = 9
        rbMale.TabStop = True
        rbMale.Text = "Male"
        rbMale.UseVisualStyleBackColor = True
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(173, 109)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(229, 27)
        txtUsername.TabIndex = 10
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(173, 207)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(229, 27)
        txtEmail.TabIndex = 11
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(173, 260)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(229, 27)
        txtPassword.TabIndex = 12
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(237, 313)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(94, 29)
        btnSubmit.TabIndex = 13
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' rbFemale
        ' 
        rbFemale.AutoSize = True
        rbFemale.Location = New Point(253, 157)
        rbFemale.Name = "rbFemale"
        rbFemale.Size = New Size(78, 24)
        rbFemale.TabIndex = 14
        rbFemale.TabStop = True
        rbFemale.Text = "Female"
        rbFemale.UseVisualStyleBackColor = True
        ' 
        ' lblDisplayUsername
        ' 
        lblDisplayUsername.Location = New Point(578, 112)
        lblDisplayUsername.Name = "lblDisplayUsername"
        lblDisplayUsername.Size = New Size(288, 20)
        lblDisplayUsername.TabIndex = 15
        ' 
        ' lblDisplayGender
        ' 
        lblDisplayGender.Location = New Point(578, 157)
        lblDisplayGender.Name = "lblDisplayGender"
        lblDisplayGender.Size = New Size(288, 20)
        lblDisplayGender.TabIndex = 16
        ' 
        ' lblDisplayEmail
        ' 
        lblDisplayEmail.Location = New Point(578, 210)
        lblDisplayEmail.Name = "lblDisplayEmail"
        lblDisplayEmail.Size = New Size(288, 20)
        lblDisplayEmail.TabIndex = 17
        ' 
        ' lblDisplayPassword
        ' 
        lblDisplayPassword.Location = New Point(578, 263)
        lblDisplayPassword.Name = "lblDisplayPassword"
        lblDisplayPassword.Size = New Size(288, 20)
        lblDisplayPassword.TabIndex = 18
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(928, 450)
        Controls.Add(lblDisplayPassword)
        Controls.Add(lblDisplayEmail)
        Controls.Add(lblDisplayGender)
        Controls.Add(lblDisplayUsername)
        Controls.Add(rbFemale)
        Controls.Add(btnSubmit)
        Controls.Add(txtPassword)
        Controls.Add(txtEmail)
        Controls.Add(txtUsername)
        Controls.Add(rbMale)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents rbMale As RadioButton
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnSubmit As Button
    Friend WithEvents rbFemale As RadioButton
    Friend WithEvents lblDisplayUsername As Label
    Friend WithEvents lblDisplayGender As Label
    Friend WithEvents lblDisplayEmail As Label
    Friend WithEvents lblDisplayPassword As Label

End Class
