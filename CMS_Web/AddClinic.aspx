<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddClinic.aspx.cs" Inherits="CMS_Web.AddClinic" %>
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
            <asp:Label ID="lblClinic" runat="server" Text="ADD CLINIC" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <asp:Label ID="lblClinicInfo" runat="server" Text="Clinic Information" Style="font-size: 20px;"></asp:Label>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblCName" runat="server" Text="Clinic Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtCName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact No:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="5" Columns="30"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblCountry" runat="server" Text="Country:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddCountry" runat="server" data-toggle="dropdown" CssClass="form-select">
                            
                        </asp:DropDownList>
                    </div>
                </div>
                
            </div>
        </div>
    </div>
</asp:Content>
