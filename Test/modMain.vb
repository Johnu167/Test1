Imports System.Drawing.Printing

Module modMain
    Public cn As clsConnection
    Public STR_CONNECT As String
    Public G_CrLf As String = ControlChars.NewLine
    ' Public G_SMTP_Server As String = "mail.acig.com" ' "10.2.0.6"
    Public g_User As String

    Public G_Is_Commited As Boolean = False
    Public G_Current_Action As NAVIG_MODE

    'this global variable needs only when policy where copyid to a new quote. 
    'It will put quote in edit mode and let overwrite all fields.
    Public G_Is_Policy_Form_Let_Edit As Boolean = False
    Public G_Is_Shell_Only As Boolean = False
    Public G_Is_Power_User As Boolean = False

    Public G_SaveAttachmentPath As String
    Public G_SaveFormAttachmentPath As String
    Public G_SaveEndorsAttachmentPath As String
    Public G_SavePolicyAttachmentPath As String
    Public G_SaveBillingStatementPath As String
    Public G_SavePDFHistPath As String
    Public G_SaveFormPath As String

    ' Public G_Endors_Approve_Page As String
    Public REPORT_PATH As String = "P:\Policies\Reports\"
    Public G_Core_EndorsPath As String = "P:\Policies\Forms\Library\85\20389UN.docx"
    Public G_CCIP_EndorsPath As String = "P:\Policies\Forms\Library\86\90641UN np.docx"
    Public G_BillingStatementPath As String = "P:\Policies\Forms\Library\115\Billing_Statement.docx"

    Public N_APPLICATION_CODE As Int16 = 3
    Public g_Feedback_Attachment_Path As String = "P:\ACIG_Settings\Feedback_Attachments\" & N_APPLICATION_CODE & "\"

    Public G_ColorDefault As Color = Color.FromKnownColor(KnownColor.Window)
    Public G_ColorReadOnly As Color = Color.FromKnownColor(KnownColor.Control)
    Public G_CollorReq As Color = Color.Yellow
    Public B_IS_ADMIN As Boolean = False
    Public S_SERVER As String = ""

    Public Function Is_Allowed_Modify(Optional ByVal iIgnore_Mode As NAVIG_MODE = NAVIG_MODE.APP_START) As Boolean
        Is_Allowed_Modify = False

        If G_Is_Commited = True Then
            MessageBox.Show("Current Policy in 'Commited Status' and can not be modified.", "Liability System", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Function
        End If

        If Not G_Current_Action = iIgnore_Mode Then
            Select Case G_Current_Action
                Case NAVIG_MODE.FINAL_AUDIT, NAVIG_MODE.INTERIM_AUDIT
                    MessageBox.Show("Current Policy in 'Audit Mode' and can not be modified.", "Liability System", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Exit Function
                    'Case NAVIG_MODE.CANCEL_FLAT
                    '    MessageBox.Show("Current Policy in 'Flat Mode' and can not be modified.", "Liability System", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    '    Exit Function
            End Select
        End If

        Is_Allowed_Modify = True
    End Function

    Public Sub HandleException(ByVal sModule As String, ByVal e As Exception)
        Dim sMsg As String
        '"Method " & e.TargetSite.Name & ControlChars.NewLine & ControlChars.NewLine & _
        sMsg = "Exception: " & e.Message & ControlChars.NewLine & ControlChars.NewLine &
                "Module: " & sModule & ControlChars.NewLine &
                "Please notify Alex Kuznetsov(Ext 453) about this issue." & ControlChars.NewLine &
                "Please provide information shown in this dialog box" & ControlChars.NewLine &
                "as well as an explanation of what you where doing" & ControlChars.NewLine &
                "when this error occurred." & ControlChars.NewLine & ControlChars.NewLine &
                "<<<<<<<<<    Technical Information    >>>>>>>>>>" & ControlChars.NewLine &
                "Method " & e.StackTrace.ToString & ControlChars.NewLine &
                "<<<<<<<<<  End Technical Information  >>>>>>>>>>"
        MessageBox.Show(sMsg, " Lability Policy System  Unexpected Exception!", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

    Public Function GetMode(ByVal iMode As FORM_MODE) As String
        Select Case iMode
            Case FORM_MODE.MODE_ADD
                Return "Add"
            Case FORM_MODE.MODE_EDIT
                Return "Edit"
            Case FORM_MODE.MODE_NOTHING
                Return "Nothing"
            Case FORM_MODE.MODE_VIEW
                Return "View"
        End Select
    End Function

    Public Enum NAVIG_MODE As Byte
        APP_START = 0
        FINAL_AUDIT = 1
        ISSUED = 2
        QUOTE = 3
        CANCEL_FLAT = 4
        COPY_QUOTE = 5
        ENDORSED = 6
        REINSTATED = 7
        RENEWAL = 8
        CANCEL = 9
        INTERIM_AUDIT = 10
        AUDIT_CORRECTION = 11
        REVERSAL_AUDIT = 12
        REVERSAL_ENDOSEMENT = 13
    End Enum

    Public Enum POLICY_TYPES As Byte
        MADE_UP_CCIP_ONLY = 0
        RETROSPECTIVE = 1
        DEDUCTIBLE = 2
        OCP = 3
        RRP = 4
        HPC = 5
        OLT = 6
        EO = 7
        PL = 8
        Builders_Risk = 9
        Surety_Default_Financial_Guarantee = 10
        Subguard_Funded = 11
        Funded_Selfz_Insured = 12
        Zurich_Excess = 13
        Professional_Pollution_Funded = 18
        DF_Supplier_Default_Funded_Subguard = 31
        Funded_Multiple_Lines = 34
        Directors_Officers = 35
        FCL = 40
    End Enum

    Public Enum FORM_MODE As Byte
        MODE_VIEW = 0
        MODE_ADD = 1
        MODE_EDIT = 2
        MODE_NOTHING = 3
    End Enum

    Public Enum _Colors
        Req = 1
        Read = 2
    End Enum

    Public Enum CNV_DataType As Byte
        cnv_Number = 0
        cnv_String = 1
        cnv_Null = 2
    End Enum

    Public Enum Format_Types As Byte
        Digits_0 = 0
        Digits_1 = 1
        Digits_2 = 2
        Digits_3 = 3
        Digits_4 = 4
        Digits_5 = 5
        Date_ = 6
    End Enum

    Public Function CNV(ByRef objData As Object, ByVal RetType As CNV_DataType) As Object
        Try
            Select Case RetType
                Case CNV_DataType.cnv_Number '0
                    'if null passed then return 0
                    If objData Is Nothing Then Return 0
                    If objData Is System.DBNull.Value Then Return 0

                    If CType(objData, String).Length = 0 Then
                        Return 0
                    Else
                        If IsNumeric(objData) Then
                            Return objData.ToString.Replace(",", "")
                        Else
                            Return 0
                        End If
                    End If
                Case CNV_DataType.cnv_String '1
                    If objData Is Nothing Then Return DBNull.Value

                    If CType(objData, String).Length = 0 Then
                        Return DBNull.Value
                    Else
                        Return objData
                    End If
                Case CNV_DataType.cnv_Null '2
                    If objData Is Nothing Then Return -12345678
                    If objData Is System.DBNull.Value Then Return -12345678

                    If CType(objData, String).Length = 0 Then
                        Return 0
                    Else
                        If IsNumeric(objData) Then
                            Return objData
                        Else
                            Return 0
                        End If
                    End If
            End Select
        Catch ex As Exception
            HandleException("CNV", ex)
        End Try
    End Function

    Public Function FormatNum(ByVal sData As String, Optional ByVal How_Format As Format_Types = Format_Types.Digits_0) As String
        FormatNum = ""
        If sData = "0.00" Then Return FormatNum
        If sData.Length = 0 Then Return FormatNum
        '', , TriState.False no comas after 000
        Select Case How_Format
            Case Format_Types.Digits_0
                Return FormatNumber(sData, 0)
            Case Format_Types.Digits_1
                Return FormatNumber(sData, 1, TriState.False, , TriState.False)
            Case Format_Types.Digits_2
                Return FormatNumber(sData, 2, TriState.False, , TriState.True)
            Case Format_Types.Digits_3
                Return FormatNumber(sData, 3, TriState.False, , TriState.False)
            Case Format_Types.Digits_4
                Return FormatNumber(sData, 4, )
            Case Format_Types.Digits_5
                Return FormatNumber(sData, 5)
        End Select
    End Function

    Public Function cnvDate(ByVal sData As Object) As String
        cnvDate = ""
        Try
            If sData Is DBNull.Value Then Return ""

            If Date.TryParse(sData, Date.Today) Then
                Return Convert.ToDateTime(sData).ToShortDateString
            Else
                Return ""
            End If
        Catch ex As Exception
            HandleException("CNV", ex)
        End Try
    End Function

    Public Function Ticks(ByRef objStr As String) As Object
        Return "'" & objStr.Trim.Replace("'", "''") & "'"
    End Function

    Public Function NullCnv(ByVal Data As Object) As String
        Try
            If Data Is DBNull.Value Then
                'If Data = "NULL" Then
                Return String.Empty
            Else
                Return CType(Data, String)
            End If

        Catch ex As Exception
            HandleException("modMain", ex)
        End Try

    End Function

#Region "Print form"
    Private Declare Auto Function BitBlt Lib "gdi32.dll" (ByVal hdcDest As IntPtr, ByVal nXDest As Integer, ByVal nYDest As Integer, ByVal nWidth As Integer, ByVal nHeight As Integer, ByVal hdcSrc As IntPtr, ByVal nXSrc As Integer, ByVal nYSrc As Integer, ByVal dwRop As System.Int32) As Boolean
    Private Const SRCCOPY As Integer = &HCC0020
    Private Declare Auto Function GetWindowDC Lib "user32" Alias "GetWindowDC" (ByVal hwnd As System.IntPtr) As System.IntPtr

    ' Return an image of the form, with or without
    ' decoration (borders, title bar, etc).
    Public Function GetFormImage(ByVal frm As Form, Optional ByVal with_decoration As Boolean = True) As Bitmap
        ' Get this form's Graphics object.
        Dim me_gr As Graphics = frm.CreateGraphics
        Try
            ' See how big to make the result bitmap.
            Dim wid, hgt As Integer
            If with_decoration Then
                wid = frm.Width
                hgt = frm.Height
            Else
                wid = frm.ClientSize.Width
                hgt = frm.ClientSize.Height
            End If

            ' Make a Bitmap to hold the image.
            Dim bm As New Bitmap(wid, hgt, me_gr)
            Dim bm_gr As Graphics = me_gr.FromImage(bm)
            Dim bm_hdc As IntPtr = bm_gr.GetHdc

            ' Get the form's hDC. We must do this after 
            ' creating the new Bitmap, which uses me_gr.
            Dim me_hdc As IntPtr
            If with_decoration Then
                me_hdc = GetWindowDC(frm.Handle)
            Else
                me_hdc = me_gr.GetHdc
            End If

            ' BitBlt the form's image onto the Bitmap.
            BitBlt(bm_hdc, 0, 0, wid, hgt,
                me_hdc, 0, 0, SRCCOPY)

            ' Clean up.
            bm_gr.ReleaseHdc(bm_hdc)
            If Not with_decoration Then
                me_gr.ReleaseHdc(me_hdc)
            End If
            '[[[[[[[[[[[[[[[[[[[[[
            Dim ms As New IO.MemoryStream
            bm.Save(ms, Imaging.ImageFormat.Jpeg)
            '''MsgBox((ms.Length \ 1024).ToString() & "Kb ")
            bm = Image.FromStream(ms)
            ms.Close()
            ']]]]]]]]]]]]]]]]]]]]]]]]
            ' Return the result.
            Return bm
        Catch ex As Exception
            HandleException("ImageNotExists", ex)
        End Try
    End Function


    ' Variables used to print.
    Private m_PrintBitmap As Bitmap
    Private WithEvents m_PrintDocument As PrintDocument

    ' Print the form's image.
    Public Sub PrintForm(ByVal frm As Form, Optional ByVal with_decoration As Boolean = True)
        ' Copy the form's image into a bitmap.
        m_PrintBitmap = GetFormImage(frm, with_decoration)

        ' Make a PrintDocument and print.
        m_PrintDocument = New PrintDocument
        m_PrintDocument.DefaultPageSettings.Landscape = True
        m_PrintDocument.Print()
    End Sub

    ' Print the form image.
    Private Sub m_PrintDocument_PrintPage(ByVal sender As Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles m_PrintDocument.PrintPage
        ' Draw the image centered.
        Dim x As Integer = e.MarginBounds.X +
            (e.MarginBounds.Width - m_PrintBitmap.Width) \ 2
        Dim y As Integer = e.MarginBounds.Y +
            (e.MarginBounds.Height - m_PrintBitmap.Height) \ 2
        'e.Graphics.DrawImage(m_PrintBitmap, x, y)
        e.Graphics.DrawImage(m_PrintBitmap, 0, 0, 1050, 800)

        ' There's only one page.
        e.HasMorePages = False
    End Sub
#End Region


#Region " for combo like grid "
    Public Sub SetComboGrid(ByVal combo As Infragistics.Win.UltraWinGrid.UltraCombo, ByVal sFieldName As String, ByVal iValueToFind As Integer)
        If iValueToFind = 0 Then
            combo.Text = String.Empty
            Exit Sub
        End If

        Dim gridRow As Infragistics.Win.UltraWinGrid.UltraGridRow
        Try
            For Each gridRow In combo.Rows
                If gridRow.Cells(sFieldName).Value = iValueToFind Then
                    combo.ActiveRow = gridRow
                    Exit Sub
                End If
            Next
        Catch ex As Exception
            HandleException("SetComboGrid", ex)
        End Try
    End Sub

    Public Function CboSelVal(ByVal cbo As Infragistics.Win.UltraWinGrid.UltraCombo, ByVal sKeyField As String) As Integer
        If cbo.ActiveRow Is Nothing Then
            Return 0
        Else
            Return cbo.ActiveRow.Cells(sKeyField).Value
        End If
    End Function
#End Region

#Region "Security"
    Public Function Is_Pass_Security(ByVal sForm As String) As Boolean

        Is_Pass_Security = False

        Try
            If B_IS_ADMIN Then Return True

            Dim strSQL As String = ""
            strSQL = "Select a.User_Type,c.Form_code,d.Form_Name from tblSecurity  a " &
                " Inner join dbACIG.dbo.tblEmployees b on a.Employee_ID=b.EmployeeNumber " &
                " Inner join tblSecurity_Details c on a.Employee_ID=c.Employee_ID " &
                " Inner join tblScreens d on c.Form_Code=d.Form_Code " &
                " Where UserName= system_user and form_Name='" & sForm & "'"

            Using dr As System.Data.SqlClient.SqlDataReader = cn.SelectWithReader(strSQL)
                If Not dr.HasRows Then
                    'If sValidate = "Admin" Then
                    '    MessageBox.Show("You do not have rights to access Administration.", "Security", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    'Else 'Processor
                    MessageBox.Show("You do not have rights to complete a transaction." & vbCrLf & "Please see the ""system administrator(s)"" (not IT) to activate your permissions.", "Security", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    'End If
                    Exit Function
                Else
                    dr.Read()
                    'If sValidate = "Admin" Then
                    '    If dr.Item("User_Type") = 1 Then
                    '        Is_Pass_Security = True
                    '    Else
                    '        MessageBox.Show("You do not have rights to access Administration.", "Security", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    '    End If
                    'Else 'Processor
                    If dr.Item("User_Type") = 1 Or dr.Item("User_Type") = 2 Then
                        Is_Pass_Security = True
                    Else
                        MessageBox.Show("You do not have rights to complete a transaction." & vbCrLf & "Please see the ""system administrator(s)"" (not IT) to activate your permissions.", "Security", MessageBoxButtons.OK, MessageBoxIcon.Stop)
                    End If
                End If
                'End If
            End Using

        Catch ex As Exception
            HandleException("modMain", ex)
            Is_Pass_Security = False
        End Try
    End Function

    Public Function Is_Admin_User() As Boolean
        Try
            Is_Admin_User = False
            Dim strSQL As String = ""
            strSQL = "Select a.User_Type from tblSecurity  a " &
                " Inner join dbACIG.dbo.tblEmployees b on a.Employee_ID=b.EmployeeNumber " &
                " Where UserName= system_user and a.User_Type=1"

            If cn.ExecScalarInt(strSQL) > 0 Then
                Return True
            End If

        Catch ex As Exception
            HandleException("modMain", ex)
            Return False
        End Try
    End Function

    Public Function IsFileInUse(ByVal sFile As String) As Boolean
        If System.IO.File.Exists(sFile) Then
            Try
                Dim F As Short = FreeFile()
                FileOpen(F, sFile, OpenMode.Binary, OpenAccess.ReadWrite, OpenShare.LockReadWrite)
                FileClose(F)
            Catch
                Return True
            End Try
        End If
    End Function
#End Region
End Module




