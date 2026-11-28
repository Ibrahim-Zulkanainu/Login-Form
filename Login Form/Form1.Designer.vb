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
        lblUsername = New Label()
        lblPassword = New Label()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnSignin = New Button()
        bntClose = New Button()
        picUser = New PictureBox()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        CType(picUser, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(263, 20)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(60, 15)
        lblUsername.TabIndex = 0
        lblUsername.Text = "Username"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(263, 70)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(57, 15)
        lblPassword.TabIndex = 1
        lblPassword.Text = "Password"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(406, 12)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(160, 23)
        txtUsername.TabIndex = 2
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(406, 62)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(160, 23)
        txtPassword.TabIndex = 3
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnSignin
        ' 
        btnSignin.Location = New Point(260, 110)
        btnSignin.Name = "btnSignin"
        btnSignin.Size = New Size(60, 24)
        btnSignin.TabIndex = 4
        btnSignin.Text = "Sign in"
        btnSignin.UseVisualStyleBackColor = True
        ' 
        ' bntClose
        ' 
        bntClose.Location = New Point(406, 110)
        bntClose.Name = "bntClose"
        bntClose.Size = New Size(160, 24)
        bntClose.TabIndex = 5
        bntClose.Text = "Close"
        bntClose.UseVisualStyleBackColor = True
        ' 
        ' picUser
        ' 
        picUser.BorderStyle = BorderStyle.FixedSingle
        picUser.Location = New Point(45, 20)
        picUser.Name = "picUser"
        picUser.Size = New Size(164, 114)
        picUser.SizeMode = PictureBoxSizeMode.Zoom
        picUser.TabIndex = 6
        picUser.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(255))
        ClientSize = New Size(591, 179)
        Controls.Add(picUser)
        Controls.Add(bntClose)
        Controls.Add(btnSignin)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(lblPassword)
        Controls.Add(lblUsername)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LOGIN SYSTEM"
        CType(picUser, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnSignin As Button
    Friend WithEvents bntClose As Button
    Friend WithEvents picUser As PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker

End Class
