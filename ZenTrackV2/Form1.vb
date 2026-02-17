Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports Microsoft.VisualBasic.ApplicationServices

'Copyright Zentia Limited 2026
'Written by T SHIPLEY
Public Class Form1
    Private cmbCurrency As ComboBox
    Private txtAmount As TextBox

    Private ReadOnly CurrentUser As String = Environment.UserName
    Private ReadOnly IsAdmin As Boolean = AdminUsers.Contains(Environment.UserName, StringComparer.OrdinalIgnoreCase)



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'hide Cards and GroupBoxes
        flpContracts.Visible = False
        GroupBox1.Visible = False
        GroupBox2.Visible = False
        GroupBox3.Visible = False
        pbox2.Visible = False
        btnExpiringSoon.Visible = False
        PictureBox1.BringToFront()
        lblUSR.Visible = False
        lblUSR.Text = SystemInformation.UserName


        'hide Spares
        txtSpare1.Visible = False
        txtSpare2.Visible = False
        txtSpare3.Visible = False
        txtSpare4.Visible = False
        txtSpare5.Visible = False
        txtSpare6.Visible = False


        ' Manager is the logged-in Windows user
        txtManager.Text = CurrentUser
        txtManager.ReadOnly = True

        ' Optional: allow blank status in search/new
        If cmbStatus.Items.Count = 0 Then cmbStatus.Items.AddRange({"Active", "Pending", "Expiring", "Expired"})

        cmbStatus.SelectedIndex = -1
        If cmbNewStatus.Items.Count = 0 Then cmbNewStatus.Items.AddRange({"Active", "Pending", "Expiring", "Expired"})
        cmbNewStatus.SelectedIndex = -1
        pnlLegend.Visible = False
        BuildStatusLegend(pnlLegend)

        flpContracts.WrapContents = True
        flpContracts.AutoScroll = True

        LoadCards()
    End Sub

    Private Function StatusColor(status As String) As Color
        Select Case (If(status, "").Trim().ToLowerInvariant())
            Case "active"
                Return Color.SeaGreen
            Case "pending"
                Return Color.DarkOrange
            Case "expired"
                Return Color.Firebrick
            Case "expiring"
                Return Color.Goldenrod   ' amber for soon-to-expire
            Case Else
                Return Color.SlateGray
        End Select
    End Function


    ' ======================
    ' SEARCH BUTTONS
    ' ======================
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        LoadCards(
            company:=txtSearchCompany.Text,
            status:=If(cmbStatus.SelectedItem Is Nothing, "", cmbStatus.SelectedItem.ToString()),
            whatFor:=txtSearchWhatFor.Text
        )
    End Sub



    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtSearchCompany.Clear()
        txtSearchWhatFor.Clear()
        cmbStatus.SelectedIndex = -1
        LoadCards()
    End Sub

    Private Sub btnExpiringSoon_Click(sender As Object, e As EventArgs) Handles btnExpiringSoon.Click
        LoadCards(endTo:=Date.Today.AddDays(ExpirySoonDays))
    End Sub

    ' ======================
    ' LOAD CARDS
    ' ======================
    Private Sub LoadCards(Optional company As String = "",
                          Optional status As String = "",
                          Optional whatFor As String = "",
                          Optional endFrom As Date? = Nothing,
                          Optional endTo As Date? = Nothing)

        Dim sql As String =
