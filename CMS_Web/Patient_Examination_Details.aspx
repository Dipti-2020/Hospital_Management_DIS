<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Patient_Examination_Details.aspx.cs" Inherits="CMS_Web.Patient_Examination_Details" %>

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
            <asp:Label ID="lblAppoinment" runat="server" Text="PATIENTS REPORT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblSearch" runat="server" Text="Search for Patient:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control textboxCss" OnTextChanged="txtSearch_TextChanged" AutoPostBack="true" Placeholder="Search Name or Contact Number" MaxLength="10" TabIndex="1"></asp:TextBox>
<%--                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtSearch" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>--%>
                    </div>
                </div>
                <div class="row mb-2">
                    <asp:Label ID="lblPatientId" runat="server" Text="" Visible="false"></asp:Label>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblPName" runat="server" Text="Patient Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:DropDownList ID="ddPName" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" AutoPostBack="true" OnSelectedIndexChanged="ddPName_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-6 text-start">
                        <asp:Label ID="lblPatientExamination" runat="server" Text="PATIENT'S EXAMINATION DETAILS:" CssClass="sub-heading"></asp:Label>
                    </div>
                </div>
                <!-- Examination Details Form -->
                <div class="row mb-3">
                    <div class="col-lg-2">
                        <asp:Label ID="lblChiefComplaint" runat="server" Text="1. Chief complaint:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtChiefComplaint" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblOnExamination" runat="server" Text="2. On examination:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtExamination" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-1">
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblSoftTissue" runat="server" Text="a)  Soft tissue examination:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtSoftTissue" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-1">
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblHardTissue" runat="server" Text="b)  Hard tissue examination:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtHardTissue" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2"></div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblCaries" runat="server" Text="|. Caries:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtCaries" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2"></div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblCervicalAbrasions" runat="server" Text="||. Cervical abrasions:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtCervicalAbrasions" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2"></div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblAttrition" runat="server" Text="|||. Attrition:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAttrition" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="3" MaxLength="500"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-1">
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblTMJ" runat="server" Text="c)  TMJ:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTMJ" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-1">
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblMuscles" runat="server" Text="d)  Muscles of mastication:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtMuscles" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-1">
                    </div>
                    <div class="col-lg-3">
                        <asp:Label ID="lblMouthOpening" runat="server" Text="e)  Mouth opening:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtMouthOpening" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDiagnosis" runat="server" Text="3.  Diagnosis:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDiagnosis" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="4" MaxLength="500"></asp:TextBox>
                    </div>
                </div>
                <div class="row text-end mb-2">
                    <asp:Label ID="lblShow" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                    <div class="col-lg">
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnEdit_Click" />
                        &nbsp;&nbsp;
   <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />

                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
