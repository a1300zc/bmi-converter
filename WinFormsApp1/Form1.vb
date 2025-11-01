Public Class Form1
    Private Function BMICategory(bmi As Double) As String
        Select Case bmi
            Case < 18.5
                Return "Underweight"
            Case 18.5 To 24.9
                Return "Normal weight"
            Case 25 To 29.9
                Return "Overweight"
            Case >= 30
                Return "Obese"
            Case Else
                Return "Unknown"
        End Select
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim heightCm As Double
        Dim weightKg As Double

        If Double.TryParse(TextBox1.Text, heightCm) AndAlso Double.TryParse(TextBox2.Text, weightKg) Then
            If heightCm > 0 And weightKg > 0 Then
                Dim heightM As Double = heightCm / 100
                Dim bmi As Double = weightKg / (heightM * heightM)
                Label2.Text = "BMI: " & Math.Round(bmi, 2).ToString()
                Label2.Text &= Environment.NewLine & "Category: " & BMICategory(bmi)
            Else
                MessageBox.Show("Height and weight must be greater than 0.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("Please enter valid numbers for height (cm) and weight (kg).", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub



End Class
