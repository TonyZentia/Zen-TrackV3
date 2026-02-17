' AppConfig.vb
Module AppConfig
    Public ReadOnly Property ConnStr As String
        Get
            Return "Server=tmv-voicemail1\sqlexpress;Database=ARMMUK;Trusted_Connection=True;TrustServerCertificate=True;"
        End Get
    End Property

    Public ReadOnly Property ContractsShare As String
        Get
            Return "\\tmv-voicemail1\testup" ' <- your UNC path
        End Get
    End Property

    Public ReadOnly Property ExpirySoonDays As Integer
        Get
            Return 30
        End Get
    End Property

    ' Admin usernames (Windows logon names)
    Public ReadOnly Property AdminUsers As String()
        Get
            Return {"jwake", "ashipley", "gdunn", "dburns", "jtubbrit", "ldavidson"}
        End Get
    End Property
End Module

