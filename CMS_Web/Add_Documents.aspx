<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Add_Documents.aspx.cs" Inherits="CMS_Web.Add_Documents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <%--<script>
     $(document).ready(function () {

         $('#<%=DocumentGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
     });

 </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblAppoinment" runat="server" Text="ADD DOCUMENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblPName" runat="server" Text="Patient Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtPName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDName" runat="server" Text="Doctor Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDocName" runat="server" Text="Medical Document Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDocName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDocDate" runat="server" Text="Document Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDocDate" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAttached" runat="server" Text="Attached Report:"></asp:Label>
                    </div>
                    <div class="col-lg-1">
                        <asp:TextBox ID="txtAttached" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-3">
                        <asp:FileUpload ID="fileUplaodAttached" runat="server" CssClass="form-control" AllowMultiple="true" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6 text-end">
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" />
                    </div>
                </div>
            </div>
        </div>


    </div>
</asp:Content>
