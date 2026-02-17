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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.flpContracts = New System.Windows.Forms.FlowLayoutPanel()
        Me.txtSearchCompany = New System.Windows.Forms.TextBox()
        Me.txtSearchWhatFor = New System.Windows.Forms.TextBox()
        Me.cmbStatus = New System.Windows.Forms.ComboBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExpiringSoon = New System.Windows.Forms.Button()
        Me.txtCompany = New System.Windows.Forms.TextBox()
        Me.txtWhatFor = New System.Windows.Forms.TextBox()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.txtTelephone = New System.Windows.Forms.TextBox()
        Me.txtMobile = New System.Windows.Forms.TextBox()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.txtAddress = New System.Windows.Forms.TextBox()
        Me.txtInformation = New System.Windows.Forms.TextBox()
        Me.txtVendorNumber = New System.Windows.Forms.TextBox()
        Me.cmbNewStatus = New System.Windows.Forms.ComboBox()
        Me.numConValue = New System.Windows.Forms.NumericUpDown()
        Me.dtpStart = New System.Windows.Forms.DateTimePicker()
        Me.dtpEnd = New System.Windows.Forms.DateTimePicker()
        Me.txtManager = New System.Windows.Forms.TextBox()
        Me.btnUploadSave = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.txtSpare1 = New System.Windows.Forms.TextBox()
        Me.txtSpare4 = New System.Windows.Forms.TextBox()
        Me.txtSpare5 = New System.Windows.Forms.TextBox()
        Me.txtSpare2 = New System.Windows.Forms.TextBox()
        Me.txtSpare6 = New System.Windows.Forms.TextBox()
        Me.txtSpare3 = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.pnlLegend = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.cmbDept = New System.Windows.Forms.ComboBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.CreateNewContractToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ViewContractsToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.pbox2 = New System.Windows.Forms.PictureBox()
        Me.lblUSR = New System.Windows.Forms.Label()
        Me.ExportCurrentViewToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExportAllToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.flpContracts.SuspendLayout()
        CType(Me.numConValue, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.pbox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'flpContracts
        '
        Me.flpContracts.AutoScroll = True
        Me.flpContracts.Controls.Add(Me.btnExpiringSoon)
        Me.flpContracts.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.flpContracts.Location = New System.Drawing.Point(0, 154)
        Me.flpContracts.Name = "flpContracts"
        Me.flpContracts.Size = New System.Drawing.Size(1227, 489)
        Me.flpContracts.TabIndex = 0
        Me.flpContracts.WrapContents = False
        '
        'txtSearchCompany
        '
        Me.txtSearchCompany.Location = New System.Drawing.Point(6, 36)
        Me.txtSearchCompany.Name = "txtSearchCompany"
        Me.txtSearchCompany.Size = New System.Drawing.Size(100, 20)
        Me.txtSearchCompany.TabIndex = 2
        '
        'txtSearchWhatFor
        '
        Me.txtSearchWhatFor.Location = New System.Drawing.Point(124, 36)
        Me.txtSearchWhatFor.Name = "txtSearchWhatFor"
        Me.txtSearchWhatFor.Size = New System.Drawing.Size(100, 20)
        Me.txtSearchWhatFor.TabIndex = 3
        '
        'cmbStatus
        '
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.Location = New System.Drawing.Point(243, 36)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.Size = New System.Drawing.Size(121, 21)
        Me.cmbStatus.TabIndex = 4
        '
        'btnSearch
        '
        Me.btnSearch.Location = New System.Drawing.Point(6, 71)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(75, 23)
        Me.btnSearch.TabIndex = 5
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = True
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(124, 71)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 6
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExpiringSoon
        '
        Me.btnExpiringSoon.Location = New System.Drawing.Point(3, 3)
        Me.btnExpiringSoon.Name = "btnExpiringSoon"
        Me.btnExpiringSoon.Size = New System.Drawing.Size(121, 23)
        Me.btnExpiringSoon.TabIndex = 7
        Me.btnExpiringSoon.Text = "Show Expiring"
        Me.btnExpiringSoon.UseVisualStyleBackColor = True
        '
        'txtCompany
        '
        Me.txtCompany.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtCompany.Location = New System.Drawing.Point(19, 48)
        Me.txtCompany.Name = "txtCompany"
        Me.txtCompany.Size = New System.Drawing.Size(100, 20)
        Me.txtCompany.TabIndex = 1
        '
        'txtWhatFor
        '
        Me.txtWhatFor.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtWhatFor.Location = New System.Drawing.Point(542, 103)
        Me.txtWhatFor.Multiline = True
        Me.txtWhatFor.Name = "txtWhatFor"
        Me.txtWhatFor.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtWhatFor.Size = New System.Drawing.Size(294, 57)
        Me.txtWhatFor.TabIndex = 8
        '
        'txtContact
        '
        Me.txtContact.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtContact.Location = New System.Drawing.Point(279, 53)
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(100, 20)
        Me.txtContact.TabIndex = 11
        '
        'txtTelephone
        '
        Me.txtTelephone.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtTelephone.Location = New System.Drawing.Point(302, 48)
        Me.txtTelephone.Name = "txtTelephone"
        Me.txtTelephone.Size = New System.Drawing.Size(100, 20)
        Me.txtTelephone.TabIndex = 3
        '
        'txtMobile
        '
        Me.txtMobile.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtMobile.Location = New System.Drawing.Point(422, 48)
        Me.txtMobile.Name = "txtMobile"
        Me.txtMobile.Size = New System.Drawing.Size(100, 20)
        Me.txtMobile.TabIndex = 4
        '
        'txtEmail
        '
        Me.txtEmail.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtEmail.Location = New System.Drawing.Point(542, 48)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(100, 20)
        Me.txtEmail.TabIndex = 5
        '
        'txtAddress
        '
        Me.txtAddress.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtAddress.Location = New System.Drawing.Point(19, 103)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtAddress.Size = New System.Drawing.Size(228, 57)
        Me.txtAddress.TabIndex = 6
        '
        'txtInformation
        '
        Me.txtInformation.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtInformation.Location = New System.Drawing.Point(302, 103)
        Me.txtInformation.Multiline = True
        Me.txtInformation.Name = "txtInformation"
        Me.txtInformation.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtInformation.Size = New System.Drawing.Size(220, 57)
        Me.txtInformation.TabIndex = 7
        '
        'txtVendorNumber
        '
        Me.txtVendorNumber.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.txtVendorNumber.Location = New System.Drawing.Point(135, 48)
        Me.txtVendorNumber.Name = "txtVendorNumber"
        Me.txtVendorNumber.Size = New System.Drawing.Size(100, 20)
        Me.txtVendorNumber.TabIndex = 2
        '
        'cmbNewStatus
        '
        Me.cmbNewStatus.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.cmbNewStatus.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.cmbNewStatus.FormattingEnabled = True
        Me.cmbNewStatus.Items.AddRange(New Object() {"Active", "Not Yet Active"})
        Me.cmbNewStatus.Location = New System.Drawing.Point(279, 111)
        Me.cmbNewStatus.Name = "cmbNewStatus"
        Me.cmbNewStatus.Size = New System.Drawing.Size(121, 21)
        Me.cmbNewStatus.TabIndex = 13
        '
        'numConValue
        '
        Me.numConValue.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.numConValue.Location = New System.Drawing.Point(420, 111)
        Me.numConValue.Name = "numConValue"
        Me.numConValue.Size = New System.Drawing.Size(120, 20)
        Me.numConValue.TabIndex = 14
        '
        'dtpStart
        '
        Me.dtpStart.Location = New System.Drawing.Point(17, 53)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.Size = New System.Drawing.Size(200, 20)
        Me.dtpStart.TabIndex = 9
        '
        'dtpEnd
        '
        Me.dtpEnd.Location = New System.Drawing.Point(17, 112)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.Size = New System.Drawing.Size(200, 20)
        Me.dtpEnd.TabIndex = 10
        '
        'txtManager
        '
        Me.txtManager.Location = New System.Drawing.Point(1069, 160)
        Me.txtManager.Name = "txtManager"
        Me.txtManager.Size = New System.Drawing.Size(100, 20)
        Me.txtManager.TabIndex = 22
        '
        'btnUploadSave
        '
        Me.btnUploadSave.BackColor = System.Drawing.Color.Honeydew
        Me.btnUploadSave.Location = New System.Drawing.Point(17, 160)
        Me.btnUploadSave.Name = "btnUploadSave"
        Me.btnUploadSave.Size = New System.Drawing.Size(75, 23)
        Me.btnUploadSave.TabIndex = 23
        Me.btnUploadSave.Text = "Upload"
        Me.btnUploadSave.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(1066, 144)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(92, 13)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "Contract Manager"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(300, 87)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(59, 13)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "Information"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(16, 87)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(45, 13)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "Address"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(419, 32)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(38, 13)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = "Mobile"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(416, 95)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(34, 13)
        Me.Label5.TabIndex = 29
        Me.Label5.Text = "Value"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(277, 95)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(37, 13)
        Me.Label6.TabIndex = 30
        Me.Label6.Text = "Status"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(299, 32)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 13)
        Me.Label7.TabIndex = 31
        Me.Label7.Text = "Telephone"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(539, 32)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(73, 13)
        Me.Label8.TabIndex = 32
        Me.Label8.Text = "Email Address"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(398, 37)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(62, 13)
        Me.Label9.TabIndex = 33
        Me.Label9.Text = "Cost Centre"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(277, 37)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(25, 13)
        Me.Label10.TabIndex = 34
        Me.Label10.Text = "Site"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(539, 87)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(82, 13)
        Me.Label11.TabIndex = 35
        Me.Label11.Text = "Contract Details"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(133, 32)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(81, 13)
        Me.Label12.TabIndex = 36
        Me.Label12.Text = "Vendor Number"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(16, 31)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(82, 13)
        Me.Label13.TabIndex = 37
        Me.Label13.Text = "Company Name"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(14, 35)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(98, 13)
        Me.Label14.TabIndex = 38
        Me.Label14.Text = "Contract Start Date"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Location = New System.Drawing.Point(14, 96)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(95, 13)
        Me.Label15.TabIndex = 39
        Me.Label15.Text = "Contract End Date"
        '
        'txtSpare1
        '
        Me.txtSpare1.Location = New System.Drawing.Point(949, 610)
        Me.txtSpare1.Multiline = True
        Me.txtSpare1.Name = "txtSpare1"
        Me.txtSpare1.Size = New System.Drawing.Size(100, 20)
        Me.txtSpare1.TabIndex = 40
        '
        'txtSpare4
        '
        Me.txtSpare4.Location = New System.Drawing.Point(949, 662)
        Me.txtSpare4.Multiline = True
        Me.txtSpare4.Name = "txtSpare4"
        Me.txtSpare4.Size = New System.Drawing.Size(100, 20)
        Me.txtSpare4.TabIndex = 41
        '
        'txtSpare5
        '
        Me.txtSpare5.Location = New System.Drawing.Point(1090, 662)
        Me.txtSpare5.Multiline = True
        Me.txtSpare5.Name = "txtSpare5"
        Me.txtSpare5.Size = New System.Drawing.Size(100, 20)
        Me.txtSpare5.TabIndex = 42
        '
        'txtSpare2
        '
        Me.txtSpare2.Location = New System.Drawing.Point(1090, 610)
        Me.txtSpare2.Multiline = True
        Me.txtSpare2.Name = "txtSpare2"
        Me.txtSpare2.Size = New System.Drawing.Size(100, 20)
        Me.txtSpare2.TabIndex = 43
        '
        'txtSpare6
        '
        Me.txtSpare6.Location = New System.Drawing.Point(1210, 662)
        Me.txtSpare6.Multiline = True
        Me.txtSpare6.Name = "txtSpare6"
        Me.txtSpare6.Size = New System.Drawing.Size(100, 20)
        Me.txtSpare6.TabIndex = 44
        '
        'txtSpare3
        '
        Me.txtSpare3.Location = New System.Drawing.Point(1210, 610)
        Me.txtSpare3.Multiline = True
        Me.txtSpare3.Name = "txtSpare3"
        Me.txtSpare3.Size = New System.Drawing.Size(100, 20)
        Me.txtSpare3.TabIndex = 45
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.GroupBox1.Controls.Add(Me.pnlLegend)
        Me.GroupBox1.Controls.Add(Me.txtAddress)
        Me.GroupBox1.Controls.Add(Me.txtCompany)
        Me.GroupBox1.Controls.Add(Me.txtWhatFor)
        Me.GroupBox1.Controls.Add(Me.txtVendorNumber)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.txtEmail)
        Me.GroupBox1.Controls.Add(Me.txtTelephone)
        Me.GroupBox1.Controls.Add(Me.txtMobile)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtInformation)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Location = New System.Drawing.Point(21, 64)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(1181, 268)
        Me.GroupBox1.TabIndex = 46
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "New Contract "
        '
        'pnlLegend
        '
        Me.pnlLegend.AutoSize = True
        Me.pnlLegend.Location = New System.Drawing.Point(418, 49)
        Me.pnlLegend.Name = "pnlLegend"
        Me.pnlLegend.Size = New System.Drawing.Size(418, 35)
        Me.pnlLegend.TabIndex = 52
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(867, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(335, 81)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 50
        Me.PictureBox1.TabStop = False
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.GroupBox2.Controls.Add(Me.cmbDept)
        Me.GroupBox2.Controls.Add(Me.dtpEnd)
        Me.GroupBox2.Controls.Add(Me.dtpStart)
        Me.GroupBox2.Controls.Add(Me.Label14)
        Me.GroupBox2.Controls.Add(Me.Label15)
        Me.GroupBox2.Controls.Add(Me.txtContact)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.btnUploadSave)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.txtManager)
        Me.GroupBox2.Controls.Add(Me.numConValue)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Controls.Add(Me.cmbNewStatus)
        Me.GroupBox2.Location = New System.Drawing.Point(21, 352)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(1181, 189)
        Me.GroupBox2.TabIndex = 47
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Contract Details"
        '
        'cmbDept
        '
        Me.cmbDept.BackColor = System.Drawing.SystemColors.InactiveBorder
        Me.cmbDept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbDept.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmbDept.FormattingEnabled = True
        Me.cmbDept.Items.AddRange(New Object() {"IT", "Sales", "Production", "Finance", "DC", "A&D"})
        Me.cmbDept.Location = New System.Drawing.Point(401, 53)
        Me.cmbDept.Name = "cmbDept"
        Me.cmbDept.Size = New System.Drawing.Size(121, 21)
        Me.cmbDept.TabIndex = 12
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CreateNewContractToolStripMenuItem, Me.ViewContractsToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1227, 24)
        Me.MenuStrip1.TabIndex = 48
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'CreateNewContractToolStripMenuItem
        '
        Me.CreateNewContractToolStripMenuItem.Name = "CreateNewContractToolStripMenuItem"
        Me.CreateNewContractToolStripMenuItem.Size = New System.Drawing.Size(132, 20)
        Me.CreateNewContractToolStripMenuItem.Text = "Create New Contract "
        '
        'ViewContractsToolStripMenuItem
        '
        Me.ViewContractsToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExportCurrentViewToolStripMenuItem, Me.ExportAllToolStripMenuItem})
        Me.ViewContractsToolStripMenuItem.Name = "ViewContractsToolStripMenuItem"
        Me.ViewContractsToolStripMenuItem.Size = New System.Drawing.Size(98, 20)
        Me.ViewContractsToolStripMenuItem.Text = "View Contracts"
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.Color.Ivory
        Me.GroupBox3.Controls.Add(Me.lblUSR)
        Me.GroupBox3.Controls.Add(Me.Label17)
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Controls.Add(Me.txtSearchCompany)
        Me.GroupBox3.Controls.Add(Me.txtSearchWhatFor)
        Me.GroupBox3.Controls.Add(Me.cmbStatus)
        Me.GroupBox3.Controls.Add(Me.btnSearch)
        Me.GroupBox3.Controls.Add(Me.btnClear)
        Me.GroupBox3.Location = New System.Drawing.Point(21, 36)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(412, 100)
        Me.GroupBox3.TabIndex = 49
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Search Contracts"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(121, 20)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(53, 13)
        Me.Label17.TabIndex = 9
        Me.Label17.Text = "Keywords"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(7, 20)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(82, 13)
        Me.Label16.TabIndex = 8
        Me.Label16.Text = "Company Name"
        '
        'pbox2
        '
        Me.pbox2.Image = CType(resources.GetObject("pbox2.Image"), System.Drawing.Image)
        Me.pbox2.Location = New System.Drawing.Point(439, 27)
        Me.pbox2.Name = "pbox2"
        Me.pbox2.Size = New System.Drawing.Size(241, 31)
        Me.pbox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.pbox2.TabIndex = 51
        Me.pbox2.TabStop = False
        '
        'lblUSR
        '
        Me.lblUSR.AutoSize = True
        Me.lblUSR.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblUSR.ForeColor = System.Drawing.Color.DarkTurquoise
        Me.lblUSR.Location = New System.Drawing.Point(245, 76)
        Me.lblUSR.Name = "lblUSR"
        Me.lblUSR.Size = New System.Drawing.Size(69, 18)
        Me.lblUSR.TabIndex = 52
        Me.lblUSR.Text = "Label18"
        '
        'ExportCurrentViewToolStripMenuItem
        '
        Me.ExportCurrentViewToolStripMenuItem.Name = "ExportCurrentViewToolStripMenuItem"
        Me.ExportCurrentViewToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ExportCurrentViewToolStripMenuItem.Text = "Export Current View"
        '
        'ExportAllToolStripMenuItem
        '
        Me.ExportAllToolStripMenuItem.Name = "ExportAllToolStripMenuItem"
        Me.ExportAllToolStripMenuItem.Size = New System.Drawing.Size(180, 22)
        Me.ExportAllToolStripMenuItem.Text = "Export All "
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.AliceBlue
        Me.ClientSize = New System.Drawing.Size(1227, 643)
        Me.Controls.Add(Me.pbox2)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.txtSpare3)
        Me.Controls.Add(Me.txtSpare6)
        Me.Controls.Add(Me.txtSpare2)
        Me.Controls.Add(Me.txtSpare5)
        Me.Controls.Add(Me.txtSpare4)
        Me.Controls.Add(Me.txtSpare1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.flpContracts)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Zen-Track: Contract Management"
        Me.flpContracts.ResumeLayout(False)
        CType(Me.numConValue, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.pbox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents flpContracts As FlowLayoutPanel
    Friend WithEvents txtSearchCompany As TextBox
    Friend WithEvents txtSearchWhatFor As TextBox
    Friend WithEvents cmbStatus As ComboBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExpiringSoon As Button
    Friend WithEvents txtCompany As TextBox
    Friend WithEvents txtWhatFor As TextBox
    Friend WithEvents txtContact As TextBox
    Friend WithEvents txtTelephone As TextBox
    Friend WithEvents txtMobile As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtInformation As TextBox
    Friend WithEvents txtVendorNumber As TextBox
    Friend WithEvents cmbNewStatus As ComboBox
    Friend WithEvents numConValue As NumericUpDown
    Friend WithEvents dtpStart As DateTimePicker
    Friend WithEvents dtpEnd As DateTimePicker
    Friend WithEvents txtManager As TextBox
    Friend WithEvents btnUploadSave As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents txtSpare1 As TextBox
    Friend WithEvents txtSpare4 As TextBox
    Friend WithEvents txtSpare5 As TextBox
    Friend WithEvents txtSpare2 As TextBox
    Friend WithEvents txtSpare6 As TextBox
    Friend WithEvents txtSpare3 As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents CreateNewContractToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ViewContractsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents cmbDept As ComboBox
    Friend WithEvents pbox2 As PictureBox
    Friend WithEvents pnlLegend As Panel
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents lblUSR As Label
    Friend WithEvents ExportCurrentViewToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExportAllToolStripMenuItem As ToolStripMenuItem
End Class
