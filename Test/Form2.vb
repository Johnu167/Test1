Imports Microsoft.Office.Interop
Imports Microsoft.Office.Core

Public Class Form2

    Private Sub UltraButton1_Click(sender As Object, e As EventArgs) Handles UltraButton1.Click
        Dim objExcelApp As Object
        objExcelApp = CreateObject("Excel.Application")
        Dim wb As Object
        wb = objExcelApp.Workbooks.Open("C:\ACIG\BarEmail.xlsx")
        Dim ws As Object
        ws = wb.Sheets(1)

        'First is row, then Column
        ws.Cells(1, 1).Value = "Hello"
        ws.Cells(1, 2).Value = "World"

        'Close the workbook
        wb.Save
        wb.Close
        wb = Nothing
        objExcelApp = Nothing
    End Sub

    Private Sub UltraButton2_Click(sender As Object, e As EventArgs) Handles UltraButton2.Click
        Dim xlApp As Excel.Application
        Dim xlWorkBook As Excel.Workbook
        Dim xlWorkSheet As Excel.Worksheet

        Dim sfilename As String = GetFilePath()
        If sfilename Is Nothing Then Exit Sub

        Dim i As Long
        Dim sSQL As String = ""
        Dim Term_Year As String = ""
        Dim Term_Month As String = ""
        Dim ClientID As String = ""
        Dim Insured_Code As Integer = 0
        Dim State As String = ""
        Dim State_Code As Integer = 0
        Dim Policy_Year As String = ""
        Dim Manhours As String = ""
        Dim nCnt As Integer = 0

        Try

            xlApp = New Excel.Application
            xlWorkBook = xlApp.Workbooks.Open(sfilename)
            xlWorkSheet = xlWorkBook.Worksheets(1)

            Me.Cursor = Cursors.WaitCursor
            Application.DoEvents()
            Dim bOk As Boolean = True
            Dim Man_Hour_ID As Integer = 0
            Dim bDisplayMsg As Boolean = True


            For i = 2 To xlWorkSheet.UsedRange.Rows.Count ' xlWorkSheet.Range("a65536").End(Excel.XlDirection.xlUp).Row
                Term_Year = (xlWorkSheet.Cells(i, "A").value & "").ToString.Trim
                Term_Month = (xlWorkSheet.Cells(i, "B").value & "").ToString.Trim
                ClientID = (xlWorkSheet.Cells(i, "C").value & "").ToString.Trim
                State = (xlWorkSheet.Cells(i, "D").value & "").ToString.Trim
                Policy_Year = (xlWorkSheet.Cells(i, "E").value & "").ToString.Trim
                Manhours = (xlWorkSheet.Cells(i, "F").value & "").ToString.Trim

                If Term_Year = "" And Term_Month = "" Then Exit For

                If State <> "" Then
                    State_Code = cn.ExecScalarInt("Select StateCode From dbACIG.dbo.tblStates where StateAbbr=" & Ticks(State))
                Else

                End If
                If ClientID <> "" Then
                    Insured_Code = cn.ExecScalarInt("Select InsuredCode from dbAtlas.dbo.vmHierarchy_Light Where ClientID=" & Ticks(ClientID))
                End If

                If CInt(Term_Year) > 0 Then
                    Man_Hour_ID = 0
                    sSQL = "Select Top 1 Man_Hour_ID  From tblMan_Hours Where Term_Year=" & Term_Year &
                            " AND Term_Month=" & Term_Month & " AND Insured_Code=" & Insured_Code &
                            " AND State_Code=" & State_Code & " AND Policy_Year=" & Policy_Year
                    Man_Hour_ID = cn.ExecScalarInt(sSQL)
                    If Man_Hour_ID > 0 Then
                        'sSQL = "Duplicate!! Manhours exists for this combination." & vbCrLf & "Term_Year=" & Term_Year &
                        '        vbCrLf & "Term_Month=" & Term_Month &
                        '        vbCrLf & "Client ID=" & ClientID &
                        '        vbCrLf & "State=" & State &
                        '        vbCrLf & "Policy_Year=" & Policy_Year &
                        '        vbCrLf & "Do you want to update the existing value?"

                        sSQL = "Duplicate!! Do you want to update the existing value?"
                        If bDisplayMsg Then
                            bDisplayMsg = False
                            If MessageBox.Show(sSQL, Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                                bOk = False
                            Else
                                bOk = True
                            End If
                        End If

                        If bOk Then 'If duplicate update/insert

                        End If
                    Else 'If not duplicate update/insert

                    End If
                    Application.DoEvents()
                End If
            Next i
            xlWorkBook.Close()
            xlApp.Quit()
            If nCnt > 0 Then MessageBox.Show(nCnt & " Records imported.", Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        Catch ex As Exception
            HandleException(Me.Text, ex)
        Finally
            Me.Cursor = Cursors.Default
            releaseObject(xlApp)
            releaseObject(xlWorkBook)
            releaseObject(xlWorkSheet)
        End Try
    End Sub

    Private Sub releaseObject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub

    Private Function GetFilePath() As String

        With OpenFileDialog1
            .InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop).ToString
            .Filter = "Excel Files|*.xls;*.xlsx|All Files|*.*"
            .FilterIndex = 0
            .RestoreDirectory = True

            If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
                GetFilePath = OpenFileDialog1.FileName
            End If
        End With
    End Function

#Region "Drag drop files for attachments"
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.AllowDrop = True
    End Sub

    Private Sub Form2_DragDrop(sender As Object, e As DragEventArgs) Handles Me.DragDrop
        Dim files() As String = e.Data.GetData(DataFormats.FileDrop)
        For Each path In files
            MsgBox(path)
        Next
    End Sub

    Private Sub Form2_DragEnter(sender As Object, e As DragEventArgs) Handles Me.DragEnter
        If e.Data.GetDataPresent(DataFormats.FileDrop) Then
            e.Effect = DragDropEffects.Copy
        End If
    End Sub
#End Region
End Class