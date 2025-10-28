<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.artworkTitle = New System.Windows.Forms.TextBox()
        Me.ContextMenuStrip1 = New System.Windows.Forms.ContextMenuStrip(Me.components)
        Me.artistName = New System.Windows.Forms.TextBox()
        Me.artworkPrice = New System.Windows.Forms.TextBox()
        Me.artworkCategory = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.addArtworkButton = New System.Windows.Forms.Button()
        Me.analyzeExhibitButton = New System.Windows.Forms.Button()
        Me.clearButton = New System.Windows.Forms.Button()
        Me.artworkListBox = New System.Windows.Forms.ListBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'artworkTitle
        '
        Me.artworkTitle.Location = New System.Drawing.Point(167, 37)
        Me.artworkTitle.Name = "artworkTitle"
        Me.artworkTitle.Size = New System.Drawing.Size(207, 20)
        Me.artworkTitle.TabIndex = 0
        '
        'ContextMenuStrip1
        '
        Me.ContextMenuStrip1.Name = "ContextMenuStrip1"
        Me.ContextMenuStrip1.Size = New System.Drawing.Size(61, 4)
        '
        'artistName
        '
        Me.artistName.Location = New System.Drawing.Point(407, 37)
        Me.artistName.Name = "artistName"
        Me.artistName.Size = New System.Drawing.Size(207, 20)
        Me.artistName.TabIndex = 2
        '
        'artworkPrice
        '
        Me.artworkPrice.Location = New System.Drawing.Point(167, 102)
        Me.artworkPrice.Name = "artworkPrice"
        Me.artworkPrice.Size = New System.Drawing.Size(207, 20)
        Me.artworkPrice.TabIndex = 3
        '
        'artworkCategory
        '
        Me.artworkCategory.FormattingEnabled = True
        Me.artworkCategory.Items.AddRange(New Object() {"Painting", "Sculpture", "Digital Art", "Photography", "Crafts"})
        Me.artworkCategory.Location = New System.Drawing.Point(407, 102)
        Me.artworkCategory.Name = "artworkCategory"
        Me.artworkCategory.Size = New System.Drawing.Size(207, 21)
        Me.artworkCategory.TabIndex = 4
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(164, 21)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Artwork Title"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(404, 21)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Artist Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(164, 82)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(101, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Artwork Price (PHP)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(404, 82)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Artwork Category"
        '
        'addArtworkButton
        '
        Me.addArtworkButton.Location = New System.Drawing.Point(168, 142)
        Me.addArtworkButton.Name = "addArtworkButton"
        Me.addArtworkButton.Size = New System.Drawing.Size(128, 32)
        Me.addArtworkButton.TabIndex = 9
        Me.addArtworkButton.Text = "Add Artwork"
        Me.addArtworkButton.UseVisualStyleBackColor = True
        '
        'analyzeExhibitButton
        '
        Me.analyzeExhibitButton.Location = New System.Drawing.Point(329, 142)
        Me.analyzeExhibitButton.Name = "analyzeExhibitButton"
        Me.analyzeExhibitButton.Size = New System.Drawing.Size(127, 32)
        Me.analyzeExhibitButton.TabIndex = 10
        Me.analyzeExhibitButton.Text = "Analyze Exhibit"
        Me.analyzeExhibitButton.UseVisualStyleBackColor = True
        '
        'clearButton
        '
        Me.clearButton.Location = New System.Drawing.Point(485, 142)
        Me.clearButton.Name = "clearButton"
        Me.clearButton.Size = New System.Drawing.Size(130, 32)
        Me.clearButton.TabIndex = 11
        Me.clearButton.Text = "Clear"
        Me.clearButton.UseVisualStyleBackColor = True
        '
        'artworkListBox
        '
        Me.artworkListBox.FormattingEnabled = True
        Me.artworkListBox.Location = New System.Drawing.Point(168, 209)
        Me.artworkListBox.Name = "artworkListBox"
        Me.artworkListBox.Size = New System.Drawing.Size(447, 147)
        Me.artworkListBox.TabIndex = 12
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(164, 190)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 13)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "List of Artworks"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.artworkListBox)
        Me.Controls.Add(Me.clearButton)
        Me.Controls.Add(Me.analyzeExhibitButton)
        Me.Controls.Add(Me.addArtworkButton)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.artworkCategory)
        Me.Controls.Add(Me.artworkPrice)
        Me.Controls.Add(Me.artistName)
        Me.Controls.Add(Me.artworkTitle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents artworkTitle As TextBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents artistName As TextBox
    Friend WithEvents artworkPrice As TextBox
    Friend WithEvents artworkCategory As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents addArtworkButton As Button
    Friend WithEvents analyzeExhibitButton As Button
    Friend WithEvents clearButton As Button
    Friend WithEvents artworkListBox As ListBox
    Friend WithEvents Label5 As Label
End Class
