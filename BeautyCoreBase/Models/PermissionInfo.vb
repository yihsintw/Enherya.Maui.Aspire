Public Class PermissionInfo
    Private _enable_access As Boolean = False
    Public Property enable_access() As Boolean
        Get
            Return _enable_access
        End Get
        Set(ByVal value As Boolean)
            _enable_access = value
        End Set
    End Property

    Private _enable_insert As Boolean = False
    Public Property enable_insert() As Boolean
        Get
            Return _enable_insert
        End Get
        Set(ByVal value As Boolean)
            _enable_insert = value
        End Set
    End Property

    Private _enable_modify As Boolean = False
    Public Property enable_modify() As Boolean
        Get
            Return _enable_modify
        End Get
        Set(ByVal value As Boolean)
            _enable_modify = value
        End Set
    End Property

    Private _enable_delete As Boolean = False
    Public Property enable_delete() As Boolean
        Get
            Return _enable_delete
        End Get
        Set(ByVal value As Boolean)
            _enable_delete = value
        End Set
    End Property

    Private _enable_print As Boolean = False
    Public Property enable_print() As Boolean
        Get
            Return _enable_print
        End Get
        Set(ByVal value As Boolean)
            _enable_print = value
        End Set
    End Property
    ''' <summary>
    ''' 是否檢視全部
    ''' </summary>
    ''' <returns></returns>
    Public Property enable_viewall() As Boolean
    Public Property EligibleDevice As Boolean = True
End Class
