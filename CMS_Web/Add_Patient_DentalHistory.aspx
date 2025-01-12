<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Add_Patient_DentalHistory.aspx.cs" Inherits="CMS_Web.Add_Patient_DentalHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />

    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <link href="Content/DataTables/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblHistory" runat="server" Text="PATIENT CONSENT REPORT" CssClass="HeadingLabel"></asp:Label>
        </div>
        <div class="card p-3 border-0">
                        <div class="row mb-2">
                              
                <div class="col-lg-2">
                    <asp:Label ID="lblSearch" runat="server" Text="Search for Patient:"></asp:Label>
                </div>
                <div class="col-lg-4">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control textboxCss" OnTextChanged="txtSearch_TextChanged" AutoPostBack="true" Placeholder="Search Name or Contact Number" MaxLength="10" TabIndex="1"></asp:TextBox>
<%--                    <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtSearch" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>--%>
                </div>
                <div class="col-lg-2">
                    <asp:Label ID="lblFName" runat="server" Text="Patient Name:<span style='color:red'>*</span>"></asp:Label>
                </div>
                <div class="col-lg-4">
                    <asp:DropDownList ID="ddPName" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" AutoPostBack="true" OnSelectedIndexChanged="ddPName_SelectedIndexChanged"></asp:DropDownList>
                </div>
            </div>
            <div class="row mb-2">
                <asp:Label ID="lblPatientId" runat="server" Text="" Visible="false"></asp:Label>
            </div>

            <div class="row mb-2">
            </div>
            <div class="row">
                <asp:Label ID="lblDental" runat="server" Text="Dental History" CssClass="sub-heading"></asp:Label>
                <div class="row mb-2">
                    <div class="col-4">
                        <asp:Label ID="lblvisited" runat="server" Text="Have you visited a dentist before"></asp:Label>
                    </div>
                    <div class="col-8">
                        <asp:RadioButton ID="rbtnVisitYes" GroupName="VisitDentist" Text="Yes" runat="server" AutoPostBack="true" OnCheckedChanged="rbtnVisitYes_CheckedChanged" />
                        <asp:RadioButton ID="rbtnVisitNo" GroupName="VisitDentist" Text="No" runat="server" AutoPostBack="true" OnCheckedChanged="rbtnVisitNo_CheckedChanged" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <%--<asp:Label ID="lblYes" runat="server" Text="If yes,for what?"></asp:Label>--%>
                    </div>
                    <div class="col-8">
                        <asp:TextBox ID="txtYes" runat="server" Visible="false" CssClass="form-control textboxCss" Width="80%"></asp:TextBox>
                    </div>
                </div>
            </div>
            <div class="row">
                <asp:Label ID="lblMedical" runat="server" Text="Medical History" CssClass="sub-heading"></asp:Label>
                <div class="row mb-2">
                    <div class="col-2">
                        <asp:Label ID="lblDiabetes" CssClass="me-3" runat="server" Text="Diabetes"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkDiabetes" runat="server" />
                    </div>
                    <div class="col-2">
                        <asp:Label ID="lblAlleries" CssClass="me-3" runat="server" Text="Allergies"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkAlleries" runat="server" />
                    </div>
                    <div class="col-2">
                        <asp:Label ID="lblAsthma" CssClass="me-3" runat="server" Text="Asthma"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkAsthma" runat="server" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-2">
                        <asp:Label ID="lblHypertension" CssClass="me-3" runat="server" Text="Hypertension "></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkHypertension" runat="server" />
                    </div>
                    <div class="col-2">
                        <asp:Label ID="lblPregnancy" CssClass="me-3" runat="server" Text="Pregnancy"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkPregnancy" runat="server" />
                    </div>
                    <div class="col-2">
                        <asp:Label ID="lblOthers" CssClass="me-3" runat="server" Text="Others"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkOthers" runat="server" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-2">
                        <asp:Label ID="lblCardiac" CssClass="me-3" runat="server" Text="Cardiac Problem"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkCardiac" runat="server" />
                    </div>
                    <div class="col-2">
                        <asp:Label ID="lblThyroid" CssClass="me-3" runat="server" Text="Thyroid"></asp:Label>
                    </div>
                    <div class="col-1">
                        <asp:CheckBox ID="chkThyroid" runat="server" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <asp:Label ID="lblHospitalize" runat="server" Text="Have you been hospitalized?"></asp:Label>
                    </div>
                    <div class="col-4">
                        <asp:RadioButton ID="rbtnYes" runat="server" GroupName="Hospitalize" Text="Yes" AutoPostBack="true" OnCheckedChanged="rbtnYes_CheckedChanged" />
                        <asp:RadioButton ID="rbtnNo" runat="server" GroupName="Hospitalize" Text="No" AutoPostBack="true" OnCheckedChanged="rbtnNo_CheckedChanged" />
                        <%--<asp:CheckBox ID="chkYes" Text="Yes" runat="server" AutoPostBack="true" OnCheckedChanged="chkYes_CheckedChanged" />
                        <asp:CheckBox ID="chkNo" Text="No" runat="server" AutoPostBack="true" OnCheckedChanged="chkNo_CheckedChanged" />--%>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <%-- <asp:Label ID="lblIfYes" runat="server" Text="If yes, please give details"></asp:Label>--%>
                    </div>
                    <div class="col-8">
                        <asp:TextBox ID="txtIfYes" runat="server" Visible="false" CssClass="form-control textboxCss" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <asp:Label ID="lblAbnormal" runat="server" Text="Do you have history of abnormal 
                                    bleeding with trauma? "></asp:Label>
                    </div>
                    <div class="col-4">
                        <asp:RadioButton ID="rbtnAbnormalYes" GroupName="Abnormal" Text="Yes" runat="server" AutoPostBack="true" OnCheckedChanged="rbtnAbnormalYes_CheckedChanged" />
                        <asp:RadioButton ID="rbtnAbnormalNo" GroupName="Abnormal" Text="No" runat="server" AutoPostBack="true" OnCheckedChanged="rbtnAbnormalNo_CheckedChanged" />
                        <%--<asp:CheckBox ID="chkAbnormalYes" Text="Yes" runat="server" AutoPostBack="true" OnCheckedChanged="chkAbnormalYes_CheckedChanged" />
                        <asp:CheckBox ID="chkAbnormalNo" Text="No" runat="server" AutoPostBack="true" OnCheckedChanged="chkAbnormalNo_CheckedChanged" />--%>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <%--<asp:Label ID="lblIfYesAbnormal" runat="server" Text="If yes, please give details"></asp:Label>--%>
                    </div>
                    <div class="col-8">
                        <asp:TextBox ID="txtIfYesAbnormal" runat="server" Visible="false" CssClass="form-control textboxCss" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <asp:Label ID="lblMedication" runat="server" Text="Are you on any medication"></asp:Label>
                    </div>
                    <div class="col-4">
                        <asp:RadioButton ID="rbtnMedicationYes" GroupName="Medication" Text="Yes" runat="server" AutoPostBack="true" OnCheckedChanged="rbtnMedicationYes_CheckedChanged" />
                        <asp:RadioButton ID="rbtnMedicationNo" GroupName="Medication" Text="No" runat="server" AutoPostBack="true" OnCheckedChanged="rbtnMedicationNo_CheckedChanged" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <%--<asp:Label ID="lblIfYesMedication" runat="server" Text="If yes, please give details"></asp:Label>--%>
                    </div>
                    <div class="col-8">
                        <asp:TextBox ID="txtIfYesMedication" runat="server" Visible="false" CssClass="form-control textboxCss" Width="80%"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-4">
                        <asp:Label ID="lblFollowing" runat="server" Text="Do you have any of the following"></asp:Label>
                    </div>
                    <div class="col-8">
                        <asp:TextBox ID="txtFollowing" runat="server" CssClass="form-control textboxCss" Width="80%"></asp:TextBox>
                    </div>
                </div>
            </div>
        </div>
       <%-- <div class="row text-end mb-2">

            <div class="col-lg">
                <asp:Label ID="lblShow" runat="server" Visible="false" ForeColor="Red"></asp:Label>
                <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" />
                &nbsp;&nbsp;
                <asp:Button ID="btnEdit" runat="server" Text="Edit" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnEdit_Click" />
                &nbsp;&nbsp;
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />

            </div>
        </div>--%>
        <div class="row text-end mb-2">
            <div class="col-lg text-start">
                    <asp:Button ID="btnPatient" runat="server" Text="Back to Add Patient" class="form-group btnStyle" Width="180px" OnClick="btnPatient_Click"/>

            </div>
    <div class="col-lg">
        <asp:Label ID="lblShow" runat="server" Visible="false" ForeColor="Red"></asp:Label>
        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" />
        &nbsp;&nbsp;
        <asp:Button ID="btnEdit" runat="server" Text="Edit" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnEdit_Click" />
        &nbsp;&nbsp;
        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />
        &nbsp;&nbsp;
        <asp:Button ID="btnPatientReport" runat="server" Text="Add Examination Report" class="form-group btnStyle" BorderColor="#028E8E" Width="180px" OnClick="btnPatientReport_Click"/>
    </div>
</div>

    </div>
</asp:Content>
