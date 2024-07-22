<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddDentist.aspx.cs" Inherits="CMS_Web.AddDentist" %>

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
            <asp:Label ID="lblDentist" runat="server" Text="ADD DENTIST" CssClass="HeadingLabel"></asp:Label>
            <div class="text-center">
                <div class="card p-3 border-0 text-center ">
                    <div class="row mb-2">
                        <asp:Label ID="lblDentistInfo" runat="server" Text="Dentist Information" CssClass="sub-heading"></asp:Label>
                    </div>
                    <div class="row mb-2 ">
                        <div class="col-lg-2">
                            <asp:Label ID="lblFName" runat="server" Text="First Name:"></asp:Label>
                        </div>
                        <div class="col-lg-4">
                            <asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-lg-2">
                            <asp:Label ID="lblLName" runat="server" Text="Last Name:"></asp:Label>
                        </div>
                        <div class="col-lg-4">
                            <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-lg-2">
                            <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
                        </div>
                        <div class="col-lg-4">
                            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" ErrorMessage="Please enter a valid email address." Display="Dynamic"> </asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-lg-2">
                            <asp:Label ID="lblNameAppear" runat="server" Text="Name to appear in Prescription:"></asp:Label>
                        </div>
                        <div class="col-lg-4">
                            <asp:TextBox ID="txtNameAppear" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-lg-2">
                            <asp:Label ID="lblLicense" runat="server" Text="License No:"></asp:Label>
                        </div>
                        <div class="col-lg-4">
                            <asp:TextBox ID="txtLicense" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-lg-2">
                            <asp:Label ID="lblDegree" runat="server" Text="Degree:"></asp:Label>
                        </div>
                        <div class="col-lg-4">
                            <asp:TextBox ID="txtDegree" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mb-2">
                        <div class="col-lg-2">
                            <asp:Label ID="lblSignature" runat="server" Text="Signature:"></asp:Label>
                        </div>
                        <div class="col-lg-4"></div>
                    </div>

                    <div class="form-group p-1 mb-3 justify-content-between ">
                        <asp:Button CssClass="btn" ID="btnSave" runat="server" Text="Save" BackColor="#B96398" ForeColor="White" Width="100px" />
                        <asp:Button CssClass="btn" ID="btnReset" runat="server" Text="Reset" BackColor="#1F5EC5" ForeColor="White" Width="100px" />
                    </div>

                </div>
            </div>
        </div>
    </div>
</asp:Content>
