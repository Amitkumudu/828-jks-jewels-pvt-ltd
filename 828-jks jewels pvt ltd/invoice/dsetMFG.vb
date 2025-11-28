''Partial Class dsetMFG
''    Partial Public Class labourbill_detDataTable
''        Private Sub labourbill_detDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
''            If (e.Column.ColumnName = Me.DataColumn2.ColumnName) Then
''                'Add user code here
''            End If

''        End Sub

''    End Class
''End Class

'Partial Class dsetMFG
'    Partial Public Class labourbill_detDataTable
'        Private Sub labourbill_detDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
'            If (e.Column.ColumnName = Me.DataColumn1Column.ColumnName) Then
'                'Add user code here
'            End If

'        End Sub

'    End Class
'End Class

Partial Class dsetMFG
    Partial Public Class dt_paymodeDataTable
        Private Sub dt_paymodeDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.ad_amountColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class

    Partial Public Class labourbill_detDataTable
        Private Sub labourbill_detDataTable_ColumnChanging(sender As Object, e As DataColumnChangeEventArgs) Handles Me.ColumnChanging
            If (e.Column.ColumnName = Me.b_freightColumn.ColumnName) Then
                'Add user code here
            End If

        End Sub

    End Class
End Class
