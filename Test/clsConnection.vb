Option Explicit On
Imports System.Data.SqlClient

Public Class clsConnection

    Private con As SqlClient.SqlConnection

    Public Function FillDataView(ByVal sSQL As String) As System.Data.DataView

        Dim dbComm As New SqlCommand(sSQL)
        Dim da As New SqlDataAdapter(dbComm)
        Dim DS As New DataSet

        If IsConnect() Then
            Try
                da.SelectCommand.Connection = con
                da.Fill(DS)
                Return DS.Tables(0).DefaultView

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "FillDataView", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                dbComm = Nothing
                da = Nothing
                DS = Nothing
                CloseConnection()
            End Try
        End If
    End Function


    Public Function FillDataTable(ByVal sSQL As String) As System.Data.DataTable

        Dim dbComm As New SqlCommand(sSQL)
        Dim da As New SqlDataAdapter(dbComm)
        Dim DS As New DataSet

        If IsConnect() Then
            Try
                da.SelectCommand.Connection = con
                da.Fill(DS)
                Return DS.Tables(0)

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "FillDataTable", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                dbComm = Nothing
                da = Nothing
                DS = Nothing
                CloseConnection()
            End Try
        End If
    End Function

    Public Function FillDataSet(ByVal sSQL As String) As System.Data.DataSet

        Dim dbComm As New SqlCommand(sSQL)
        Dim da As New SqlDataAdapter(dbComm)
        Dim DS As New DataSet

        If IsConnect() Then
            Try
                da.SelectCommand.Connection = con
                da.Fill(DS)
                Return DS

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "FillDataSet", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                dbComm = Nothing
                da = Nothing
                DS = Nothing
                CloseConnection()
            End Try
        End If
    End Function

    Public Function ChangePolicy(ByVal Policy_ID As Integer,
                                ByVal Policy_Number As String,
                                ByVal Companion_Policy As String,
                                ByVal Prior_Policy As String,
                                ByVal Quote_Number As String,
                                ByVal Insured_Code As Integer,
                                ByVal LOB_Code As Integer,
                                ByVal Program_Type_Code As Integer,
                                ByVal Policy_Type_Code As Integer,
                                ByVal Rate_Mode_Code As Integer,
                                ByVal Project_Type_Code As Integer,
                                ByVal Form_Type_Code As Integer,
                                ByVal Eff_Date As String,
                                ByVal Exp_Date As String,
                                ByVal Policy_Year As Integer,
                                ByVal Audit_Frequency_Code As Integer,
                                ByVal Desc_Of_Operations As String,
                                ByVal Carrier_Code As Integer,
                                ByVal Gen_Agg_Limit As Integer,
                                ByVal Comp_Ops_Limit As Integer,
                                ByVal PA_Injury_Limit As Integer,
                                ByVal Occ_Limit As Integer,
                                ByVal Fire_Limit As Integer,
                                ByVal Med_Exp_Limit As Integer,
                                ByVal Condo_Loss_Limit As Integer,
                                ByVal Condo_ALAE_Limit As String,
                                ByVal Condo_ALAE_Type_Code As Int16,
                                ByVal Emp_Liab_Agg_Limit As Integer,
                                ByVal Emp_Liab_Each_Limit As Integer,
                                ByVal Retro_Date As String,
                                ByVal SG_Each_Acc_Limit As Integer,
                                ByVal SG_Agg_Limit As Integer,
                                ByVal SG_Each_Emp_Limit As Integer,
                                ByVal Ded_Liab_Limit As Integer,
                                ByVal Ded_BI_PD_CSL As Integer,
                                ByVal IFI_Loss_Limit As Integer,
                                ByVal IFI_ALAE_Limit As String,
                                ByVal IFI_ALAE_Type_Code As Int16,
                                ByVal Merger_Acqu_Loss_Limit As Integer,
                                ByVal Merger_Acqu_ALAE_Limit As String,
                                ByVal Merger_Acqu_ALAE_Type_Code As Int16,
                                ByVal Is_Mobile_Equip As Int16,
                                ByVal Is_No_Retro_Date As Int16,
                                ByVal Is_Shell_Only As Int16,
                                ByVal Is_Specimen As Int16,
                                ByVal Is_Rolling As Int16,
                                ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblPolicies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblPolicies"
                End If

                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Policy_Number", SqlDbType.VarChar).Value = Policy_Number
                cmdUpdate.Parameters.Add("@Companion_Policy", SqlDbType.VarChar).Value = CNV(Companion_Policy, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Prior_Policy", SqlDbType.VarChar).Value = CNV(Prior_Policy, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Quote_Number", SqlDbType.VarChar).Value = CNV(Quote_Number, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Insured_Code", SqlDbType.Int).Value = Insured_Code
                cmdUpdate.Parameters.Add("@LOB_Code", SqlDbType.Int).Value = LOB_Code
                cmdUpdate.Parameters.Add("@Program_Type_Code", SqlDbType.Int).Value = Program_Type_Code
                cmdUpdate.Parameters.Add("@Policy_Type_Code", SqlDbType.Int).Value = Policy_Type_Code
                cmdUpdate.Parameters.Add("@Rate_Mode_Code", SqlDbType.Int).Value = Rate_Mode_Code
                cmdUpdate.Parameters.Add("@Project_Type_Code", SqlDbType.Int).Value = Project_Type_Code
                cmdUpdate.Parameters.Add("@Form_Type_Code", SqlDbType.Int).Value = Form_Type_Code
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = CNV(Eff_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.VarChar).Value = CNV(Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Policy_Year", SqlDbType.Int).Value = Policy_Year
                cmdUpdate.Parameters.Add("@Audit_Frequency_Code", SqlDbType.Int).Value = Audit_Frequency_Code
                cmdUpdate.Parameters.Add("@Desc_Of_Operations", SqlDbType.VarChar).Value = CNV(Desc_Of_Operations, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Carrier_Code", SqlDbType.Int).Value = Carrier_Code
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = CNV(Note, modMain.CNV_DataType.cnv_String)

                'tab 2
                cmdUpdate.Parameters.Add("@Gen_Agg_Limit", SqlDbType.Int).Value = Gen_Agg_Limit
                cmdUpdate.Parameters.Add("@Comp_Ops_Limit", SqlDbType.Int).Value = Comp_Ops_Limit
                cmdUpdate.Parameters.Add("@PA_Injury_Limit", SqlDbType.Int).Value = PA_Injury_Limit
                cmdUpdate.Parameters.Add("@Occ_Limit", SqlDbType.Int).Value = Occ_Limit
                cmdUpdate.Parameters.Add("@Fire_Limit", SqlDbType.Int).Value = Fire_Limit
                cmdUpdate.Parameters.Add("@Med_Exp_Limit", SqlDbType.Int).Value = Med_Exp_Limit
                cmdUpdate.Parameters.Add("@Condo_Loss_Limit", SqlDbType.Int).Value = Condo_Loss_Limit
                cmdUpdate.Parameters.Add("@Condo_ALAE_Limit", SqlDbType.Int).Value = CNV(Condo_ALAE_Limit, modMain.CNV_DataType.cnv_Number) ' Condo_ALAE_Limit
                cmdUpdate.Parameters.Add("@Condo_ALAE_Type_Code", SqlDbType.TinyInt).Value = Condo_ALAE_Type_Code
                cmdUpdate.Parameters.Add("@Emp_Liab_Agg_Limit", SqlDbType.Int).Value = Emp_Liab_Agg_Limit
                cmdUpdate.Parameters.Add("@Emp_Liab_Each_Limit", SqlDbType.Int).Value = Emp_Liab_Each_Limit
                cmdUpdate.Parameters.Add("@Retro_Date", SqlDbType.SmallDateTime).Value = CNV(Retro_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@SG_Each_Acc_Limit", SqlDbType.Int).Value = SG_Each_Acc_Limit
                cmdUpdate.Parameters.Add("@SG_Agg_Limit", SqlDbType.Int).Value = SG_Agg_Limit
                cmdUpdate.Parameters.Add("@SG_Each_Emp_Limit", SqlDbType.Int).Value = SG_Each_Emp_Limit
                cmdUpdate.Parameters.Add("@Ded_Liab_Limit", SqlDbType.Int).Value = Ded_Liab_Limit
                cmdUpdate.Parameters.Add("@Ded_BI_PD_CSL", SqlDbType.Int).Value = Ded_BI_PD_CSL
                cmdUpdate.Parameters.Add("@IFI_Loss_Limit", SqlDbType.Int).Value = IFI_Loss_Limit
                cmdUpdate.Parameters.Add("@IFI_ALAE_Limit", SqlDbType.Int).Value = CNV(IFI_ALAE_Limit, modMain.CNV_DataType.cnv_Number)
                cmdUpdate.Parameters.Add("@IFI_ALAE_Type_Code", SqlDbType.TinyInt).Value = IFI_ALAE_Type_Code

                cmdUpdate.Parameters.Add("@Merger_Acqu_Loss_Limit", SqlDbType.Int).Value = Merger_Acqu_Loss_Limit
                cmdUpdate.Parameters.Add("@Merger_Acqu_ALAE_Limit", SqlDbType.Int).Value = CNV(Merger_Acqu_ALAE_Limit, modMain.CNV_DataType.cnv_Number)
                cmdUpdate.Parameters.Add("@Merger_Acqu_ALAE_Type_Code", SqlDbType.TinyInt).Value = Merger_Acqu_ALAE_Type_Code

                cmdUpdate.Parameters.Add("@Is_Mobile_Equip", SqlDbType.Int).Value = Is_Mobile_Equip * -1
                cmdUpdate.Parameters.Add("@Is_No_Retro_Date", SqlDbType.Int).Value = Is_No_Retro_Date * -1
                cmdUpdate.Parameters.Add("@Is_Shell_Only", SqlDbType.Int).Value = Is_Shell_Only * -1
                cmdUpdate.Parameters.Add("@Is_Specimen", SqlDbType.Int).Value = Is_Specimen * -1
                cmdUpdate.Parameters.Add("@Is_Rolling", SqlDbType.Int).Value = Is_Rolling * -1

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeAccount", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                HandleException("connection class", ex)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function
    Public Function ChangeOCP_RRP_Policy(ByVal Policy_ID As Integer,
                                ByVal Policy_Number As String,
                                ByVal Companion_Policy As String,
                                ByVal Prior_Policy As String,
                                ByVal Quote_Number As String,
                                ByVal Insured_Code As Integer,
                                ByVal LOB_Code As Integer,
                                ByVal Program_Type_Code As Integer,
                                ByVal Policy_Type_Code As Integer,
                                ByVal Rate_Mode_Code As Integer,
                                ByVal Project_Type_Code As Integer,
                                ByVal Form_Type_Code As Integer,
                                ByVal Eff_Date As String,
                                ByVal Exp_Date As String,
                                ByVal Policy_Year As Integer,
                                ByVal Audit_Frequency_Code As Integer,
                                ByVal Desc_Of_Operations As String,
                                ByVal Carrier_Code As Integer,
                                ByVal SG_Each_Acc_Limit As Integer,
                                ByVal SG_Agg_Limit As Integer,
                                ByVal SG_Each_Emp_Limit As Integer,
                                ByVal Business_Type As String,
                                ByVal Form_Of_Business As String,
                                ByVal Retro_Date As String,
                                ByVal Sunset_Date As String,
                                ByVal Operation_Description As String,
                                ByVal Location As String,
                                ByVal Reinsur_Occurrence_Limit As String,
                                ByVal Reinsur_Aggregate_Limit As String,
                                ByVal Aggregate_Limit As Integer,
                                ByVal Hazard_Aggregate_Limit As Integer,
                                ByVal PA_Injury_Limit As Integer,
                                ByVal Fire_Limit As Integer,
                                ByVal Med_Exp_Limit As Integer,
                                ByVal Each_Claim_Limit As Integer,
                                ByVal Ded_Aggregate As Integer,
                                ByVal Ded_Each_Claim As Integer,
                                ByVal Occurrence_Limit As Integer,
                                ByVal Completed_Operations_Limit As Integer,
                                ByVal EO_Completed_Operations_Limit As Integer,
                                ByVal EO_Occurrence_Limit As Integer,
                                ByVal Years As Int16,
                                ByVal Variable_Rate As Decimal,
                                ByVal Is_Shell_Only As Int16,
                                ByVal Is_Specimen As Int16,
                                ByVal Is_Rolling As Int16,
                                ByVal Supplier_Type_Code As Int16,
                                ByVal Note As String,
                                ByVal Condo_Loss_Limit As String,
                                ByVal Condo_ALAE_Limit As String,
                                ByVal Condo_ALAE_Type_Code As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblOther_Policies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblOther_Policies"
                End If
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Policy_Number", SqlDbType.VarChar).Value = Policy_Number
                cmdUpdate.Parameters.Add("@Companion_Policy", SqlDbType.VarChar).Value = CNV(Companion_Policy, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Prior_Policy", SqlDbType.VarChar).Value = CNV(Prior_Policy, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Quote_Number", SqlDbType.VarChar).Value = CNV(Quote_Number, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Insured_Code", SqlDbType.Int).Value = Insured_Code
                cmdUpdate.Parameters.Add("@LOB_Code", SqlDbType.Int).Value = LOB_Code
                cmdUpdate.Parameters.Add("@Program_Type_Code", SqlDbType.Int).Value = Program_Type_Code
                cmdUpdate.Parameters.Add("@Policy_Type_Code", SqlDbType.Int).Value = Policy_Type_Code
                cmdUpdate.Parameters.Add("@Rate_Mode_Code", SqlDbType.Int).Value = Rate_Mode_Code
                cmdUpdate.Parameters.Add("@Project_Type_Code", SqlDbType.Int).Value = Project_Type_Code
                cmdUpdate.Parameters.Add("@Form_Type_Code", SqlDbType.Int).Value = Form_Type_Code
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = CNV(Eff_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.VarChar).Value = CNV(Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Policy_Year", SqlDbType.Int).Value = Policy_Year
                cmdUpdate.Parameters.Add("@Audit_Frequency_Code", SqlDbType.Int).Value = Audit_Frequency_Code
                cmdUpdate.Parameters.Add("@Desc_Of_Operations", SqlDbType.VarChar).Value = CNV(Desc_Of_Operations, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Carrier_Code", SqlDbType.Int).Value = Carrier_Code
                cmdUpdate.Parameters.Add("@SG_Each_Acc_Limit", SqlDbType.Int).Value = SG_Each_Acc_Limit
                cmdUpdate.Parameters.Add("@SG_Agg_Limit", SqlDbType.Int).Value = SG_Agg_Limit
                cmdUpdate.Parameters.Add("@SG_Each_Emp_Limit", SqlDbType.Int).Value = SG_Each_Emp_Limit
                cmdUpdate.Parameters.Add("@Is_Shell_Only", SqlDbType.Int).Value = Is_Shell_Only * -1
                cmdUpdate.Parameters.Add("@Is_Specimen", SqlDbType.Int).Value = Is_Specimen * -1
                cmdUpdate.Parameters.Add("@Is_Rolling", SqlDbType.Int).Value = Is_Rolling * -1
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = CNV(Note, modMain.CNV_DataType.cnv_String)
                'tab 2
                cmdUpdate.Parameters.Add("@Business_Type", SqlDbType.VarChar).Value = CNV(Business_Type, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Form_Of_Business", SqlDbType.VarChar).Value = CNV(Form_Of_Business, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Variable_Rate", SqlDbType.Decimal).Value = Variable_Rate
                cmdUpdate.Parameters.Add("@Retro_Date", SqlDbType.VarChar).Value = CNV(Retro_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Sunset_Date", SqlDbType.VarChar).Value = CNV(Sunset_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Operation_Description", SqlDbType.VarChar).Value = CNV(Operation_Description, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Location", SqlDbType.VarChar).Value = CNV(Location, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Reinsur_Occurrence_Limit", SqlDbType.Int).Value = CNV(Reinsur_Occurrence_Limit, modMain.CNV_DataType.cnv_Number)
                cmdUpdate.Parameters.Add("@Reinsur_Aggregate_Limit", SqlDbType.Int).Value = CNV(Reinsur_Aggregate_Limit, modMain.CNV_DataType.cnv_Number) ' 
                cmdUpdate.Parameters.Add("@Aggregate_Limit", SqlDbType.Int).Value = Aggregate_Limit
                cmdUpdate.Parameters.Add("@Hazard_Aggregate_Limit", SqlDbType.Int).Value = Hazard_Aggregate_Limit
                cmdUpdate.Parameters.Add("@PA_Injury_Limit", SqlDbType.Int).Value = PA_Injury_Limit
                cmdUpdate.Parameters.Add("@Fire_Limit", SqlDbType.Int).Value = Fire_Limit
                cmdUpdate.Parameters.Add("@Med_Exp_Limit", SqlDbType.Int).Value = Med_Exp_Limit
                cmdUpdate.Parameters.Add("@Each_Claim_Limit", SqlDbType.Int).Value = Each_Claim_Limit
                cmdUpdate.Parameters.Add("@Ded_Aggregate", SqlDbType.Int).Value = Ded_Aggregate
                cmdUpdate.Parameters.Add("@Ded_Each_Claim", SqlDbType.Int).Value = Ded_Each_Claim
                cmdUpdate.Parameters.Add("@Occurrence_Limit", SqlDbType.Int).Value = Occurrence_Limit
                cmdUpdate.Parameters.Add("@Completed_Operations_Limit", SqlDbType.Int).Value = Completed_Operations_Limit
                cmdUpdate.Parameters.Add("@EO_Completed_Operations_Limit", SqlDbType.Int).Value = EO_Completed_Operations_Limit
                cmdUpdate.Parameters.Add("@EO_Occurrence_Limit", SqlDbType.Int).Value = EO_Occurrence_Limit
                cmdUpdate.Parameters.Add("@Years", SqlDbType.TinyInt).Value = Years
                cmdUpdate.Parameters.Add("@Supplier_Type_Code", SqlDbType.TinyInt).Value = Supplier_Type_Code

                cmdUpdate.Parameters.Add("@Condo_Loss_Limit", SqlDbType.Int).Value = CNV(Condo_Loss_Limit, modMain.CNV_DataType.cnv_Number)
                cmdUpdate.Parameters.Add("@Condo_ALAE_Limit", SqlDbType.Int).Value = CNV(Condo_ALAE_Limit, modMain.CNV_DataType.cnv_Number)
                cmdUpdate.Parameters.Add("@Condo_ALAE_Type_Code", SqlDbType.TinyInt).Value = CNV(Condo_ALAE_Type_Code, modMain.CNV_DataType.cnv_Number)

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeOtherAccount", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                HandleException("connection class", ex)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function


    Public Function Change_Policy_SD(ByVal Policy_ID As Integer,
                                ByVal Policy_Number As String,
                                ByVal Companion_Policy As String,
                                ByVal Prior_Policy As String,
                                ByVal Quote_Number As String,
                                ByVal Insured_Code As Integer,
                                ByVal LOB_Code As Integer,
                                ByVal Program_Type_Code As Integer,
                                ByVal Policy_Type_Code As Integer,
                                ByVal Rate_Mode_Code As Integer,
                                ByVal Project_Type_Code As Integer,
                                ByVal Form_Type_Code As Integer,
                                ByVal Eff_Date As String,
                                ByVal Exp_Date As String,
                                ByVal Policy_Year As Integer,
                                ByVal Audit_Frequency_Code As Integer,
                                ByVal Desc_Of_Operations As String,
                                ByVal Carrier_Code As Integer,
                                ByVal Is_Shell_Only As Int16,
                                ByVal Is_Specimen As Int16,
                                ByVal Each_Loss_Limit As Integer,
                                ByVal Policy_Aggregate_Limit As Integer,
                                ByVal Each_Loss_Deductible As Integer,
                                ByVal All_Losses_Deductible As Integer,
                                ByVal Payment_Options_Code As Int16,
                                ByVal Payment_Type_Code As Int16,
                                ByVal Supplier_Type_Code As Int16,
                                ByVal Variable_Rate As Decimal,
                                ByVal Description As String,
                                ByVal Surplus_Lines_State As String,
                                ByVal Risk_Transfer_Rate As Decimal,
                                ByVal Surplus_Lines_Rate As Decimal,
                                ByVal Rating_Basis_Code As Int16,
                                ByVal Rate_Std_1 As Decimal,
                                ByVal Rate_Var_2 As Decimal,
                                ByVal Rate_Var_3 As Decimal,
                                ByVal Rate_Var_4 As Decimal,
                                ByVal Rate_Var_5 As Decimal,
                                ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblPolicies_SD"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblPolicies_SD"
                End If

                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Policy_Number", SqlDbType.VarChar).Value = Policy_Number
                cmdUpdate.Parameters.Add("@Companion_Policy", SqlDbType.VarChar).Value = CNV(Companion_Policy, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Prior_Policy", SqlDbType.VarChar).Value = CNV(Prior_Policy, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Quote_Number", SqlDbType.VarChar).Value = CNV(Quote_Number, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Insured_Code", SqlDbType.Int).Value = Insured_Code
                cmdUpdate.Parameters.Add("@LOB_Code", SqlDbType.Int).Value = LOB_Code
                cmdUpdate.Parameters.Add("@Program_Type_Code", SqlDbType.Int).Value = Program_Type_Code
                cmdUpdate.Parameters.Add("@Policy_Type_Code", SqlDbType.Int).Value = Policy_Type_Code
                cmdUpdate.Parameters.Add("@Rate_Mode_Code", SqlDbType.Int).Value = Rate_Mode_Code
                cmdUpdate.Parameters.Add("@Project_Type_Code", SqlDbType.Int).Value = Project_Type_Code
                cmdUpdate.Parameters.Add("@Form_Type_Code", SqlDbType.Int).Value = Form_Type_Code
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = CNV(Eff_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.VarChar).Value = CNV(Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Policy_Year", SqlDbType.Int).Value = Policy_Year
                cmdUpdate.Parameters.Add("@Audit_Frequency_Code", SqlDbType.Int).Value = Audit_Frequency_Code
                cmdUpdate.Parameters.Add("@Desc_Of_Operations", SqlDbType.VarChar).Value = CNV(Desc_Of_Operations, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Carrier_Code", SqlDbType.Int).Value = Carrier_Code
                cmdUpdate.Parameters.Add("@Is_Shell_Only", SqlDbType.Int).Value = Is_Shell_Only * -1
                cmdUpdate.Parameters.Add("@Is_Specimen", SqlDbType.Int).Value = Is_Specimen * -1
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = CNV(Note, modMain.CNV_DataType.cnv_String)

                'tab 2
                cmdUpdate.Parameters.Add("@Each_Loss_Limit", SqlDbType.Int).Value = Each_Loss_Limit
                cmdUpdate.Parameters.Add("@Policy_Aggregate_Limit", SqlDbType.Int).Value = Policy_Aggregate_Limit
                cmdUpdate.Parameters.Add("@Each_Loss_Deductible", SqlDbType.Int).Value = Each_Loss_Deductible
                cmdUpdate.Parameters.Add("@All_Losses_Deductible", SqlDbType.Int).Value = All_Losses_Deductible
                cmdUpdate.Parameters.Add("@Payment_Options_Code", SqlDbType.TinyInt).Value = Payment_Options_Code
                cmdUpdate.Parameters.Add("@Payment_Type_Code", SqlDbType.TinyInt).Value = Payment_Type_Code
                cmdUpdate.Parameters.Add("@Supplier_Type_Code", SqlDbType.TinyInt).Value = Supplier_Type_Code
                cmdUpdate.Parameters.Add("@Variable_Rate", SqlDbType.Decimal).Value = Variable_Rate
                cmdUpdate.Parameters.Add("@Description", SqlDbType.VarChar).Value = CNV(Description, CNV_DataType.cnv_String)

                'tab3
                cmdUpdate.Parameters.Add("@Surplus_Lines_State", SqlDbType.VarChar).Value = CNV(Surplus_Lines_State, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Risk_Transfer_Rate", SqlDbType.Decimal).Value = Risk_Transfer_Rate
                cmdUpdate.Parameters.Add("@Surplus_Lines_Rate", SqlDbType.Decimal).Value = Surplus_Lines_Rate
                cmdUpdate.Parameters.Add("@Rating_Basis_Code", SqlDbType.TinyInt).Value = Rating_Basis_Code
                cmdUpdate.Parameters.Add("@Rate_Std_1", SqlDbType.Decimal).Value = Rate_Std_1
                cmdUpdate.Parameters.Add("@Rate_Var_2", SqlDbType.Decimal).Value = Rate_Var_2
                cmdUpdate.Parameters.Add("@Rate_Var_3", SqlDbType.Decimal).Value = Rate_Var_3
                cmdUpdate.Parameters.Add("@Rate_Var_4", SqlDbType.Decimal).Value = Rate_Var_4
                cmdUpdate.Parameters.Add("@Rate_Var_5", SqlDbType.Decimal).Value = Rate_Var_5

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Change_Policy_SD", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Catch ex As Exception
                HandleException("connection class", ex)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function


    Public Function ChangePolicy_Address(ByVal Policy_Address_ID As Integer,
                           ByVal Business_Type As String,
                           ByVal Name As String,
                           ByVal Type_Code As Int16,
                           ByVal Policy_ID As Integer,
                           ByVal Street_Address_1 As String,
                           ByVal Street_Address_2 As String,
                           ByVal City As String,
                           ByVal State As String,
                           ByVal Zip As String,
                           ByVal Is_Form_Generated As Int16) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Policy_Address_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblPolicy_Addresses"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblPolicy_Addresses"
                End If

                cmdUpdate.Parameters.Add("@Policy_Address_ID", SqlDbType.Int).Value = Policy_Address_ID
                cmdUpdate.Parameters.Add("@Business_Type", SqlDbType.VarChar).Value = CNV(Business_Type, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Name", SqlDbType.VarChar).Value = Name
                cmdUpdate.Parameters.Add("@Type_Code", SqlDbType.Int).Value = Type_Code
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Street_Address_1", SqlDbType.VarChar).Value = CNV(Street_Address_1, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Street_Address_2", SqlDbType.VarChar).Value = CNV(Street_Address_2, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@City", SqlDbType.VarChar).Value = CNV(City, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@State", SqlDbType.VarChar).Value = CNV(State, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Zip", SqlDbType.VarChar).Value = CNV(Zip, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Is_Form_Generated", SqlDbType.Int).Value = Is_Form_Generated * -1

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangePolicy_Addresses", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeNamed_Insured(ByVal Named_Insured_ID As Integer,
                             ByVal Policy_ID As Integer,
                             ByVal Named_Insured As String,
                             ByVal Named_Insured_Ext As String,
                             ByVal Eff_Date As String,
                             ByVal Is_Primary As Int16,
                             ByVal Is_Foreign_Entity As Int16) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Named_Insured_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblNamed_Insureds"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblNamed_Insureds"
                End If

                cmdUpdate.Parameters.Add("@Named_Insured_ID", SqlDbType.Int).Value = Named_Insured_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Named_Insured", SqlDbType.VarChar).Value = Named_Insured
                cmdUpdate.Parameters.Add("@Named_Insured_Ext", SqlDbType.VarChar).Value = CNV(Named_Insured_Ext, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.SmallDateTime).Value = Eff_Date
                cmdUpdate.Parameters.Add("@Is_Primary", SqlDbType.Int).Value = Is_Primary * -1
                cmdUpdate.Parameters.Add("@Is_Foreign_Entity", SqlDbType.Int).Value = Is_Foreign_Entity * -1

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeAccount", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangePremium_Division(ByVal Premium_Division_ID As Integer,
                                            ByVal Transaction_ID As Integer,
                                            ByVal Premium_Division_Code As Integer,
                                            ByVal Eff_Date As String,
                                            ByVal Exp_Date As String,
                                            ByVal Premium_Type_Code As Integer,
                                            ByVal Rating_Basis_Code As Integer,
                                            ByVal Rate As Decimal,
                                            ByVal Exposure As Integer,
                                            ByVal Calc_Premium As Decimal,
                                            ByVal Minimum_Premium As Integer,
                                            ByVal Reinsurance_Premium As Integer,
                                            ByVal Manual_Adjustment As Decimal,
                                            ByVal Billing_Premium As Decimal,
                                            ByVal Is_Annual_Premium As Int16,
                                            ByVal Is_TBD As Int16) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Premium_Division_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblPremium_Divisions"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblPremium_Divisions"
                End If

                cmdUpdate.Parameters.Add("@Premium_Division_ID", SqlDbType.Int).Value = Premium_Division_ID
                cmdUpdate.Parameters.Add("@Transaction_ID", SqlDbType.Int).Value = Transaction_ID
                cmdUpdate.Parameters.Add("@Premium_Division_Code", SqlDbType.Int).Value = Premium_Division_Code
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = Eff_Date
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.VarChar).Value = Exp_Date
                cmdUpdate.Parameters.Add("@Premium_Type_Code", SqlDbType.Int).Value = Premium_Type_Code
                cmdUpdate.Parameters.Add("@Rating_Basis_Code", SqlDbType.Int).Value = Rating_Basis_Code
                cmdUpdate.Parameters.Add("@Rate", SqlDbType.Decimal).Value = Rate
                cmdUpdate.Parameters.Add("@Exposure", SqlDbType.Int).Value = Exposure
                cmdUpdate.Parameters.Add("@Calc_Premium", SqlDbType.Decimal).Value = Calc_Premium
                cmdUpdate.Parameters.Add("@Minimum_Premium", SqlDbType.Int).Value = Minimum_Premium
                cmdUpdate.Parameters.Add("@Reinsurance_Premium", SqlDbType.Int).Value = Reinsurance_Premium
                cmdUpdate.Parameters.Add("@Manual_Adjustment", SqlDbType.Decimal).Value = Manual_Adjustment
                cmdUpdate.Parameters.Add("@Billing_Premium", SqlDbType.Decimal).Value = Billing_Premium
                cmdUpdate.Parameters.Add("@Is_Annual_Premium", SqlDbType.Int).Value = Is_Annual_Premium * -1
                cmdUpdate.Parameters.Add("@Is_TBD", SqlDbType.Int).Value = Is_TBD * -1

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangePremium_Division", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeForms_Saved(ByVal Forms_Saved_ID As Integer,
                                      ByVal Form_ID As Integer,
                                      ByVal Policy_ID As Integer,
                                      ByVal File_Path As String,
                                      ByVal Print_Order As Integer,
                                      Optional ByVal Form_Info As String = "") As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblForms_Saved"

                cmdUpdate.Parameters.Add("@Forms_Saved_ID", SqlDbType.Int).Value = Forms_Saved_ID
                cmdUpdate.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@File_Path", SqlDbType.VarChar).Value = File_Path
                cmdUpdate.Parameters.Add("@Print_Order", SqlDbType.SmallInt).Value = Print_Order
                cmdUpdate.Parameters.Add("@Form_Info", SqlDbType.VarChar).Value = CNV(Form_Info, CNV_DataType.cnv_String)

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeForms_Saved", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeForms_Saved_Renew(ByVal Form_ID As Integer,
                                            ByVal Policy_ID As Integer,
                                            ByVal File_Path As String,
                                            ByVal Form_Info As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblForms_Saved_Renew"

                cmdUpdate.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@File_Path", SqlDbType.VarChar).Value = File_Path
                cmdUpdate.Parameters.Add("@Form_Info", SqlDbType.VarChar).Value = CNV(Form_Info, CNV_DataType.cnv_String)

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeForms_Saved_Renew", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangePolicy_Note(ByVal Policy_Note_ID As Integer,
                                      ByVal Policy_ID As Integer,
                                      ByVal Transaction_ID As Integer,
                                      ByVal Reason As String,
                                      ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Policy_Note_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblPolicy_Notes"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblPolicy_Notes"
                End If

                cmdUpdate.Parameters.Add("@Policy_Note_ID", SqlDbType.Int).Value = Policy_Note_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Transaction_ID", SqlDbType.Int).Value = Transaction_ID
                cmdUpdate.Parameters.Add("@Reason", SqlDbType.VarChar).Value = Reason
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = Note

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangePolicy_Note", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeEndorsement(ByVal Endorsement_ID As Integer,
                                      ByVal Policy_ID As Integer,
                                      ByVal Endorsement_Request_Code As Int16,
                                      ByVal Note_AM As String,
                                      ByVal Note_Und As String,
                                      ByVal Is_Rush As Int16,
                                      ByVal Is_Non_Cont_Wording As Int16,
                                      ByVal Is_No_Form As Int16,
                                      ByVal Certificate As String,
                                      ByVal Endorsement_Number As String,
                                      ByVal Due_Date As String,
                                      ByVal Eff_Date As String,
                                      ByVal Remove_Date As String
                                      ) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Endorsement_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblEndorsements"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblEndorsements"
                End If

                cmdUpdate.Parameters.Add("@Endorsement_ID", SqlDbType.Int).Value = Endorsement_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Endorsement_Request_Code", SqlDbType.TinyInt).Value = Endorsement_Request_Code
                cmdUpdate.Parameters.Add("@Note_AM", SqlDbType.VarChar).Value = Note_AM
                cmdUpdate.Parameters.Add("@Note_Und", SqlDbType.VarChar).Value = CNV(Note_Und, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Is_Rush", SqlDbType.TinyInt).Value = Is_Rush * -1
                cmdUpdate.Parameters.Add("@Is_Non_Cont_Wording", SqlDbType.TinyInt).Value = Is_Non_Cont_Wording * -1
                cmdUpdate.Parameters.Add("@Is_No_Form", SqlDbType.TinyInt).Value = Is_No_Form * -1
                cmdUpdate.Parameters.Add("@Certificate", SqlDbType.VarChar).Value = CNV(Certificate, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Endorsement_Number", SqlDbType.VarChar).Value = CNV(Endorsement_Number, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Due_Date", SqlDbType.VarChar).Value = CNV(Due_Date, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = CNV(Eff_Date, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Remove_Date", SqlDbType.VarChar).Value = CNV(Remove_Date, CNV_DataType.cnv_String)


                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeEndorsement", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function


    Public Function Export_To_Billing(ByVal Policy_ID As Integer,
                                      ByVal Transaction_ID As Integer,
                                      ByVal Bill_Statement_Save_Path As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Export_To_Billing"

                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Transaction_ID", SqlDbType.Int).Value = Transaction_ID
                cmdUpdate.Parameters.Add("@Bill_Statement_Save_Path", SqlDbType.VarChar).Value = Bill_Statement_Save_Path

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Export_To_Billing", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeForm_Attachment(ByVal Form_ID As Integer,
                                 ByVal File_Dir As String,
                                 ByVal File_Name As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblForm_Attachments"

                cmdUpdate.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID
                cmdUpdate.Parameters.Add("@File_Dir", SqlDbType.VarChar).Value = File_Dir
                cmdUpdate.Parameters.Add("@File_Name", SqlDbType.VarChar).Value = File_Name

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeForm_Attachment", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeEndorsement_Attachment(ByVal Endorsement_ID As Integer,
                                  ByVal File_Dir As String,
                                  ByVal File_Name As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblEndorsement_Attachments"

                cmdUpdate.Parameters.Add("@Endorsement_ID", SqlDbType.Int).Value = Endorsement_ID
                cmdUpdate.Parameters.Add("@File_Dir", SqlDbType.VarChar).Value = File_Dir
                cmdUpdate.Parameters.Add("@File_Name", SqlDbType.VarChar).Value = File_Name

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeEndorsement_Attachment", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangePolicy_Attachments(ByVal Policy_ID As Integer,
                                              ByVal File_Dir As String,
                                              ByVal File_Name As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblPolicy_Attachments"

                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@File_Dir", SqlDbType.VarChar).Value = File_Dir
                cmdUpdate.Parameters.Add("@File_Name", SqlDbType.VarChar).Value = File_Name

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangePolicy_AttachmentsByVal", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeCompanion_Policies(ByVal Companion_Policy_ID As Integer,
                                             ByVal Policy_ID As Integer,
                                             ByVal Companion_Policy_Number As String,
                                             ByVal Carrier_Code As Integer,
                                             ByVal Companion_Eff_Date As String,
                                             ByVal Companion_Exp_Date As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Companion_Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblCompanion_Policies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblCompanion_Policies"
                End If

                cmdUpdate.Parameters.Add("@Companion_Policy_ID", SqlDbType.Int).Value = Companion_Policy_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Companion_Policy_Number", SqlDbType.VarChar).Value = Companion_Policy_Number
                cmdUpdate.Parameters.Add("@Carrier_Code", SqlDbType.TinyInt).Value = Carrier_Code
                cmdUpdate.Parameters.Add("@Companion_Eff_Date", SqlDbType.SmallDateTime).Value = Companion_Eff_Date
                cmdUpdate.Parameters.Add("@Companion_Exp_Date", SqlDbType.SmallDateTime).Value = Companion_Exp_Date

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeCompanion_Policies", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeUnderlying_Policies(ByVal Underlying_Policy_ID As Integer,
                                             ByVal Policy_ID As Integer,
                                             ByVal Underlying_Policy_Number As String,
                                             ByVal Underlying_Carrier_Code As Integer,
                                             ByVal Underlying_Eff_Date As String,
                                             ByVal Underlying_Exp_Date As String,
                                             ByVal Underlying_Project As String,
                                             ByVal Occurrence_Limit As Integer,
                                             ByVal Other_Aggregate_Products_Completed As Integer,
                                             ByVal Operation_Aggregate_Limit As Integer,
                                             ByVal Personal_Advertising_Injury As Integer,
                                             ByVal Employee_Benefit_Agregate As Integer,
                                             ByVal Employee_Benefit_Each_Employee As Integer,
                                             ByVal Stop_Gap_Accident As Integer,
                                             ByVal Stop_Gap_Aggregate As Integer,
                                             ByVal Stop_Gap_Employee As Integer,
                                             ByVal Combined_Single_Limit As Integer,
                                             ByVal EL_Each_Accident As Integer,
                                             ByVal EL_Disease_Aggregate As Integer,
                                             ByVal EL_Accident_Each_Employee As Integer) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Underlying_Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblUnderlying_Policies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblUnderlying_Policies"
                End If

                cmdUpdate.Parameters.Add("@Underlying_Policy_ID", SqlDbType.Int).Value = Underlying_Policy_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Underlying_Policy_Number", SqlDbType.VarChar).Value = Underlying_Policy_Number
                cmdUpdate.Parameters.Add("@Underlying_Carrier_Code", SqlDbType.TinyInt).Value = Underlying_Carrier_Code
                cmdUpdate.Parameters.Add("@Underlying_Eff_Date", SqlDbType.SmallDateTime).Value = Underlying_Eff_Date
                cmdUpdate.Parameters.Add("@Underlying_Exp_Date", SqlDbType.SmallDateTime).Value = Underlying_Exp_Date
                cmdUpdate.Parameters.Add("@Underlying_Project", SqlDbType.VarChar).Value = CNV(Underlying_Project, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Occurrence_Limit", SqlDbType.Int).Value = Occurrence_Limit
                cmdUpdate.Parameters.Add("@Other_Aggregate_Products_Completed", SqlDbType.Int).Value = Other_Aggregate_Products_Completed
                cmdUpdate.Parameters.Add("@Operation_Aggregate_Limit", SqlDbType.Int).Value = Operation_Aggregate_Limit
                cmdUpdate.Parameters.Add("@Personal_Advertising_Injury", SqlDbType.Int).Value = Personal_Advertising_Injury
                cmdUpdate.Parameters.Add("@Employee_Benefit_Agregate", SqlDbType.Int).Value = Employee_Benefit_Agregate
                cmdUpdate.Parameters.Add("@Employee_Benefit_Each_Employee", SqlDbType.Int).Value = Employee_Benefit_Each_Employee
                cmdUpdate.Parameters.Add("@Stop_Gap_Accident", SqlDbType.Int).Value = Stop_Gap_Accident
                cmdUpdate.Parameters.Add("@Stop_Gap_Aggregate", SqlDbType.Int).Value = Stop_Gap_Aggregate
                cmdUpdate.Parameters.Add("@Stop_Gap_Employee", SqlDbType.Int).Value = Stop_Gap_Employee
                cmdUpdate.Parameters.Add("@Combined_Single_Limit", SqlDbType.Int).Value = Combined_Single_Limit
                cmdUpdate.Parameters.Add("@EL_Each_Accident", SqlDbType.Int).Value = EL_Each_Accident
                cmdUpdate.Parameters.Add("@EL_Disease_Aggregate", SqlDbType.Int).Value = EL_Disease_Aggregate
                cmdUpdate.Parameters.Add("@EL_Accident_Each_Employee", SqlDbType.Int).Value = EL_Accident_Each_Employee

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeUnderlying_Policies", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeUnderlying_SD_SD_Policies(ByVal Underlying_SD_Policy_ID As Integer,
                                         ByVal Policy_ID As Integer,
                                         ByVal Underlying_SD_Policy_Number As String,
                                         ByVal Underlying_SD_Carrier_Code As Integer,
                                         ByVal Underlying_SD_Eff_Date As String,
                                         ByVal Underlying_SD_Exp_Date As String,
                                        ByVal Aggregate_Limit As Integer,
                                        ByVal Each_Loss_Limit As Integer,
                                        ByVal Indirect_Sublimit As Integer,
                                        ByVal Deductible As Integer,
                                        ByVal Co_Payment_Percent As Integer,
                                        ByVal Co_Payment_Layer As Integer,
                                        ByVal Variable_Loss_Limit As Integer,
                                        ByVal Retention_Aggregate As Integer) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Underlying_SD_Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblUnderlying_SD_Policies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblUnderlying_SD_Policies"
                End If

                cmdUpdate.Parameters.Add("@Underlying_SD_Policy_ID", SqlDbType.Int).Value = Underlying_SD_Policy_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Underlying_SD_Policy_Number", SqlDbType.VarChar).Value = Underlying_SD_Policy_Number
                cmdUpdate.Parameters.Add("@Underlying_SD_Carrier_Code", SqlDbType.TinyInt).Value = Underlying_SD_Carrier_Code
                cmdUpdate.Parameters.Add("@Underlying_SD_Eff_Date", SqlDbType.SmallDateTime).Value = Underlying_SD_Eff_Date
                cmdUpdate.Parameters.Add("@Underlying_SD_Exp_Date", SqlDbType.SmallDateTime).Value = Underlying_SD_Exp_Date
                cmdUpdate.Parameters.Add("@Aggregate_Limit", SqlDbType.Int).Value = Aggregate_Limit
                cmdUpdate.Parameters.Add("@Each_Loss_Limit", SqlDbType.Int).Value = Each_Loss_Limit
                cmdUpdate.Parameters.Add("@Indirect_Sublimit", SqlDbType.Int).Value = Indirect_Sublimit
                cmdUpdate.Parameters.Add("@Deductible", SqlDbType.Int).Value = Deductible
                cmdUpdate.Parameters.Add("@Co_Payment_Percent", SqlDbType.Int).Value = Co_Payment_Percent
                cmdUpdate.Parameters.Add("@Co_Payment_Layer", SqlDbType.Int).Value = Co_Payment_Layer
                cmdUpdate.Parameters.Add("@Variable_Loss_Limit", SqlDbType.Int).Value = Variable_Loss_Limit
                cmdUpdate.Parameters.Add("@Retention_Aggregate", SqlDbType.Int).Value = Retention_Aggregate

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeUnderlying_SD_SD_Policies", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeCanceled_Policies(ByVal Canceled_Policies_ID As Integer,
                                              ByVal Policy_ID As Integer,
                                              ByVal Eff_Date As String,
                                              ByVal Reason_For_Cancel As Integer,
                                              ByVal Type_For_Cancel As Integer,
                                              ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Canceled_Policies_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblCanceled_Policies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblCanceled_Policies"
                End If

                cmdUpdate.Parameters.Add("@Canceled_Policies_ID", SqlDbType.Int).Value = Canceled_Policies_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.SmallDateTime).Value = Eff_Date
                cmdUpdate.Parameters.Add("@Reason_For_Cancel", SqlDbType.VarChar).Value = Reason_For_Cancel
                cmdUpdate.Parameters.Add("@Type_For_Cancel", SqlDbType.VarChar).Value = Type_For_Cancel
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = CNV(Note, modMain.CNV_DataType.cnv_String)

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeCanceled_Policies", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeAttachment(ByVal Policy_Note_ID As Integer,
                                      ByVal File_Dir As String,
                                      ByVal File_Name As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblAttachments"

                cmdUpdate.Parameters.Add("@Policy_Note_ID", SqlDbType.Int).Value = Policy_Note_ID
                cmdUpdate.Parameters.Add("@File_Dir", SqlDbType.VarChar).Value = File_Dir
                cmdUpdate.Parameters.Add("@File_Name", SqlDbType.VarChar).Value = File_Name

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeAttachment", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeProject(ByVal Project_ID As Integer,
                                  ByVal Project_Name As String,
                                  ByVal Project_Desc As String,
                                  ByVal MSA_ID As Integer,
                                  ByVal Eff_Date As String,
                                  ByVal Exp_Date As String,
                                  ByVal Address1 As String,
                                  ByVal Address2 As String,
                                  ByVal City As String,
                                  ByVal State As String,
                                  ByVal Zip As String) As Boolean

        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Project_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblProjects"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblProjects"
                End If

                cmdUpdate.Parameters.Add("@Project_ID", SqlDbType.Int).Value = Project_ID
                cmdUpdate.Parameters.Add("@Project_Name", SqlDbType.VarChar).Value = Project_Name
                cmdUpdate.Parameters.Add("@Project_Desc", SqlDbType.VarChar).Value = CNV(Project_Desc, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@MSA_ID", SqlDbType.Int).Value = MSA_ID
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.SmallDateTime).Value = Eff_Date
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.SmallDateTime).Value = Exp_Date
                cmdUpdate.Parameters.Add("@Address1", SqlDbType.VarChar).Value = CNV(Address1, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Address2", SqlDbType.VarChar).Value = CNV(Address2, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@City", SqlDbType.VarChar).Value = CNV(City, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@State", SqlDbType.VarChar).Value = CNV(State, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Zip", SqlDbType.VarChar).Value = CNV(Zip, CNV_DataType.cnv_String)

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeProject", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeForms(ByVal Form_ID As Integer,
                                  ByVal Name As String,
                                  ByVal Description As String,
                                  ByVal Prior As String,
                                  ByVal Version As Integer,
                                  ByVal Core_Eff_Date As String,
                                  ByVal Core_Exp_Date As String,
                                  ByVal Core_Edition_Date As String,
                                  ByVal Is_Endors_Num_Req As Int16,
                                  ByVal Core_Form_Type As String,
                                  ByVal CCIP_Form_Type As String,
                                  ByVal CCIP_Eff_Date As String,
                                  ByVal CCIP_Exp_Date As String,
                                  ByVal CCIP_Edition_Date As String,
                                  ByVal Is_User_Entry As Int16,
                                  ByVal Is_Note_Required As Int16,
                                  ByVal Form_LOB_Code As Int16,
                                  ByVal Form_To_Sinc_Path As String,
                                  ByVal Procedure_Name As String,
                                  ByVal Note As String,
                                  ByVal File_Path As String,
                                  ByVal intMod As Integer) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                'If File_Path.Length = 0 Then
                If intMod = modMain.FORM_MODE.MODE_EDIT Then
                    cmdUpdate.CommandText = "usp_Update_tblForms"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblForms"
                End If

                cmdUpdate.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID
                cmdUpdate.Parameters.Add("@Name", SqlDbType.VarChar).Value = Name
                cmdUpdate.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
                cmdUpdate.Parameters.Add("@Prior", SqlDbType.VarChar).Value = CNV(Prior, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Version", SqlDbType.TinyInt).Value = Version
                cmdUpdate.Parameters.Add("@Core_Eff_Date", SqlDbType.SmallDateTime).Value = CNV(Core_Eff_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Core_Exp_Date", SqlDbType.SmallDateTime).Value = CNV(Core_Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Core_Edition_Date", SqlDbType.SmallDateTime).Value = CNV(Core_Edition_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Is_Endors_Num_Req", SqlDbType.TinyInt).Value = Is_Endors_Num_Req * -1
                cmdUpdate.Parameters.Add("@Core_Form_Type", SqlDbType.Char).Value = CNV(Core_Form_Type, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@CCIP_Form_Type", SqlDbType.Char).Value = CNV(CCIP_Form_Type, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@CCIP_Eff_Date", SqlDbType.SmallDateTime).Value = CNV(CCIP_Eff_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@CCIP_Exp_Date", SqlDbType.SmallDateTime).Value = CNV(CCIP_Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@CCIP_Edition_Date", SqlDbType.SmallDateTime).Value = CNV(CCIP_Edition_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Is_User_Entry", SqlDbType.TinyInt).Value = Is_User_Entry * -1
                cmdUpdate.Parameters.Add("@Is_Note_Required", SqlDbType.TinyInt).Value = Is_Note_Required * -1
                cmdUpdate.Parameters.Add("@Form_LOB_Code", SqlDbType.TinyInt).Value = Form_LOB_Code
                cmdUpdate.Parameters.Add("@Form_To_Sinc_Path", SqlDbType.VarChar).Value = CNV(Form_To_Sinc_Path, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Procedure_Name", SqlDbType.VarChar).Value = Procedure_Name
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = CNV(Note, CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@File_Path", SqlDbType.VarChar).Value = File_Path

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeForms", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeRelated_Policy(ByVal Related_Policy_ID As Integer,
                                                ByVal Policy_ID As Integer,
                                                ByVal Related_Policy_Number As String,
                                                ByVal LOB_Code As Integer,
                                                ByVal Related_Year_Code As Integer) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Related_Policy_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblRelated_Policies"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblRelated_Policies"
                End If

                cmdUpdate.Parameters.Add("@Related_Policy_ID", SqlDbType.Int).Value = Related_Policy_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Related_Policy_Number", SqlDbType.VarChar).Value = Related_Policy_Number
                cmdUpdate.Parameters.Add("@LOB_Code", SqlDbType.TinyInt).Value = LOB_Code
                cmdUpdate.Parameters.Add("@Related_Year_Code", SqlDbType.TinyInt).Value = Related_Year_Code

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeRelated_Policy", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function Change_Vehicle(ByVal Vehicle_ID As Integer,
                                        ByVal Policy_ID As Integer,
                                        ByVal Description As String,
                                        ByVal Vin As String,
                                        ByVal Limit As Integer) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Vehicle_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblVehicles"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblVehicles"
                End If

                cmdUpdate.Parameters.Add("@Vehicle_ID", SqlDbType.Int).Value = Vehicle_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
                cmdUpdate.Parameters.Add("@Vin", SqlDbType.VarChar).Value = Vin
                cmdUpdate.Parameters.Add("@Limit", SqlDbType.Int).Value = Limit

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeRelated_Policy", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function
    Public Function Change_IBNR(ByVal IBNR_ID As Integer,
                              ByVal Policy_ID As Integer,
                              ByVal IBNR_Type_Code As Int16,
                              ByVal Age As Int16,
                              ByVal Percent_Unreported As Int16) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If IBNR_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblIBNR"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblIBNR"
                End If

                cmdUpdate.Parameters.Add("@IBNR_ID", SqlDbType.Int).Value = IBNR_ID
                cmdUpdate.Parameters.Add("@Policy_ID", SqlDbType.Int).Value = Policy_ID
                cmdUpdate.Parameters.Add("@IBNR_Type_Code", SqlDbType.TinyInt).Value = IBNR_Type_Code
                cmdUpdate.Parameters.Add("@Age", SqlDbType.TinyInt).Value = Age
                cmdUpdate.Parameters.Add("@Percent_Unreported", SqlDbType.TinyInt).Value = Percent_Unreported

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Change_IBNR", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangePrimary_Named_Insured(ByVal Named_Insured_ID As Integer,
                                                ByVal DBA As String,
                                                ByVal Business_Type_Code As Integer,
                                                ByVal Address1 As String,
                                                ByVal Address2 As String,
                                                ByVal City As String,
                                                ByVal State As String,
                                                ByVal Zip As String,
                                                ByVal Contact_Name As String,
                                                ByVal Contact_Phone As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure
                cmdUpdate.CommandText = "usp_Insert_tblPrimary_Named_Insureds"

                cmdUpdate.Parameters.Add("@Named_Insured_ID", SqlDbType.Int).Value = Named_Insured_ID
                cmdUpdate.Parameters.Add("@DBA", SqlDbType.VarChar).Value = CNV(DBA, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Business_Type_Code", SqlDbType.TinyInt).Value = Business_Type_Code
                cmdUpdate.Parameters.Add("@Address1", SqlDbType.VarChar).Value = CNV(Address1, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Address2", SqlDbType.VarChar).Value = CNV(Address2, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@City", SqlDbType.VarChar).Value = CNV(City, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@State", SqlDbType.VarChar).Value = CNV(State, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Zip", SqlDbType.VarChar).Value = CNV(Zip, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Contact_Name", SqlDbType.VarChar).Value = CNV(Contact_Name, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Contact_Phone", SqlDbType.VarChar).Value = CNV(Contact_Phone, modMain.CNV_DataType.cnv_String)

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeAccount", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeRetros(ByVal Retro_ID As Integer,
                         ByVal Transaction_ID As Integer,
                         ByVal Retro_Eff_Date As String,
                         ByVal Retro_Exp_Date As String,
                         ByVal Loss_Limitation As Integer,
                         ByVal ALAE_Limitation As Integer,
                         ByVal ALAE_Type_Code As Integer,
                         ByVal Corridor_Deductible As Integer,
                         ByVal Corridor_Credit_Code As Integer,
                         ByVal Excess_Prem_Factor As Decimal,
                         ByVal Basic_Prem_Factor As Decimal,
                         ByVal Enh_Excess_Prem_Factor As Decimal,
                         ByVal Enh_Basic_Prem_Factor As Decimal,
                         ByVal Tax_Multiplier As Decimal,
                         ByVal Loss_Conv_Factor As Decimal,
                         ByVal Min_Retro_Factor As Decimal,
                         ByVal Max_Retro_Factor As Decimal
                        ) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Retro_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblRetros"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblRetros"
                End If

                cmdUpdate.Parameters.Add("@Retro_ID", SqlDbType.Int).Value = Retro_ID
                cmdUpdate.Parameters.Add("@Transaction_ID", SqlDbType.Int).Value = Transaction_ID
                cmdUpdate.Parameters.Add("@Retro_Eff_Date", SqlDbType.VarChar).Value = CNV(Retro_Eff_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Retro_Exp_Date", SqlDbType.VarChar).Value = CNV(Retro_Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Loss_Limitation", SqlDbType.Int).Value = Loss_Limitation
                cmdUpdate.Parameters.Add("@ALAE_Limitation", SqlDbType.Int).Value = ALAE_Limitation
                cmdUpdate.Parameters.Add("@ALAE_Type_Code", SqlDbType.Int).Value = ALAE_Type_Code
                cmdUpdate.Parameters.Add("@Corridor_Deductible", SqlDbType.Int).Value = Corridor_Deductible
                cmdUpdate.Parameters.Add("@Corridor_Credit_Code", SqlDbType.Int).Value = Corridor_Credit_Code
                cmdUpdate.Parameters.Add("@Excess_Prem_Factor", SqlDbType.Decimal).Value = Excess_Prem_Factor
                cmdUpdate.Parameters.Add("@Basic_Prem_Factor", SqlDbType.Decimal).Value = Basic_Prem_Factor
                cmdUpdate.Parameters.Add("@Enh_Excess_Prem_Factor", SqlDbType.Decimal).Value = IIf(Enh_Excess_Prem_Factor = -12345678, DBNull.Value, Enh_Excess_Prem_Factor)
                cmdUpdate.Parameters.Add("@Enh_Basic_Prem_Factor", SqlDbType.Decimal).Value = IIf(Enh_Basic_Prem_Factor = -12345678, DBNull.Value, Enh_Basic_Prem_Factor)
                cmdUpdate.Parameters.Add("@Tax_Multiplier", SqlDbType.Decimal).Value = Tax_Multiplier
                cmdUpdate.Parameters.Add("@Loss_Conv_Factor", SqlDbType.Decimal).Value = Loss_Conv_Factor
                cmdUpdate.Parameters.Add("@Min_Retro_Factor", SqlDbType.Decimal).Value = Min_Retro_Factor
                cmdUpdate.Parameters.Add("@Max_Retro_Factor", SqlDbType.Decimal).Value = Max_Retro_Factor
                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeRetros", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function Change_Feedback(ByVal Feedback_ID As Integer,
                                   ByVal Task As String,
                                   ByVal Note As String,
                                   ByVal Reason_Declined As String,
                                   ByVal Feedback_Action_Code As Integer) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Feedback_ID > 0 Then
                    cmdUpdate.CommandText = "dbacig.dbo.usp_Update_tblFeedback"
                Else
                    cmdUpdate.CommandText = "dbacig.dbo.usp_Insert_tblFeedback"
                End If

                cmdUpdate.Parameters.Add("@Feedback_ID ", SqlDbType.Int).Value = Feedback_ID
                cmdUpdate.Parameters.Add("@Task", SqlDbType.VarChar).Value = Task
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = Note
                cmdUpdate.Parameters.Add("@Feedback_Action_Code", SqlDbType.Int).Value = Feedback_Action_Code
                cmdUpdate.Parameters.Add("@Application_Code", SqlDbType.VarChar).Value = N_APPLICATION_CODE
                cmdUpdate.Parameters.Add("@Reason_Declined", SqlDbType.VarChar).Value = Reason_Declined

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Change_Notes", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeCoverages(ByVal Coverage_ID As Integer,
                                            ByVal State_Code As Integer,
                                            ByVal Eff_Date As String,
                                            ByVal Exp_Date As String,
                                            ByVal Is_Allows_Rejection As Int16,
                                            ByVal Coverage_Code As String,
                                            ByVal Limit_Type_Code As Integer,
                                            ByVal Form_ID_1 As Integer,
                                            ByVal Form_ID_2 As Integer,
                                            ByVal Form_ID_3 As Integer,
                                            ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Coverage_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblCoverages_UIM"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblCoverages_UIM"
                End If

                cmdUpdate.Parameters.Add("@Coverage_ID", SqlDbType.Int).Value = Coverage_ID
                cmdUpdate.Parameters.Add("@State_Code", SqlDbType.Int).Value = State_Code
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = Eff_Date
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.SmallDateTime).Value = CNV(Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Is_Allows_Rejection", SqlDbType.TinyInt).Value = Is_Allows_Rejection
                cmdUpdate.Parameters.Add("@Coverage_Code", SqlDbType.VarChar).Value = Coverage_Code
                cmdUpdate.Parameters.Add("@Limit_Type_Code", SqlDbType.Int).Value = Limit_Type_Code
                cmdUpdate.Parameters.Add("@Form_ID_1", SqlDbType.Int).Value = Form_ID_1
                cmdUpdate.Parameters.Add("@Form_ID_2", SqlDbType.Int).Value = Form_ID_2
                cmdUpdate.Parameters.Add("@Form_ID_3", SqlDbType.Int).Value = Form_ID_3
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = Note


                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeCoverages", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function Copy_Coverages(ByVal Eff_Date_From As String,
                                             ByVal Eff_Date_New As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                cmdUpdate.CommandText = "usp_Copy_tblCoverages_UIM"

                cmdUpdate.Parameters.Add("@Eff_Date_From", SqlDbType.SmallDateTime).Value = Eff_Date_From
                cmdUpdate.Parameters.Add("@Eff_Date_New", SqlDbType.SmallDateTime).Value = Eff_Date_New

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Copy_Coverages", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function ChangeCoverages_PIP(ByVal Coverage_PIP_ID As Integer,
                                            ByVal State_Code As Integer,
                                            ByVal Eff_Date As String,
                                            ByVal Exp_Date As String,
                                            ByVal Is_Allows_Rejection As Int16,
                                            ByVal Coverage_Code As String,
                                            ByVal Limit As Integer,
                                            ByVal Limit_Type_Code As Integer,
                                            ByVal Form_ID_1 As Integer,
                                            ByVal Form_ID_2 As Integer,
                                            ByVal Form_ID_3 As Integer,
                                            ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Coverage_PIP_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblCoverages_PIP"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblCoverages_PIP"
                End If

                cmdUpdate.Parameters.Add("@Coverage_PIP_ID", SqlDbType.Int).Value = Coverage_PIP_ID
                cmdUpdate.Parameters.Add("@State_Code", SqlDbType.Int).Value = State_Code
                cmdUpdate.Parameters.Add("@Eff_Date", SqlDbType.VarChar).Value = Eff_Date
                cmdUpdate.Parameters.Add("@Exp_Date", SqlDbType.VarChar).Value = CNV(Exp_Date, modMain.CNV_DataType.cnv_String)
                cmdUpdate.Parameters.Add("@Is_Allows_Rejection", SqlDbType.TinyInt).Value = Is_Allows_Rejection
                cmdUpdate.Parameters.Add("@Coverage_Code", SqlDbType.VarChar).Value = Coverage_Code
                cmdUpdate.Parameters.Add("@Limit", SqlDbType.Int).Value = Limit
                cmdUpdate.Parameters.Add("@Limit_Type_Code", SqlDbType.TinyInt).Value = Limit_Type_Code
                cmdUpdate.Parameters.Add("@Form_ID_1", SqlDbType.Int).Value = Form_ID_1
                cmdUpdate.Parameters.Add("@Form_ID_2", SqlDbType.Int).Value = Form_ID_2
                cmdUpdate.Parameters.Add("@Form_ID_3", SqlDbType.Int).Value = Form_ID_3
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = Note

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ChangeCoverages_PIP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function Change_Notes(ByVal Note_ID As Integer,
                                  ByVal Task As String,
                                  ByVal Note As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                If Note_ID > 0 Then
                    cmdUpdate.CommandText = "usp_Update_tblNotes"
                Else
                    cmdUpdate.CommandText = "usp_Insert_tblNotes"
                End If

                cmdUpdate.Parameters.Add("@Note_ID ", SqlDbType.Int).Value = Note_ID
                cmdUpdate.Parameters.Add("@Task", SqlDbType.VarChar).Value = Task
                cmdUpdate.Parameters.Add("@Note", SqlDbType.VarChar).Value = Note

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Change_Notes", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function Copy_Coverages_PIP(ByVal Eff_Date_From As String,
                                             ByVal Eff_Date_New As String) As Boolean
        Dim cmdUpdate As New SqlClient.SqlCommand

        If IsConnect() Then
            Try
                cmdUpdate.Connection = con
                cmdUpdate.CommandType = CommandType.StoredProcedure

                cmdUpdate.CommandText = "usp_Copy_tblCoverages_PIP"

                cmdUpdate.Parameters.Add("@Eff_Date_From", SqlDbType.SmallDateTime).Value = Eff_Date_From
                cmdUpdate.Parameters.Add("@Eff_Date_New", SqlDbType.SmallDateTime).Value = Eff_Date_New

                cmdUpdate.ExecuteScalar()

            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "Copy_Coverages_PIP", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                cmdUpdate = Nothing
                CloseConnection()
            End Try
            Return True
        End If
    End Function

    Public Function SelectWithReader(ByVal strSQL As String) As SqlClient.SqlDataReader
        Dim comSQL As New SqlClient.SqlCommand
        Try
            If IsConnect() Then
                comSQL.CommandText = strSQL
                comSQL.Connection = con
                'Retrive Data
                SelectWithReader = comSQL.ExecuteReader(CommandBehavior.CloseConnection)
            End If

            Return SelectWithReader

        Catch eSql As SqlException
            MessageBox.Show(GetErrs(eSql), "SelectWithReader", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            comSQL = Nothing
        End Try
    End Function

    Public Function ExecScalarStr(ByVal statement As String) As String

        Dim strResult As String

        If IsConnect() Then
            Dim comSQL As SqlClient.SqlCommand = New _
                       SqlClient.SqlCommand(statement, con)
            Try
                strResult = comSQL.ExecuteScalar
                Return strResult ' Return the result
            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ExecScalarStr", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                comSQL = Nothing
                CloseConnection()
            End Try
        End If
    End Function

    Public Function ExecNonQuery(ByVal statement As String) As Boolean

        If IsConnect() Then
            Dim comSQL As SqlClient.SqlCommand = New _
                       SqlClient.SqlCommand(statement, con)
            Try
                comSQL.ExecuteNonQuery()
                Return True
            Catch eSql As SqlException
                MessageBox.Show(GetErrs(eSql), "ExecNonQuery", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            Finally
                comSQL = Nothing
                CloseConnection()
            End Try
        End If
    End Function

    Public Function ExecScalarInt(ByVal statement As String, Optional ByVal iTimeOut As Int16 = 0) As Integer

        Dim intResult As Int32
        Dim comSQL As SqlClient.SqlCommand = New _
                   SqlClient.SqlCommand(statement)
        Try
            If IsConnect() Then
                If iTimeOut > 0 Then comSQL.CommandTimeout = iTimeOut
                comSQL.Connection = con
                intResult = comSQL.ExecuteScalar
            End If

            Return intResult
        Catch eSql As SqlException
            MessageBox.Show(GetErrs(eSql), "ExecScalarInt", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            comSQL = Nothing
            CloseConnection()
        End Try
    End Function
    Public Function IsConGood() As Boolean
        Try
            If con Is Nothing Then con = New SqlClient.SqlConnection

            con.ConnectionString = STR_CONNECT

            con.Open()
            Return True
        Catch eSql As SqlException
            MessageBox.Show(GetErrs(eSql), "Connection to the database failed. Common problem: Server down.", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Private Function IsConnect() As Boolean
        Try
            If con Is Nothing Then con = New SqlClient.SqlConnection

            If (con.State And ConnectionState.Open) = 0 Then

                con.ConnectionString = STR_CONNECT
                con.Open()
                Return True
            Else
                Return True
            End If
        Catch eSql As SqlException
            MessageBox.Show(GetErrs(eSql), "IsConnect", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Sub CloseConnection()
        Try
            If con Is Nothing Then Exit Sub

            If (con.State And ConnectionState.Open) <> 0 Then
                con.Close()
                con = Nothing
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message, "CloseConnection", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetErrs(ByVal eSql As SqlException) As String
        Try
            Dim i As Integer, s As String
            For i = 0 To eSql.Errors.Count - 1
                s += i + 1 & " " & eSql.Errors(i).Message.ToString() & ControlChars.NewLine
            Next i
            Return s
        Catch ex As Exception
            MessageBox.Show(ex.Message, "CloseConnection", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Function

    Public ReadOnly Property User_Short() As String
        Get
            User_Short = ExecScalarStr("SELECT SYSTEM_USER")
            User_Short = User_Short.Substring(6, User_Short.Length - 6)
        End Get
    End Property

    Public ReadOnly Property User_Email() As String
        Get
            User_Email = ExecScalarStr("select EmailAddress from dbACIG.dbo.tblEmployees where UserName=system_user")
        End Get
    End Property

End Class



