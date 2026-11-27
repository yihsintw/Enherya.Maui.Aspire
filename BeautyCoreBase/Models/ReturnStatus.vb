Public Class ReturnStatus
    Enum enuStatus
        Success
        Fail
        Ok
        Yes
        No
        None
    End Enum

    Sub New()
        Me.IsSuccess = True
    End Sub

    Private _tag As Object
    Public Property Tag() As Object
        Get
            Return _tag
        End Get
        Set(ByVal value As Object)
            _tag = value
        End Set
    End Property

    Private _tag1 As Object
    Public Property Tag1() As Object
        Get
            Return _tag1
        End Get
        Set(ByVal value As Object)
            _tag1 = value
        End Set
    End Property

    Private _status As enuStatus = enuStatus.None
    Public Property status() As enuStatus
        Get
            Return _status
        End Get
        Set(ByVal value As enuStatus)
            _status = value
        End Set
    End Property

    Private _message As String
    Public Property message() As String
        Get
            Return _message
        End Get
        Set(ByVal value As String)
            _message = value
        End Set
    End Property

    Private _isSuccess As Boolean = True
    Public Property IsSuccess() As Boolean
        Get
            Return _isSuccess
        End Get
        Set(ByVal value As Boolean)
            _isSuccess = value
        End Set
    End Property

End Class
