<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="ExistingPatient.aspx.cs" Inherits="CMS_Web.ExistingPatient" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
        <link href="Content/bootstrap.min.css" rel="stylesheet" />
<link href="Css/commoncss.css" rel="stylesheet" />
<link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
<script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
<script src="Scripts/jquery-3.4.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
            <div class="container p-3">
    <div class="row">
        <asp:Label ID="lblNewPatient" runat="server" Text="EXISTING PATIENT" CssClass="HeadingLabel"></asp:Label>
        <div class="card p-3 border-0">
            
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblPatient" runat="server" Text="Patient"></asp:Label>
                </div>
                <div class="col-lg-4">
                    <asp:DropDownList ID="ddPatient" runat="server" data-toggle="dropdown" CssClass="form-select"></asp:DropDownList>
                </div>
            </div>
            
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label>
                </div>
                <div class="col-lg-4">
                    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-1">
                    <asp:Label ID="lblStartTime" runat="server" Text="Start Time"></asp:Label>
                </div>
                <div class="col-lg-2">
                    <asp:TextBox ID="txtStartTime" runat="server" TextMode="Time" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
                <div class="col-lg-1">
                    <asp:Label ID="lblEndTime" runat="server" Text="End Time"></asp:Label>
                </div>
                <div class="col-lg-2">
                    <asp:TextBox ID="txtEndTime" runat="server" TextMode="Time" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
                </div>
                <div class="col-lg-4">
                    <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="10" Columns="30" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblDentist" runat="server" Text="Dentist In-charge"></asp:Label>
                </div>
                <div class="col-lg-4">
                    <asp:DropDownList ID="ddDentist" runat="server" data-toggle="dropdown" CssClass="form-select"></asp:DropDownList>
                </div>
            </div>
            
        </div>
    </div>
</div>
</asp:Content>
