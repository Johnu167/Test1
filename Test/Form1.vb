Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '''''''''''''   loadedAssembly = Assembly.LoadFile("C:\Folder\AssemblyName.dll")
        Me.Visible = False
        Application.DoEvents()

        Try
            Dim B_DEBUG As Boolean = False
            Dim S_SERVER As String = ""

            '--###############################################################################
            STR_CONNECT = "integrated security=SSPI;data source=SERVER_NAME;" &
                      "persist security info=False;initial catalog=dbPolicies"

            'will set to true in debug mode
            B_DEBUG = True ' Debugger.IsAttached

            If B_DEBUG Then
                '   acigsqldev15    prodsqlint.acig.com 
                S_SERVER = "prodsqlint.acig.com "
            Else
                If My.Application.CommandLineArgs.Count > 0 Then
                    S_SERVER = My.Application.CommandLineArgs(0).ToString().Trim
                End If
            End If



            If S_SERVER.Length = 0 Then
                MessageBox.Show("Server not found: " & S_SERVER, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Stop)
                Application.Exit()
                Exit Sub
            End If

            STR_CONNECT = STR_CONNECT.Replace("SERVER_NAME", S_SERVER)

            '--###############################################################################



            cn = New clsConnection

            If Not cn.IsConGood() Then
                Me.Close()
                Application.Exit()
                Exit Sub
            End If



            cryViewer.Visible = False
            cryViewer.ReportSource = REPORT_PATH & "Policy_Forms_Listing_by_Policy Number.rpt"
            cryViewer.ReportSource = Nothing
            cryViewer.Visible = True

            DisplayReports()



        Catch ex As Exception
            HandleException("Liability System", ex)
        Finally
            Me.Visible = True
            Threading.Thread.Sleep(3000)

            Me.Enabled = True
        End Try
    End Sub

    Private Sub DisplayReports()
        Dim di As New DirectoryInfo(REPORT_PATH)
        ' Create an array representing the files in the current directory.
        Dim fi As FileInfo() = di.GetFiles()
        ' Print out the names of the files in the current directory.
        Dim fiTemp As FileInfo

        Try
            lstReports.BeginUpdate()
            lstReports.Items.Clear()
            For Each fiTemp In fi
                lstReports.Items.Add(fiTemp.Name).ToString()
            Next fiTemp
            ' Display items in columns.
            lstReports.MultiColumn = True
            ' Determine the width of the items in the list to get the best column width setting.
            'Dim width As Integer = CInt(lstReports.CreateGraphics().MeasureString(lstReports.Items(lstReports.Items.Count - 1).ToString(), _
            '   lstReports.Font).Width)
            ' Set the column width based on the width of each item in the list.
            'lstReports.ColumnWidth = width
            'below commented code with normal resolution and goes bad with diff resolution, hardcode 
            lstReports.ColumnWidth = 350
        Catch ex As Exception
            MessageBox.Show(ex.Message, "DisplayReports", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            di = Nothing
            fi = Nothing
            fiTemp = Nothing
            lstReports.EndUpdate()
        End Try
    End Sub

    Private Sub lstReports_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstReports.SelectedIndexChanged
        If lstReports.Items.Count = 0 Then Exit Sub

        lstReports.Enabled = False
        Me.Cursor = Cursors.WaitCursor
        Application.DoEvents()
        Try
            '     cryViewer.ReportSource = REPORT_PATH & lstReports.SelectedItem
            Dim rep As New ReportDocument
            rep.Load(REPORT_PATH & lstReports.SelectedItem)
            cryViewer.ReportSource = rep

        Catch ex As Exception
            MessageBox.Show(ex.Message, "lstReports_SelectedIndexChanged", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            lstReports.Enabled = True
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        Try
            Process.Start("P:\Policies\Extra_Docs")
        Catch ex As Exception
            MessageBox.Show(ex.Message, "btnOpen_Click", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
