<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PatientRecord.aspx.cs" Inherits="CMS_Web.PatientRecord" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblRecord" runat="server" Text="Patient Record" CssClass="HeadingLabel"></asp:Label>
        </div>
        <div class="row mb-2">
            <div class="col-lg-4">
                <asp:Label ID="lblDetails" runat="server" Text="PATIENT DETAILS:" CssClass="sub-heading"></asp:Label>
            </div>
        </div>
        <asp:Table ID="Table1" runat="server">


        </asp:Table>


              <div class="row mb-2">
            <div class="col-lg-2">
                <asp:Label ID="lblName" runat="server" Text="Patient Name:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
            <div class="col-lg-2">
                <asp:Label ID="lblAge" runat="server" Text="Age/Sex:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtAge" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-2">
                <asp:Label ID="lblMarital" runat="server" Text="Marital Status:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtMarital" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
            <div class="col-lg-2">
                <asp:Label ID="lblOccupation" runat="server" Text="Occupation:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtOccupation" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-2">
                <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
            <div class="col-lg-2">
                <asp:Label ID="lblPhNo" runat="server" Text="Phone Number:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtPhNo" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-2">
                <asp:Label ID="lblEmail" runat="server" Text="Email ID:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-2">
            <div class="col-lg-4">
                <asp:Label ID="lblDHistory" runat="server" Text="DENTAL HISTORY: " CssClass="sub-heading"></asp:Label>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-2">
                <asp:Label ID="lblDentistBefore" runat="server" Text="Have you visited  a doctor before:"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtDentistBefore" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-2">
                <asp:Label ID="lblIfYes" runat="server" Text="If yes, for what?"></asp:Label>
            </div>
            <div class="col-lg-4">
                <asp:TextBox ID="txtIfYes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-4">
                <asp:Label ID="lblMedical" runat="server" Text="MEDICAL HISTORY: " CssClass="sub-heading"></asp:Label>
            </div>
        </div>

    </div>
</asp:Content>
