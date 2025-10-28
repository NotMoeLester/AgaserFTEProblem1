Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles addArtworkButton.Click
        Dim price As Decimal

        If String.IsNullOrWhiteSpace(artworkTitle.Text) OrElse
           String.IsNullOrWhiteSpace(artistName.Text) OrElse
           String.IsNullOrWhiteSpace(artworkPrice.Text) OrElse
           String.IsNullOrWhiteSpace(artworkCategory.Text) Then

            MessageBox.Show("Please fill out everything before adding artwork.")
            Exit Sub
        End If

        If Not Decimal.TryParse(artworkPrice.Text, price) Then
            MessageBox.Show("Please enter a valid price.")
            Exit Sub
        End If

        Dim artworkInfo As String = $"Title: {artworkTitle.Text} | " &
                                    $"Artist: {artistName.Text} | " &
                                    $"Price: ${price} | " &
                                    $"Category: {artworkCategory.Text}"

        artworkListBox.Items.Add(artworkInfo)

        artworkTitle.Clear()
        artistName.Clear()
        artworkPrice.Clear()
        artworkCategory.SelectedIndex = -1
    End Sub



    Private Sub clearButton_Click(sender As Object, e As EventArgs) Handles clearButton.Click
        artworkListBox.Items.Clear()
    End Sub

    'Private Sub clearButton_Click(sender As Object, e As EventArgs) Handles clearButton.Click
    ' artworkListBox.SelectedItems.Clear()
    ' End Sub



    Private Sub analyzeExhibitButton_Click(sender As Object, e As EventArgs) Handles analyzeExhibitButton.Click
        If artworkListBox.Items.Count = 0 Then
            MessageBox.Show("Please enter artworks first.")
            Exit Sub
        End If

        Dim total As Decimal = 0
        Dim highest As Decimal = Decimal.MinValue
        Dim lowest As Decimal = Decimal.MaxValue
        Dim count As Integer = artworkListBox.Items.Count
        Dim categoryCount As New Dictionary(Of String, Integer)

        For Each item As String In artworkListBox.Items

            Dim parts() As String = item.Split("|"c)
            Dim pricePart As String = parts(2).Replace("Price:", "").Replace("$", "").Trim()
            Dim categoryPart As String = parts(3).Replace("Category:", "").Trim()

            Dim price As Decimal = Decimal.Parse(pricePart)

            total += price
            If price > highest Then highest = price
            If price < lowest Then lowest = price

            If categoryCount.ContainsKey(categoryPart) Then
                categoryCount(categoryPart) += 1
            Else
                categoryCount.Add(categoryPart, 1)
            End If
        Next

        Dim average As Decimal = total / count
        Dim categoryText As String = ""

        For Each Item In categoryCount
            categoryText &= Item.Key & ": " & Item.Value & " artworks" & vbCrLf
        Next

        MessageBox.Show("Total Artworks: " & count &
                        vbCrLf & "Average Price: $" & Math.Round(average) &
                        vbCrLf & "Highest Price: $" & highest &
                        vbCrLf & "Lowest Price: $" & lowest &
                        vbCrLf & vbCrLf & "Category Breakdown:" & vbCrLf & categoryText)
    End Sub

End Class
