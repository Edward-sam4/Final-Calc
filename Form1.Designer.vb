<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Calculator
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
        txtDisplay = New TextBox()
        btnclear = New Button()
        btnsub = New Button()
        btnmul = New Button()
        btndiv = New Button()
        btn3 = New Button()
        btn6 = New Button()
        btn9 = New Button()
        btn8 = New Button()
        btn5 = New Button()
        btn2 = New Button()
        btnpercentage = New Button()
        btn1 = New Button()
        btn4 = New Button()
        btn7 = New Button()
        btnadd = New Button()
        btnequals = New Button()
        btnstop = New Button()
        btn0 = New Button()
        ColorDialog1 = New ColorDialog()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.AcceptsReturn = True
        txtDisplay.AcceptsTab = True
        txtDisplay.BackColor = SystemColors.HighlightText
        txtDisplay.BorderStyle = BorderStyle.FixedSingle
        txtDisplay.Location = New Point(197, 44)
        txtDisplay.Margin = New Padding(2, 2, 1, 1)
        txtDisplay.Name = "txtDisplay"
        txtDisplay.Size = New Size(395, 64)
        txtDisplay.TabIndex = 0
        txtDisplay.TextAlign = HorizontalAlignment.Right
        ' 
        ' btnclear
        ' 
        btnclear.BackColor = SystemColors.HotTrack
        btnclear.ForeColor = SystemColors.ButtonHighlight
        btnclear.Location = New Point(197, 109)
        btnclear.Name = "btnclear"
        btnclear.Size = New Size(175, 63)
        btnclear.TabIndex = 1
        btnclear.Text = "C"
        btnclear.UseVisualStyleBackColor = False
        ' 
        ' btnsub
        ' 
        btnsub.Location = New Point(531, 401)
        btnsub.Name = "btnsub"
        btnsub.Size = New Size(61, 63)
        btnsub.TabIndex = 2
        btnsub.Text = "-"
        btnsub.UseVisualStyleBackColor = True
        ' 
        ' btnmul
        ' 
        btnmul.ForeColor = Color.Black
        btnmul.Location = New Point(531, 303)
        btnmul.Name = "btnmul"
        btnmul.Size = New Size(63, 61)
        btnmul.TabIndex = 3
        btnmul.Text = "*"
        btnmul.UseVisualStyleBackColor = True
        ' 
        ' btndiv
        ' 
        btndiv.Location = New Point(531, 210)
        btndiv.Name = "btndiv"
        btndiv.Size = New Size(61, 63)
        btndiv.TabIndex = 4
        btndiv.Text = "/"
        btndiv.UseVisualStyleBackColor = True
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(421, 401)
        btn3.Name = "btn3"
        btn3.Size = New Size(61, 63)
        btn3.TabIndex = 5
        btn3.Text = "3"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' btn6
        ' 
        btn6.Location = New Point(421, 303)
        btn6.Name = "btn6"
        btn6.Size = New Size(61, 63)
        btn6.TabIndex = 6
        btn6.Text = "6"
        btn6.UseVisualStyleBackColor = True
        ' 
        ' btn9
        ' 
        btn9.Location = New Point(421, 210)
        btn9.Name = "btn9"
        btn9.Size = New Size(61, 63)
        btn9.TabIndex = 7
        btn9.Text = "9"
        btn9.UseVisualStyleBackColor = True
        ' 
        ' btn8
        ' 
        btn8.Location = New Point(311, 202)
        btn8.Name = "btn8"
        btn8.Size = New Size(61, 63)
        btn8.TabIndex = 8
        btn8.Text = "8"
        btn8.UseVisualStyleBackColor = True
        ' 
        ' btn5
        ' 
        btn5.Location = New Point(311, 303)
        btn5.Name = "btn5"
        btn5.Size = New Size(61, 63)
        btn5.TabIndex = 9
        btn5.Text = "5"
        btn5.UseVisualStyleBackColor = True
        ' 
        ' btn2
        ' 
        btn2.Location = New Point(311, 401)
        btn2.Name = "btn2"
        btn2.Size = New Size(61, 63)
        btn2.TabIndex = 10
        btn2.Text = "2"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' btnpercentage
        ' 
        btnpercentage.Location = New Point(531, 109)
        btnpercentage.Name = "btnpercentage"
        btnpercentage.Size = New Size(61, 63)
        btnpercentage.TabIndex = 13
        btnpercentage.Text = "%"
        btnpercentage.UseVisualStyleBackColor = True
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(197, 401)
        btn1.Name = "btn1"
        btn1.Size = New Size(61, 63)
        btn1.TabIndex = 14
        btn1.Text = "1"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' btn4
        ' 
        btn4.Location = New Point(197, 303)
        btn4.Name = "btn4"
        btn4.Size = New Size(61, 63)
        btn4.TabIndex = 15
        btn4.Text = "4"
        btn4.UseVisualStyleBackColor = True
        ' 
        ' btn7
        ' 
        btn7.Location = New Point(197, 202)
        btn7.Name = "btn7"
        btn7.Size = New Size(61, 63)
        btn7.TabIndex = 16
        btn7.Text = "7"
        btn7.UseVisualStyleBackColor = True
        ' 
        ' btnadd
        ' 
        btnadd.Location = New Point(531, 491)
        btnadd.Name = "btnadd"
        btnadd.Size = New Size(61, 63)
        btnadd.TabIndex = 17
        btnadd.Text = "+"
        btnadd.UseVisualStyleBackColor = True
        ' 
        ' btnequals
        ' 
        btnequals.Location = New Point(421, 491)
        btnequals.Name = "btnequals"
        btnequals.Size = New Size(61, 63)
        btnequals.TabIndex = 18
        btnequals.Text = "="
        btnequals.UseVisualStyleBackColor = True
        ' 
        ' btnstop
        ' 
        btnstop.Location = New Point(311, 491)
        btnstop.Name = "btnstop"
        btnstop.Size = New Size(61, 63)
        btnstop.TabIndex = 19
        btnstop.Text = "."
        btnstop.UseVisualStyleBackColor = True
        ' 
        ' btn0
        ' 
        btn0.Location = New Point(197, 491)
        btn0.Name = "btn0"
        btn0.Size = New Size(61, 63)
        btn0.TabIndex = 20
        btn0.Text = "0"
        btn0.UseVisualStyleBackColor = True
        ' 
        ' Calculator
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = SystemColors.Highlight
        BackgroundImageLayout = ImageLayout.None
        ClientSize = New Size(675, 580)
        Controls.Add(btn0)
        Controls.Add(btnstop)
        Controls.Add(btnequals)
        Controls.Add(btnadd)
        Controls.Add(btn7)
        Controls.Add(btn4)
        Controls.Add(btn1)
        Controls.Add(btnpercentage)
        Controls.Add(btn2)
        Controls.Add(btn5)
        Controls.Add(btn8)
        Controls.Add(btn9)
        Controls.Add(btn6)
        Controls.Add(btn3)
        Controls.Add(btndiv)
        Controls.Add(btnmul)
        Controls.Add(btnsub)
        Controls.Add(btnclear)
        Controls.Add(txtDisplay)
        Font = New Font("Elephant", 22F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "Calculator"
        Text = "Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents btnclear As Button
    Friend WithEvents btnsub As Button
    Friend WithEvents btnmul As Button
    Friend WithEvents btndiv As Button
    Friend WithEvents btn3 As Button
    Friend WithEvents btn6 As Button
    Friend WithEvents btn9 As Button
    Friend WithEvents btn8 As Button
    Friend WithEvents btn5 As Button
    Friend WithEvents btn2 As Button
    Friend WithEvents btnpercentage As Button
    Friend WithEvents btn1 As Button
    Friend WithEvents btn4 As Button
    Friend WithEvents btn7 As Button
    Friend WithEvents btnadd As Button
    Friend WithEvents btnequals As Button
    Friend WithEvents btnstop As Button
    Friend WithEvents btn0 As Button
    Friend WithEvents ColorDialog1 As ColorDialog

End Class
