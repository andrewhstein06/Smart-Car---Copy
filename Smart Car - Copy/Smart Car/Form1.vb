'Andrew Stein

'to calculte the price of a car rental

'10/12/2021
Option Strict On
Public Class Form1

    Const cdecdailyprice As Decimal = 29.99D
    Const cdecpermileprice As Decimal = 0.39D
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtcarpricetitle.Text = "Only $" & cdecdailyprice.ToString & " per day and $" & cdecpermileprice.ToString & " per mile."
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

    Private Sub btnDisplayFare_Click(sender As Object, e As EventArgs) Handles btnDisplayFare.Click

        Dim decfinalcost As Decimal

        Dim strnumberofdays As String
        Dim strnumberofmiles As String

        Dim intnumberofdays As Integer
        Dim intnumberofmiles As Integer


        strnumberofdays = txtnumberofdays.Text
        intnumberofdays = Convert.ToInt32(strnumberofdays)
        strnumberofmiles = txtnumberofmiles.Text
        intnumberofmiles = Convert.ToInt32(strnumberofmiles)

        decfinalcost = Convert.ToDecimal(intnumberofdays * cdecdailyprice) + (intnumberofmiles * cdecpermileprice)
        txttotalcost.Text = decfinalcost.ToString("C")


    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txttotalcost.Clear()
        txtnumberofmiles.Clear()
        txtnumberofdays.Clear()

    End Sub
End Class
