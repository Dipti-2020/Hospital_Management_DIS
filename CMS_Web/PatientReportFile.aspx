<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PatientReportFile.aspx.cs" Inherits="CMS_Web.PatientReportFile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/jquery-3.4.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblReport" runat="server" Text="PATIENT REPORTS" CssClass="HeadingLabel"></asp:Label>
            
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblSearch" runat="server" Text="Search for Patient:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control textboxCss" Placeholder="Search Name or Contact Number" MaxLength="10" OnTextChanged="txtSearch_TextChanged" AutoPostBack="true" TabIndex="1"></asp:TextBox>
                        <asp:Label ID="lblShow" runat="server" Text="" Visible="false" ForeColor="Red" ></asp:Label>
                        <asp:Label ID="lblPatientId" runat="server" Text="" Visible="false"></asp:Label>
                    </div>
                    </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="Patient Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddPName" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" OnSelectedIndexChanged="ddPName_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                    </div>
                    </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblReportType" runat="server" Text="Patient Report Type:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
<%--                        <asp:DropDownList ID="ddReportType" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" OnSelectedIndexChanged="ddReportType_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>--%>
                    <asp:DropDownList ID="ddReportType" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" OnSelectedIndexChanged="ddReportType_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Text="Select Report Type" Value="" />
                            <asp:ListItem Text="Patient Examination Report" Value="1" />
                            <asp:ListItem Text="Patient TreatmentDetails Report" Value="4" />
                            <asp:ListItem Text="Patient Consent Form Report" Value="2" />
                            <asp:ListItem Text="Patient Consolidated Invoice Report" Value="3" />
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                                 <asp:Label ID="lblErrorMsg" runat="server" ForeColor="Red" Visible="false" Text="Patient doesn't have any payment transaction details."></asp:Label>

                </div>
                
            </div>
        </div>
    </div>
</asp:Content>
