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
        components = New ComponentModel.Container()
        btnTestConnection = New Button()
        Label1 = New Label()
        lblConnectionStatus = New Label()
        Label3 = New Label()
        Label4 = New Label()
        btnCreate = New Button()
        txtFirstName = New TextBox()
        txtLastName = New TextBox()
        GroupBox1 = New GroupBox()
        Label5 = New Label()
        MySqlCommand1 = New MySql.Data.MySqlClient.MySqlCommand()
        GroupBox2 = New GroupBox()
        dgvNames = New DataGridView()
        GroupBox3 = New GroupBox()
        lblID = New Label()
        txtUpdateLastName = New TextBox()
        txtUpdateFirstName = New TextBox()
        btnUpdate = New Button()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        GroupBox4 = New GroupBox()
        lblDeleteLastName = New Label()
        lblDeleteFirstName = New Label()
        lblDeleteID = New Label()
        btnDelete = New Button()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(dgvNames, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnTestConnection
        ' 
        btnTestConnection.Location = New Point(14, 16)
        btnTestConnection.Margin = New Padding(3, 4, 3, 4)
        btnTestConnection.Name = "btnTestConnection"
        btnTestConnection.Size = New Size(114, 31)
        btnTestConnection.TabIndex = 0
        btnTestConnection.Text = "Test"
        btnTestConnection.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(145, 21)
        Label1.Name = "Label1"
        Label1.Size = New Size(52, 20)
        Label1.TabIndex = 1
        Label1.Text = "Status:"
        ' 
        ' lblConnectionStatus
        ' 
        lblConnectionStatus.AutoSize = True
        lblConnectionStatus.Location = New Point(200, 21)
        lblConnectionStatus.Name = "lblConnectionStatus"
        lblConnectionStatus.Size = New Size(0, 20)
        lblConnectionStatus.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(18, 36)
        Label3.Name = "Label3"
        Label3.Size = New Size(83, 20)
        Label3.TabIndex = 4
        Label3.Text = "First Name:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(18, 71)
        Label4.Name = "Label4"
        Label4.Size = New Size(82, 20)
        Label4.TabIndex = 5
        Label4.Text = "Last Name:"
        ' 
        ' btnCreate
        ' 
        btnCreate.Location = New Point(47, 105)
        btnCreate.Margin = New Padding(3, 4, 3, 4)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(110, 31)
        btnCreate.TabIndex = 6
        btnCreate.Text = "Add New Entry"
        btnCreate.UseVisualStyleBackColor = True
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Location = New Point(101, 32)
        txtFirstName.Margin = New Padding(3, 4, 3, 4)
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(114, 27)
        txtFirstName.TabIndex = 7
        ' 
        ' txtLastName
        ' 
        txtLastName.Location = New Point(101, 67)
        txtLastName.Margin = New Padding(3, 4, 3, 4)
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(114, 27)
        txtLastName.TabIndex = 8
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(txtLastName)
        GroupBox1.Controls.Add(txtFirstName)
        GroupBox1.Controls.Add(btnCreate)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(14, 57)
        GroupBox1.Margin = New Padding(3, 4, 3, 4)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(3, 4, 3, 4)
        GroupBox1.Size = New Size(222, 144)
        GroupBox1.TabIndex = 9
        GroupBox1.TabStop = False
        GroupBox1.Text = "Create"
        ' 
        ' Label5
        ' 
        Label5.BorderStyle = BorderStyle.Fixed3D
        Label5.Location = New Point(14, 51)
        Label5.Name = "Label5"
        Label5.Size = New Size(659, 3)
        Label5.TabIndex = 10
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CacheAge = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.EnableCaching = False
        MySqlCommand1.Transaction = Nothing
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(dgvNames)
        GroupBox2.Location = New Point(242, 57)
        GroupBox2.Margin = New Padding(3, 4, 3, 4)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(3, 4, 3, 4)
        GroupBox2.Size = New Size(430, 532)
        GroupBox2.TabIndex = 12
        GroupBox2.TabStop = False
        GroupBox2.Text = "Retrieve"
        ' 
        ' dgvNames
        ' 
        dgvNames.AllowUserToAddRows = False
        dgvNames.AllowUserToDeleteRows = False
        dgvNames.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvNames.Location = New Point(17, 29)
        dgvNames.Margin = New Padding(3, 4, 3, 4)
        dgvNames.Name = "dgvNames"
        dgvNames.ReadOnly = True
        dgvNames.RowHeadersWidth = 51
        dgvNames.Size = New Size(397, 483)
        dgvNames.TabIndex = 0
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(lblID)
        GroupBox3.Controls.Add(txtUpdateLastName)
        GroupBox3.Controls.Add(txtUpdateFirstName)
        GroupBox3.Controls.Add(btnUpdate)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(Label7)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Location = New Point(14, 209)
        GroupBox3.Margin = New Padding(3, 4, 3, 4)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(3, 4, 3, 4)
        GroupBox3.Size = New Size(222, 189)
        GroupBox3.TabIndex = 13
        GroupBox3.TabStop = False
        GroupBox3.Text = "Update"
        ' 
        ' lblID
        ' 
        lblID.AutoSize = True
        lblID.Location = New Point(49, 41)
        lblID.Name = "lblID"
        lblID.Size = New Size(21, 20)
        lblID.TabIndex = 9
        lblID.Text = "--"
        ' 
        ' txtUpdateLastName
        ' 
        txtUpdateLastName.Location = New Point(101, 112)
        txtUpdateLastName.Margin = New Padding(3, 4, 3, 4)
        txtUpdateLastName.Name = "txtUpdateLastName"
        txtUpdateLastName.Size = New Size(114, 27)
        txtUpdateLastName.TabIndex = 8
        ' 
        ' txtUpdateFirstName
        ' 
        txtUpdateFirstName.Location = New Point(101, 73)
        txtUpdateFirstName.Margin = New Padding(3, 4, 3, 4)
        txtUpdateFirstName.Name = "txtUpdateFirstName"
        txtUpdateFirstName.Size = New Size(114, 27)
        txtUpdateFirstName.TabIndex = 7
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Location = New Point(47, 151)
        btnUpdate.Margin = New Padding(3, 4, 3, 4)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(110, 31)
        btnUpdate.TabIndex = 6
        btnUpdate.Text = "Update Entry"
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(18, 116)
        Label6.Name = "Label6"
        Label6.Size = New Size(82, 20)
        Label6.TabIndex = 5
        Label6.Text = "Last Name:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(18, 77)
        Label7.Name = "Label7"
        Label7.Size = New Size(83, 20)
        Label7.TabIndex = 4
        Label7.Text = "First Name:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(18, 41)
        Label8.Name = "Label8"
        Label8.Size = New Size(27, 20)
        Label8.TabIndex = 3
        Label8.Text = "ID:"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(lblDeleteLastName)
        GroupBox4.Controls.Add(lblDeleteFirstName)
        GroupBox4.Controls.Add(lblDeleteID)
        GroupBox4.Controls.Add(btnDelete)
        GroupBox4.Controls.Add(Label9)
        GroupBox4.Controls.Add(Label10)
        GroupBox4.Controls.Add(Label11)
        GroupBox4.Location = New Point(14, 407)
        GroupBox4.Margin = New Padding(3, 4, 3, 4)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(3, 4, 3, 4)
        GroupBox4.Size = New Size(222, 183)
        GroupBox4.TabIndex = 14
        GroupBox4.TabStop = False
        GroupBox4.Text = "Delete"
        ' 
        ' lblDeleteLastName
        ' 
        lblDeleteLastName.AutoSize = True
        lblDeleteLastName.Location = New Point(101, 97)
        lblDeleteLastName.Name = "lblDeleteLastName"
        lblDeleteLastName.Size = New Size(21, 20)
        lblDeleteLastName.TabIndex = 11
        lblDeleteLastName.Text = "--"
        ' 
        ' lblDeleteFirstName
        ' 
        lblDeleteFirstName.AutoSize = True
        lblDeleteFirstName.Location = New Point(101, 59)
        lblDeleteFirstName.Name = "lblDeleteFirstName"
        lblDeleteFirstName.Size = New Size(21, 20)
        lblDeleteFirstName.TabIndex = 10
        lblDeleteFirstName.Text = "--"
        ' 
        ' lblDeleteID
        ' 
        lblDeleteID.AutoSize = True
        lblDeleteID.Location = New Point(47, 25)
        lblDeleteID.Name = "lblDeleteID"
        lblDeleteID.Size = New Size(21, 20)
        lblDeleteID.TabIndex = 9
        lblDeleteID.Text = "--"
        ' 
        ' btnDelete
        ' 
        btnDelete.Location = New Point(47, 132)
        btnDelete.Margin = New Padding(3, 4, 3, 4)
        btnDelete.Name = "btnDelete"
        btnDelete.Size = New Size(110, 31)
        btnDelete.TabIndex = 6
        btnDelete.Text = "Delete Entry"
        btnDelete.UseVisualStyleBackColor = True
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(18, 97)
        Label9.Name = "Label9"
        Label9.Size = New Size(82, 20)
        Label9.TabIndex = 5
        Label9.Text = "Last Name:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(18, 59)
        Label10.Name = "Label10"
        Label10.Size = New Size(83, 20)
        Label10.TabIndex = 4
        Label10.Text = "First Name:"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(18, 25)
        Label11.Name = "Label11"
        Label11.Size = New Size(27, 20)
        Label11.TabIndex = 3
        Label11.Text = "ID:"
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(20, 20)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(687, 600)
        Controls.Add(GroupBox4)
        Controls.Add(GroupBox3)
        Controls.Add(GroupBox2)
        Controls.Add(Label5)
        Controls.Add(GroupBox1)
        Controls.Add(lblConnectionStatus)
        Controls.Add(Label1)
        Controls.Add(btnTestConnection)
        Margin = New Padding(3, 4, 3, 4)
        Name = "Form1"
        Text = "BASIC CRUD"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        CType(dgvNames, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnTestConnection As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblConnectionStatus As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnCreate As Button
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents dgvNames As DataGridView
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtUpdateLastName As TextBox
    Friend WithEvents txtUpdateFirstName As TextBox
    Friend WithEvents btnUpdate As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblID As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents lblDeleteID As Label
    Friend WithEvents btnDelete As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents lblDeleteLastName As Label
    Friend WithEvents lblDeleteFirstName As Label
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip

End Class
