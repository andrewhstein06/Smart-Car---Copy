<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.txtnumberofdays = New System.Windows.Forms.TextBox()
        Me.txtnumberofmiles = New System.Windows.Forms.TextBox()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDisplayFare = New System.Windows.Forms.Button()
        Me.txttotalcostname = New System.Windows.Forms.TextBox()
        Me.txttotalcost = New System.Windows.Forms.TextBox()
        Me.txtcarpricetitle = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'TextBox1
        '
        Me.TextBox1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(495, 28)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.ReadOnly = True
        Me.TextBox1.Size = New System.Drawing.Size(136, 29)
        Me.TextBox1.TabIndex = 0
        Me.TextBox1.Text = "Number of Days:"
        '
        'TextBox3
        '
        Me.TextBox3.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox3.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox3.Location = New System.Drawing.Point(806, 30)
        Me.TextBox3.Multiline = True
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.ReadOnly = True
        Me.TextBox3.Size = New System.Drawing.Size(143, 29)
        Me.TextBox3.TabIndex = 2
        Me.TextBox3.Text = "Number of Miles:"
        '
        'txtnumberofdays
        '
        Me.txtnumberofdays.BackColor = System.Drawing.Color.SkyBlue
        Me.txtnumberofdays.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnumberofdays.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnumberofdays.Location = New System.Drawing.Point(507, 95)
        Me.txtnumberofdays.Multiline = True
        Me.txtnumberofdays.Name = "txtnumberofdays"
        Me.txtnumberofdays.Size = New System.Drawing.Size(46, 34)
        Me.txtnumberofdays.TabIndex = 3
        '
        'txtnumberofmiles
        '
        Me.txtnumberofmiles.BackColor = System.Drawing.Color.SkyBlue
        Me.txtnumberofmiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnumberofmiles.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnumberofmiles.Location = New System.Drawing.Point(940, 106)
        Me.txtnumberofmiles.Multiline = True
        Me.txtnumberofmiles.Name = "txtnumberofmiles"
        Me.txtnumberofmiles.Size = New System.Drawing.Size(74, 40)
        Me.txtnumberofmiles.TabIndex = 4
        '
        'btnClose
        '
        Me.btnClose.BackColor = System.Drawing.Color.Gray
        Me.btnClose.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.ForeColor = System.Drawing.Color.White
        Me.btnClose.Location = New System.Drawing.Point(878, 593)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(102, 65)
        Me.btnClose.TabIndex = 5
        Me.btnClose.Text = "Close"
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Gray
        Me.btnClear.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(247, 588)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(122, 67)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnDisplayFare
        '
        Me.btnDisplayFare.BackColor = System.Drawing.Color.Gray
        Me.btnDisplayFare.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDisplayFare.ForeColor = System.Drawing.Color.White
        Me.btnDisplayFare.Location = New System.Drawing.Point(488, 553)
        Me.btnDisplayFare.Name = "btnDisplayFare"
        Me.btnDisplayFare.Size = New System.Drawing.Size(174, 62)
        Me.btnDisplayFare.TabIndex = 7
        Me.btnDisplayFare.Text = "Display Fare"
        Me.btnDisplayFare.UseVisualStyleBackColor = False
        '
        'txttotalcostname
        '
        Me.txttotalcostname.BackColor = System.Drawing.Color.Gray
        Me.txttotalcostname.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotalcostname.ForeColor = System.Drawing.Color.White
        Me.txttotalcostname.Location = New System.Drawing.Point(438, 622)
        Me.txttotalcostname.Multiline = True
        Me.txttotalcostname.Name = "txttotalcostname"
        Me.txttotalcostname.ReadOnly = True
        Me.txttotalcostname.Size = New System.Drawing.Size(128, 43)
        Me.txttotalcostname.TabIndex = 8
        Me.txttotalcostname.Text = "Total Cost of Rental:"
        '
        'txttotalcost
        '
        Me.txttotalcost.BackColor = System.Drawing.Color.Gray
        Me.txttotalcost.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotalcost.ForeColor = System.Drawing.Color.White
        Me.txttotalcost.Location = New System.Drawing.Point(575, 632)
        Me.txttotalcost.Multiline = True
        Me.txttotalcost.Name = "txttotalcost"
        Me.txttotalcost.Size = New System.Drawing.Size(142, 32)
        Me.txttotalcost.TabIndex = 9
        '
        'txtcarpricetitle
        '
        Me.txtcarpricetitle.BackColor = System.Drawing.Color.WhiteSmoke
        Me.txtcarpricetitle.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtcarpricetitle.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcarpricetitle.Location = New System.Drawing.Point(25, 116)
        Me.txtcarpricetitle.Multiline = True
        Me.txtcarpricetitle.Name = "txtcarpricetitle"
        Me.txtcarpricetitle.Size = New System.Drawing.Size(424, 40)
        Me.txtcarpricetitle.TabIndex = 11
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.Smart_Car.My.Resources.Resources.Screenshot_2021_10_08_093147
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1000, 667)
        Me.Controls.Add(Me.txtcarpricetitle)
        Me.Controls.Add(Me.txttotalcost)
        Me.Controls.Add(Me.txttotalcostname)
        Me.Controls.Add(Me.btnDisplayFare)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.txtnumberofmiles)
        Me.Controls.Add(Me.txtnumberofdays)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.TextBox1)
        Me.DoubleBuffered = True
        Me.Name = "Form1"
        Me.Text = "Smart Car Rental"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents txtnumberofdays As TextBox
    Friend WithEvents txtnumberofmiles As TextBox
    Friend WithEvents btnClose As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDisplayFare As Button
    Friend WithEvents txttotalcostname As TextBox
    Friend WithEvents txttotalcost As TextBox
    Friend WithEvents txtcarpricetitle As TextBox
End Class