"SELECT ContractID, Company, WhatFor, Status, ConValue, CurrencyCode, ContractStart, ContractEnd, Manager, FilePath
 FROM dbo.Contracts
 WHERE (@IsAdmin = 1 OR Manager = @Manager)
   AND (@Company = ''  OR ISNULL(Company,'') LIKE '%' + @Company + '%')
   AND (@WhatFor = ''  OR ISNULL(WhatFor,'') LIKE '%' + @WhatFor + '%')
   AND (@EndFrom IS NULL OR ContractEnd >= @EndFrom)
   AND (@EndTo   IS NULL OR ContractEnd <= @EndTo)
   AND (@Status  = '' OR
        CASE
            WHEN ContractEnd < @Today THEN 'Expired'
            WHEN ContractEnd <= @SoonDate THEN 'Expiring'
            WHEN NULLIF(LTRIM(RTRIM(ISNULL(Status,''))), '') IS NULL THEN 'Active'
            ELSE LTRIM(RTRIM(Status))
        END = @Status
   )
 ORDER BY ContractEnd ASC;"


        flpContracts.SuspendLayout()
        flpContracts.Controls.Clear()

        Using conn As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand(sql, conn)

                ' Keep ONLY your existing filters
                cmd.Parameters.Add("@IsAdmin", SqlDbType.Bit).Value = If(IsAdmin, 1, 0)
                cmd.Parameters.Add("@Manager", SqlDbType.NVarChar, 150).Value = CurrentUser
                cmd.Parameters.Add("@Company", SqlDbType.NVarChar, 200).Value = company.Trim()
                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = If(status, "").Trim()
                cmd.Parameters.Add("@WhatFor", SqlDbType.NVarChar, 200).Value = whatFor.Trim()
                cmd.Parameters.Add("@EndFrom", SqlDbType.Date).Value = If(endFrom.HasValue, endFrom.Value, CType(DBNull.Value, Object))
                cmd.Parameters.Add("@EndTo", SqlDbType.Date).Value = If(endTo.HasValue, endTo.Value, CType(DBNull.Value, Object))
                cmd.Parameters.Add("@Today", SqlDbType.Date).Value = Date.Today
                cmd.Parameters.Add("@SoonDate", SqlDbType.Date).Value = Date.Today.AddDays(ExpirySoonDays)


                conn.Open()
                Using rdr = cmd.ExecuteReader()
                    While rdr.Read()
                        flpContracts.Controls.Add(MakeContractCard(rdr))
                    End While
                End Using

            End Using
        End Using


        flpContracts.ResumeLayout()
    End Sub

    Private Function MakeContractCard(r As IDataRecord) As Control
        Dim id As Integer = CInt(r("ContractID"))
        Dim company As String = NzStr(r("Company"))
        Dim whatFor As String = NzStr(r("WhatFor"))
        Dim status As String = NzStr(r("Status"))   ' raw DB status
        Dim manager As String = NzStr(r("Manager"))
        Dim filePath As String = NzStr(r("FilePath"))
        Dim startDate As Date = CDate(r("ContractStart"))
        Dim endDate As Date = CDate(r("ContractEnd"))
        Dim valueText As String = If(IsDBNull(r("ConValue")), "", CDec(r("ConValue")).ToString("N2"))

        ' ---- Decide display status based on date + DB status ----
        Dim displayStatus As String
        If endDate.Date < Date.Today Then
            ' Already in the past = Expired
            displayStatus = "Expired"
        ElseIf endDate.Date <= Date.Today.AddDays(ExpirySoonDays) Then
            ' Within ExpirySoonDays = Expiring (amber)
            displayStatus = "Expiring"
        ElseIf String.IsNullOrWhiteSpace(status) Then
            displayStatus = "Active"
        Else
            displayStatus = status
        End If

        Dim statusCol As Color = StatusColor(displayStatus)

        ' === Outer container (for layout + shadow) ===
        Dim container As New Panel With {
        .Width = 460,          ' good for 2 per row
        .Height = 120,
        .Margin = New Padding(10),
        .BackColor = flpContracts.BackColor
    }

        ' === Shadow panel ===
        Dim shadow As New Panel With {
        .Width = 440,
        .Height = 100,
        .Left = 6,
        .Top = 6,
        .BackColor = Color.Gainsboro
    }
        container.Controls.Add(shadow)
        shadow.SendToBack()

        ' === Main card panel ===
        Dim card As New Panel With {
        .Width = 440,
        .Height = 100,
        .Left = 0,
        .Top = 0,
        .Padding = New Padding(8),
        .BackColor = Color.White,
        .BorderStyle = BorderStyle.None
    }
        container.Controls.Add(card)
        card.BringToFront()

        ' Rounded corners
        AddHandler card.HandleCreated,
        Sub(sender As Object, e As EventArgs)
            ApplyRoundedCorners(card, 8)
        End Sub

        ' === Status strip on left ===
        Dim strip As New Panel With {
        .BackColor = statusCol,
        .Width = 6,
        .Dock = DockStyle.Left
    }
        card.Controls.Add(strip)

        ' === Status icon (round badge) ===
        Dim pbIcon As New PictureBox With {
        .Width = 28,
        .Height = 28,
        .Location = New Point(strip.Width + 8, 6),
        .SizeMode = PictureBoxSizeMode.Zoom,
        .Image = CreateStatusIcon(displayStatus)
    }
        card.Controls.Add(pbIcon)

        ' Content starts after strip + icon
        Dim contentLeft As Integer = strip.Width + pbIcon.Width + 16

        ' === Labels ===
        Dim lblCompany As New Label With {
        .Text = company,
        .Font = New Font("Segoe UI", 9.5!, FontStyle.Bold),
        .AutoSize = True,
        .Location = New Point(contentLeft, 6)
    }

        Dim lblSub As New Label With {
        .Text = $"{whatFor}  ·  {displayStatus}",
        .Font = New Font("Segoe UI", 8.5!),
        .AutoSize = True,
        .Location = New Point(contentLeft, 26),
        .ForeColor = statusCol
    }

        Dim lblDates As New Label With {
        .Text = $"Start {startDate:dd/MM/yy} → End {endDate:dd/MM/yy}   {If(valueText = "", "", "£" & valueText)}",
        .Font = New Font("Segoe UI", 8.0!),
        .AutoSize = True,
        .Location = New Point(contentLeft, 44)
    }

        Dim lblMgr As New Label With {
        .Text = $"Mgr: {manager}  (ID:{id})",
        .Font = New Font("Segoe UI", 7.5!),
        .AutoSize = True,
        .ForeColor = Color.DimGray,
        .Location = New Point(contentLeft, 62)
    }

        ' === Buttons on the right ===
        Dim btnOpen As New Button With {.Text = "Open", .Width = 60, .Height = 24, .Location = New Point(340, 6)}
        AddHandler btnOpen.Click, Sub() OpenFile(filePath)

        Dim btnFolder As New Button With {.Text = "Folder", .Width = 60, .Height = 24, .Location = New Point(340, 34)}
        AddHandler btnFolder.Click, Sub() OpenFolderSelect(filePath)

        Dim btnDelete As New Button With {.Text = "Del", .Width = 60, .Height = 24, .Location = New Point(340, 62)}
        AddHandler btnDelete.Click, Sub() DeleteContract(id, filePath)

        ' === Expiry highlight on background for expiring/expired ===
        If endDate <= Date.Today.AddDays(ExpirySoonDays) Then
            card.BackColor = Color.MistyRose
        End If

        ' Add controls to card
        card.Controls.Add(lblCompany)
        card.Controls.Add(lblSub)
        card.Controls.Add(lblDates)
        card.Controls.Add(lblMgr)
        card.Controls.Add(btnOpen)
        card.Controls.Add(btnFolder)
        card.Controls.Add(btnDelete)

        ' Tooltip with path
        Dim tt As New ToolTip()
        tt.SetToolTip(card, filePath)

        ' Hover effect
        ApplyHover(card)

        Return container
    End Function






    Private Sub OpenFile(path As String)
        If File.Exists(path) Then
            Process.Start(New ProcessStartInfo(path) With {.UseShellExecute = True})
        Else
            MessageBox.Show("File not found: " & path)
        End If
    End Sub

    Private Sub OpenFolderSelect(path As String)
        If File.Exists(path) Then
            Process.Start("explorer.exe", "/select,""" & path & """")
        Else
            MessageBox.Show("File not found: " & path)
        End If
    End Sub



    Private Sub DeleteContract(contractId As Integer, filePath As String)
        If MessageBox.Show($"Delete contract ID {contractId}? (File deletion is optional in code.)",
                           "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand("DELETE FROM dbo.Contracts WHERE ContractID=@Id", conn)
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = contractId
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ' Optional: also delete the file
        ' Try : If File.Exists(filePath) Then File.Delete(filePath) : Catch : End Try

        LoadCards() ' refresh
    End Sub

    Private Function NzStr(v As Object) As String
        If v Is Nothing OrElse IsDBNull(v) Then Return ""
        Return v.ToString()
    End Function

    ' ======================
    ' UPLOAD + INSERT
    ' ======================
    Private Sub btnUploadSave_Click(sender As Object, e As EventArgs) Handles btnUploadSave.Click
        ' Basic validation: will need further checks 
        If String.IsNullOrWhiteSpace(txtCompany.Text) Then
            MessageBox.Show("Company is required.") : Exit Sub
        End If
        If dtpEnd.Value.Date < dtpStart.Value.Date Then
            MessageBox.Show("Contract End cannot be earlier than Contract Start.") : Exit Sub
        End If

        Using ofd As New OpenFileDialog()
            ofd.Title = "Choose the contract file"
            ofd.Filter = "All files (*.*)|*.*"
            If ofd.ShowDialog() <> DialogResult.OK Then Exit Sub

            Dim srcPath = ofd.FileName
            Dim fileName = Path.GetFileName(srcPath)

            ' Optional: group files into per-company folder
            Dim companyFolder = Path.Combine(ContractsShare, SafeFolderName(txtCompany.Text.Trim()))
            Directory.CreateDirectory(companyFolder)

            Dim destPath = Path.Combine(companyFolder, fileName)
            If File.Exists(destPath) Then
                Dim base = Path.GetFileNameWithoutExtension(fileName)
                Dim ext = Path.GetExtension(fileName)
                destPath = Path.Combine(companyFolder, $"{base}_{DateTime.Now:yyyyMMdd_HHmmss}{ext}")
            End If

            Try
                ' 1) Copy file
                File.Copy(srcPath, destPath, overwrite:=False)

                ' 2) Insert DB row into SQL 
                Dim sql As String =
"INSERT INTO dbo.Contracts
 (Company, WhatFor, Contact, Position, Telephone, Mobile, Email, Address, Information,
  VendorNumber, Status, ConValue, CurrencyCode, ContractStart, ContractEnd, Manager,
  Spare1, Spare2, Spare3, Spare4, Spare5, Spare6, FilePath)
 OUTPUT INSERTED.ContractID
 VALUES
 (@Company, @WhatFor, @Contact, @Position, @Telephone, @Mobile, @Email, @Address, @Information,
  @VendorNumber, @Status, @ConValue, @CurrencyCode, @ContractStart, @ContractEnd, @Manager,
  @Spare1, @Spare2, @Spare3, @Spare4, @Spare5, @Spare6, @FilePath);"



                Using conn As New SqlConnection(ConnStr)
                    conn.Open()
                    Using tran = conn.BeginTransaction()
                        Try
                            Using cmd As New SqlCommand(sql, conn, tran)
                                cmd.Parameters.Add("@Company", SqlDbType.NVarChar, 200).Value = txtCompany.Text.Trim()
                                cmd.Parameters.Add("@WhatFor", SqlDbType.NVarChar, 200).Value = NullIfEmpty(txtWhatFor.Text)
                                cmd.Parameters.Add("@Contact", SqlDbType.NVarChar, 150).Value = NullIfEmpty(txtContact.Text)
                                cmd.Parameters.Add("@Position", SqlDbType.NVarChar, 100).Value = NullIfEmpty(cmbDept.Text)
                                cmd.Parameters.Add("@Telephone", SqlDbType.NVarChar, 50).Value = NullIfEmpty(txtTelephone.Text)
                                cmd.Parameters.Add("@Mobile", SqlDbType.NVarChar, 50).Value = NullIfEmpty(txtMobile.Text)
                                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 200).Value = NullIfEmpty(txtEmail.Text)
                                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 300).Value = NullIfEmpty(txtAddress.Text)
                                cmd.Parameters.Add("@Information", SqlDbType.NVarChar, -1).Value = NullIfEmpty(txtInformation.Text)
                                cmd.Parameters.Add("@VendorNumber", SqlDbType.NVarChar, 100).Value = NullIfEmpty(txtVendorNumber.Text)
                                cmd.Parameters.Add("@Status", SqlDbType.NVarChar, 50).Value = If(cmbNewStatus.SelectedItem Is Nothing, CType(DBNull.Value, Object), cmbNewStatus.SelectedItem.ToString())
                                Dim pConVal = cmd.Parameters.Add("@ConValue", SqlDbType.Decimal)
                                pConVal.Precision = 18 : pConVal.Scale = 2
                                Dim ciAmt = GetCultureForCurrency(CStr(cmbCurrency.SelectedItem))
                                Dim decAmt As Decimal
                                If Not TryParseCurrency(If(txtAmount Is Nothing, "", txtAmount.Text), ciAmt, decAmt) Then
                                    MessageBox.Show("Please enter a valid contract value before saving.") : Exit Sub
                                End If
                                pConVal.Value = decAmt
                                cmd.Parameters.Add("@CurrencyCode", SqlDbType.NVarChar, 3).Value = If(cmbCurrency IsNot Nothing AndAlso cmbCurrency.SelectedItem IsNot Nothing, CStr(cmbCurrency.SelectedItem), "GBP")
                                cmd.Parameters.Add("@ContractStart", SqlDbType.Date).Value = dtpStart.Value.Date
                                cmd.Parameters.Add("@ContractEnd", SqlDbType.Date).Value = dtpEnd.Value.Date
                                cmd.Parameters.Add("@Manager", SqlDbType.NVarChar, 150).Value = CurrentUser
                                cmd.Parameters.Add("@Spare1", SqlDbType.NVarChar, 200).Value = DBNullIfEmpty(txtSpare1)
                                cmd.Parameters.Add("@Spare2", SqlDbType.NVarChar, 200).Value = DBNullIfEmpty(txtSpare2)
                                cmd.Parameters.Add("@Spare3", SqlDbType.NVarChar, 200).Value = DBNullIfEmpty(txtSpare3)
                                cmd.Parameters.Add("@Spare4", SqlDbType.NVarChar, 200).Value = DBNullIfEmpty(txtSpare4)
                                cmd.Parameters.Add("@Spare5", SqlDbType.NVarChar, 200).Value = DBNullIfEmpty(txtSpare5)
                                cmd.Parameters.Add("@Spare6", SqlDbType.NVarChar, 200).Value = DBNullIfEmpty(txtSpare6)
                                cmd.Parameters.Add("@FilePath", SqlDbType.NVarChar, 500).Value = destPath

                                Dim newId As Integer = CInt(cmd.ExecuteScalar())
                                tran.Commit()
                                MessageBox.Show($"Saved. ContractID = {newId}")
                            End Using
                        Catch
                            tran.Rollback()
                            ' clean up the copied file if DB insert failed
                            Try : If File.Exists(destPath) Then File.Delete(destPath) : 
                            Catch
                            End Try
                            Throw
                        End Try
                    End Using
                End Using

                ClearNewContractForm()
                LoadCards()

            Catch ex As UnauthorizedAccessException
                MessageBox.Show("Access denied to the network share.")
            Catch ex As IOException
                MessageBox.Show("File I/O error: " & ex.Message)
            Catch ex As SqlException
                MessageBox.Show("Database error: " & ex.Message)
            Catch ex As Exception
                MessageBox.Show("Unexpected error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Function SafeFolderName(input As String) As String
        Dim invalid = Path.GetInvalidFileNameChars()
        For Each ch In invalid
            input = input.Replace(ch, "_"c)
        Next
        If input.Trim().Length = 0 Then input = "UnknownCompany"
        Return input
    End Function

    Private Function NullIfEmpty(s As String) As Object
        Dim t = (If(s, "")).Trim()
        If t.Length = 0 Then Return DBNull.Value
        Return t
    End Function

    Private Function DBNullIfEmpty(tb As TextBox) As Object
        Dim t = (If(tb.Text, "")).Trim()
        If t.Length = 0 Then Return DBNull.Value
        Return t
    End Function

    Private Sub ClearNewContractForm()
        txtCompany.Clear()
        txtWhatFor.Clear()
        txtContact.Clear()
        'cmbDept.Clear()
        txtTelephone.Clear()
        txtMobile.Clear()
        txtEmail.Clear()
        txtAddress.Clear()
        txtInformation.Clear()
        txtVendorNumber.Clear()
        cmbNewStatus.SelectedIndex = -1
        numConValue.Value = 0
        dtpStart.Value = Date.Today
        dtpEnd.Value = Date.Today
        txtSpare1.Clear() : txtSpare2.Clear() : txtSpare3.Clear()
        txtSpare4.Clear() : txtSpare5.Clear() : txtSpare6.Clear()
    End Sub

    Private Sub Label13_Click(sender As Object, e As EventArgs) Handles Label13.Click

    End Sub

    Private Sub txtTelephone_TextChanged(sender As Object, e As EventArgs) Handles txtTelephone.TextChanged

    End Sub

    Private Sub numConValue_ValueChanged(sender As Object, e As EventArgs) Handles numConValue.ValueChanged

    End Sub

    Private Sub CreateNewContractToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CreateNewContractToolStripMenuItem.Click
        PictureBox1.Visible = False
        pbox2.Visible = True
        flpContracts.Visible = False
        GroupBox1.Visible = True
        GroupBox2.Visible = True
        GroupBox3.Visible = False
        pnlLegend.Visible = False
        lblUSR.Visible = False

    End Sub

    Private Sub ViewContractsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ViewContractsToolStripMenuItem.Click
        'show Cards and Search Box
        GroupBox1.Visible = False
        GroupBox2.Visible = False
        flpContracts.Visible = True
        GroupBox3.Visible = True
        pnlLegend.Visible = True
        lblUSR.Visible = True
    End Sub

    Private Sub txt30Days_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Function GetCultureForCurrency(code As String) As Globalization.CultureInfo
        If code Is Nothing Then Return Globalization.CultureInfo.InvariantCulture
        Select Case code.ToUpperInvariant()
            Case "GBP" : Return New Globalization.CultureInfo("en-GB")
            Case "EUR" : Return New Globalization.CultureInfo("en-IE")
            Case "USD" : Return New Globalization.CultureInfo("en-US")
            Case Else : Return Globalization.CultureInfo.InvariantCulture
        End Select
    End Function

    Private Function NormalizeCurrencyString(input As String, culture As Globalization.CultureInfo) As String
        If String.IsNullOrWhiteSpace(input) Then Return ""
        Dim s = input.Trim()
        s = s.Replace("£", "").Replace("€", "").Replace("$", "")
        s = s.Replace(" ", "").Replace(culture.NumberFormat.CurrencySymbol, "")
        Dim decSep = culture.NumberFormat.NumberDecimalSeparator
        Dim lastDot = s.LastIndexOf("."c)
        Dim lastComma = s.LastIndexOf(","c)
        If lastDot >= 0 AndAlso lastComma >= 0 Then
            If lastDot > lastComma Then s = s.Replace(",", "")
            If lastComma > lastDot Then s = s.Replace(".", "")
        End If
        If s.Contains(".") AndAlso decSep <> "." Then s = s.Replace(".", decSep)
        If s.Contains(",") AndAlso decSep <> "," Then s = s.Replace(",", decSep)
        Return s
    End Function

    Private Function TryParseCurrency(input As String, culture As Globalization.CultureInfo, ByRef amount As Decimal) As Boolean
        Dim styles = Globalization.NumberStyles.Currency
        If Decimal.TryParse(input, styles, culture, amount) Then Return True
        Dim norm = NormalizeCurrencyString(input, culture)
        Return Decimal.TryParse(norm, Globalization.NumberStyles.Number Or Globalization.NumberStyles.AllowLeadingSign, culture, amount)
    End Function

    Private Function FormatAsCurrency(amount As Decimal, currencyCode As String) As String
        Dim ci = GetCultureForCurrency(currencyCode)
        Return String.Format(ci, "{0:C}", amount)
    End Function

    Private Sub ApplyRoundedCorners(ctrl As Control, radius As Integer)
        Dim path As New GraphicsPath()
        Dim rect As Rectangle = New Rectangle(0, 0, ctrl.Width, ctrl.Height)
        Dim d As Integer = radius * 2

        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()

        ctrl.Region = New Region(path)
    End Sub

    Private Sub ApplyHover(card As Panel)
        Dim baseColor As Color = card.BackColor
        Dim hoverColor As Color = ControlPaint.Light(baseColor)

        Dim enterHandler As EventHandler =
        Sub(sender As Object, e As EventArgs)
            card.BackColor = hoverColor
        End Sub

        Dim leaveHandler As EventHandler =
        Sub(sender As Object, e As EventArgs)
            card.BackColor = baseColor
        End Sub

        AddHandler card.MouseEnter, enterHandler
        AddHandler card.MouseLeave, leaveHandler

        ' Make children trigger the same hover effect
        For Each c As Control In card.Controls
            AddHandler c.MouseEnter, enterHandler
            AddHandler c.MouseLeave, leaveHandler
        Next
    End Sub

    Private Sub BuildStatusLegend(container As Control)
        container.Controls.Clear()

        Dim items = New List(Of (Name As String, Col As Color)) From {
        ("Active", StatusColor("Active")),
        ("Pending", StatusColor("Pending")),
        ("Expired", StatusColor("Expired"))
    }

        Dim x As Integer = 0
        For Each it In items
            ' Colour swatch
            Dim swatch As New Panel With {
            .BackColor = it.Col,
            .Width = 14,
            .Height = 14,
            .Left = x,
            .Top = 4
        }

            ' Rounded corners for the swatch
            AddHandler swatch.HandleCreated,
            Sub()
                ApplyRoundedCorners(swatch, 3)
            End Sub

            container.Controls.Add(swatch)

            ' Label
            Dim lbl As New Label With {
            .Text = " " & it.Name & "   ",
            .Left = x + 16,
            .Top = 0,
            .AutoSize = True,
            .Font = New Font("Segoe UI", 8.5!, FontStyle.Regular)
        }

            container.Controls.Add(lbl)

            x = lbl.Right + 4
        Next
    End Sub



    ' --- Force-create & place currency controls safely ---
    Private Sub EnsureCurrencyControls()
        Try
            Dim container As Control = Nothing
            If numConValue IsNot Nothing AndAlso numConValue.Parent IsNot Nothing Then
                container = numConValue.Parent
            Else
                container = Me
            End If

            If cmbCurrency Is Nothing Then
                cmbCurrency = New ComboBox() With {
                    .DropDownStyle = ComboBoxStyle.DropDownList,
                    .Width = 70,
                    .Name = "cmbCurrency"
                }
                cmbCurrency.Items.AddRange(New Object() {"GBP", "EUR", "USD"})
                cmbCurrency.SelectedItem = "GBP"
                container.Controls.Add(cmbCurrency)
            End If

            If txtAmount Is Nothing Then
                txtAmount = New TextBox() With {.Width = 160, .Name = "txtAmount"}
                container.Controls.Add(txtAmount)
            End If

            Dim baseLoc As Point
            If numConValue IsNot Nothing Then
                baseLoc = numConValue.Location
                numConValue.Visible = False
            Else
                baseLoc = New Point(420, 111)
            End If

            cmbCurrency.Location = New Point(baseLoc.X, baseLoc.Y)
            txtAmount.Location = New Point(cmbCurrency.Right + 8, baseLoc.Y - 1)

            cmbCurrency.BringToFront() : txtAmount.BringToFront()

            RemoveHandler txtAmount.Leave, AddressOf TxtAmount_Leave
            AddHandler txtAmount.Leave, AddressOf TxtAmount_Leave

            RemoveHandler cmbCurrency.SelectedIndexChanged, AddressOf CmbCurrency_SelectedIndexChanged
            AddHandler cmbCurrency.SelectedIndexChanged, AddressOf CmbCurrency_SelectedIndexChanged
        Catch
        End Try
    End Sub

    Private Sub TxtAmount_Leave(sender As Object, e As EventArgs)
        Dim amt As Decimal
        Dim ci = GetCultureForCurrency(If(TryCast(cmbCurrency?.SelectedItem, String), "GBP"))
        If TryParseCurrency(txtAmount.Text.Trim(), ci, amt) Then
            txtAmount.Text = FormatAsCurrency(amt, If(TryCast(cmbCurrency?.SelectedItem, String), "GBP"))
        End If
    End Sub

    Private Function CreateStatusIcon(status As String) As Image
        Dim bmp As New Bitmap(28, 28)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            Dim col As Color
            Dim symbol As String

            Select Case (If(status, "").Trim().ToLowerInvariant())
                Case "active"
                    col = Color.SeaGreen
                    symbol = "✔"
                Case "pending"
                    col = Color.DarkOrange
                    symbol = "⏳"
                Case "expired"
                    col = Color.Firebrick
                    symbol = "!"
                Case "expiring"
                    col = Color.Goldenrod
                    symbol = "⏳"
                Case Else
                    col = Color.Gray
                    symbol = "?"
            End Select

            Using b As New SolidBrush(col)
                g.FillEllipse(b, 0, 0, 28, 28)
            End Using

            Using f As New Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel)
                Dim textSize = g.MeasureString(symbol, f)
                g.DrawString(symbol,
                         f,
                         Brushes.White,
                         (28 - textSize.Width) / 2,
                         (28 - textSize.Height) / 2)
            End Using
        End Using

        Return bmp
    End Function



    Private Sub CmbCurrency_SelectedIndexChanged(sender As Object, e As EventArgs)
        Dim amt As Decimal
        Dim ci = GetCultureForCurrency(If(TryCast(cmbCurrency?.SelectedItem, String), "GBP"))
        If TryParseCurrency(txtAmount.Text.Trim(), ci, amt) Then
            txtAmount.Text = FormatAsCurrency(amt, If(TryCast(cmbCurrency?.SelectedItem, String), "GBP"))
        End If
    End Sub
    ' --- /EnsureCurrencyControls ---


    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        EnsureCurrencyControls()
    End Sub

    Private Sub Label11_Click(sender As Object, e As EventArgs) Handles Label11.Click

    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label18_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label17_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label18_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub labUSRtxt_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub StatusStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs)

    End Sub
End Class


