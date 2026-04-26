Imports System.ComponentModel

Public Class Calculator
    ' Properties to store the calculator state
    Public Property FirstNumber As Double
    Public Property Operation As String
    Public Property SecondNumber As Double

    ' --- Number Buttons ---
    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        txtDisplay.Text &= "1"
    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        txtDisplay.Text &= "2"
    End Sub

    Private Sub btn3_Click(sender As Object, e As EventArgs) Handles btn3.Click
        txtDisplay.Text &= "3"
    End Sub

    Private Sub btn4_Click(sender As Object, e As EventArgs) Handles btn4.Click
        txtDisplay.Text &= "4"
    End Sub

    Private Sub btn5_Click(sender As Object, e As EventArgs) Handles btn5.Click
        txtDisplay.Text &= "5"
    End Sub

    Private Sub btn6_Click(sender As Object, e As EventArgs) Handles btn6.Click
        txtDisplay.Text &= "6"
    End Sub

    Private Sub btn7_Click(sender As Object, e As EventArgs) Handles btn7.Click
        txtDisplay.Text &= "7"
    End Sub

    Private Sub btn8_Click(sender As Object, e As EventArgs) Handles btn8.Click
        txtDisplay.Text &= "8"
    End Sub

    Private Sub btn9_Click(sender As Object, e As EventArgs) Handles btn9.Click
        txtDisplay.Text &= "9"
    End Sub

    Private Sub btn0_Click(sender As Object, e As EventArgs) Handles btn0.Click ' Added for completeness
        txtDisplay.Text &= "0"
    End Sub

    Private Sub btnstop_Click(sender As Object, e As EventArgs) Handles btnstop.Click
        If Not txtDisplay.Text.Contains(".") Then
            txtDisplay.Text &= "."
        End If
    End Sub

    ' --- Operational Buttons ---
    Private Sub btnadd_Click(sender As Object, e As EventArgs) Handles btnadd.Click
        SetOperation("+")
    End Sub

    Private Sub btnsub_Click(sender As Object, e As EventArgs) Handles btnsub.Click
        SetOperation("-")
    End Sub

    Private Sub btnmul_Click(sender As Object, e As EventArgs) Handles btnmul.Click
        SetOperation("*")
    End Sub

    Private Sub btndiv_Click(sender As Object, e As EventArgs) Handles btndiv.Click
        SetOperation("/")
    End Sub

    ' Helper method to reduce code repetition
    Private Sub SetOperation(op As String)
        If txtDisplay.Text <> "" Then
            FirstNumber = Val(txtDisplay.Text)
            Operation = op
            txtDisplay.Clear()
        End If
    End Sub

    ' --- Logic Buttons ---
    Private Sub btnequals_Click(sender As Object, e As EventArgs) Handles btnequals.Click
        SecondNumber = Val(txtDisplay.Text)
        Select Case Operation
            Case "+"
                txtDisplay.Text = FirstNumber + SecondNumber
            Case "-"
                txtDisplay.Text = FirstNumber - SecondNumber
            Case "*"
                txtDisplay.Text = FirstNumber * SecondNumber
            Case "/"
                If SecondNumber <> 0 Then
                    txtDisplay.Text = FirstNumber / SecondNumber
                Else
                    MessageBox.Show("Cannot divide by zero")
                    txtDisplay.Clear()
                End If
        End Select
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        txtDisplay.Clear()
        FirstNumber = 0
        SecondNumber = 0
        Operation = ""
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs)
        Dim color As Blue
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Calculator_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub txtDisplay_TextChanged(sender As Object, e As EventArgs) Handles txtDisplay.TextChanged

    End Sub
End Class

Friend Class Blue
End Class
