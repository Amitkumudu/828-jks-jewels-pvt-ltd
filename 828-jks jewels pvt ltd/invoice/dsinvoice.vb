'Partial Class dsinvoice
'    Partial Public Class rptsessionDataTable
'        Private Sub rptsessionDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
'            If (e.Column.ColumnName = Me.tagnoColumn.ColumnName) Then
'                'Add user code here
'            End If

'        End Sub

'    End Class

'    Partial Class rptheaderDataTable

'        Private Sub rptheaderDataTable_ColumnChanging(ByVal sender As System.Object, ByVal e As System.Data.DataColumnChangeEventArgs) Handles Me.ColumnChanging
'            'If (e.Column.ColumnName = Me.Column1Column.ColumnName) Then
'            '    'Add user code here
'            'End If

'        End Sub

'    End Class

'End Class

Partial Class dsinvoice
    Partial Public Class rptsessionDataTable
        Private Sub rptsessionDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.hsncodeColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class
End Class
