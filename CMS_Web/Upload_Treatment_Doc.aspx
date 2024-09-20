<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Upload_Treatment_Doc.aspx.cs" Inherits="CMS_Web.Upload_Treatment_Doc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblTreatment" runat="server" Text="ADD MEDICAL REPORT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDType" runat="server" Text="Document Type:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddDType" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server" AutoPostBack="false" OnChange="dropdownChanged()">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-3">
                        <asp:RadioButton ID="rbExistingFolder" GroupName="folderOption" Text="ExistingFolder" Checked="true" runat="server" AutoPostBack="false" />
                    </div>
                    <div class="col-lg-3">
                        <asp:RadioButton ID="rbNewFolder" GroupName="folderOption" Text="NewFolder" runat="server" AutoPostBack="false" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDocName" runat="server" Text="Medical Document Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDocName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-3">
                        <asp:DropDownList ID="ddExistingFolder" CssClass="form-control form-select textboxCss" runat="server">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-3">

                        <asp:TextBox ID="txtNewFolder" CssClass="form-control textboxCss" runat="server"></asp:TextBox>
                        <asp:Label ID="lblErrorMessage" CssClass="text-danger" runat="server" Visible="false"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAttachedReport" runat="server" Text="Attached Report:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:FileUpload ID="fileUplaodAttached" runat="server" CssClass="form-control" AllowMultiple="true" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDocDate" runat="server" Text="Document Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDocDate" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col">
                        <asp:Button ID="btnSaveModal" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSaveModal_Click" />
                        &nbsp;&nbsp;
                       <asp:Button ID="btnBackToTreatment" runat="server" Text="Back to Treatment" class="form-group btnStyle" OnClick="btnBackToTreatment_Click"/>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
