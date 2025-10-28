
Imports ArtGalleryBautista.Form1

Public Class Form1


    Dim artworks As New List(Of Artwork)

    Class Artwork

        Public Property Title As String

        Public Property Artist As String

        Public Property Category As String

        Public Property Price As Double

    End Class

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Try

            If txtTitle.Text = "" Or txtArtist.Text = "" Or cmbCategory.Text = "" Or lblPrice.Text = "" Then

                MessageBox.Show("Please fill all fields.")

                Exit Sub

            End If

            Dim art As New Artwork With {

                .Title = txtTitle.Text,

                .Artist = txtArtist.Text,

                .Category = cmbCategory.Text,

                .Price = Val(lblPrice.Text)

            }
 
            artworks.Add(art)

            dgvArtworks.DataSource = Nothing

            dgvArtworks.DataSource = artworks

        Catch ex As Exception

            MessageBox.Show("Error adding artwork: " & ex.Message)

        End Try

    End Sub

    Private Sub btnAnalyze_Click(sender As Object, e As EventArgs) Handles btnAnalyze.Click

        If artworks.Count = 0 Then

            MessageBox.Show("No artworks to analyze.")

            Exit Sub

        End If

        Dim avg = artworks.Average(Function(a) a.Price)

        Dim highest = artworks.OrderByDescending(Function(a) a.Price).First()

        Dim lowest = artworks.OrderBy(Function(a) a.Price).First()

        Dim categoryCount = artworks.GroupBy(Function(a) a.Category).ToDictionary(Function(g) g.Key, Function(g) g.Count())

        Dim result As String = ""

        result &= "Total Artworks: " & artworks.Count & vbCrLf

        result &= "Average Price: ₱" & avg.ToString("N2") & vbCrLf

        result &= "Highest Priced Artwork: """ & highest.Title & """ by " & highest.Artist & vbCrLf

        result &= "Lowest Priced Artwork: """ & lowest.Title & """ by " & lowest.Artist & vbCrLf

        result &= "Category Breakdown:" & vbCrLf

        For Each cat In categoryCount

            result &= "• " & cat.Key & " - " & cat.Value & vbCrLf

        Next

        txtResult.Text = result

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        artworks.Clear()

        dgvArtworks.DataSource = Nothing

        txtResult.Clear()

        txtTitle.Clear()

        txtArtist.Clear()

        lblPrice.Clear()

        cmbCategory.SelectedIndex = -1

    End Sub

End Class

