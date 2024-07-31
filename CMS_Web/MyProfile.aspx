<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="MyProfile.aspx.cs" Inherits="CMS_Web.MyProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
<link href="Css/CommonCss.css" rel="stylesheet" />
<link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
<script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
<script src="Scripts/jquery-3.4.1.min.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3 ">
        <div class="row">
            <asp:Label ID="lblProfile" runat="server" Text="MY PROFILE" CssClass="HeadingLabel"></asp:Label>
            <div class="row mt-3 align-items-baseline">
                <div class="col-8">
                    <h5 class="sub-heading">BASIC INFORMATION</h5>
                </div>
                <div class="col-4 text-end">
                    <asp:Button ID="btnSave" class="form-group btnStyle" runat="server" Text="EDIT" BorderColor="#028E8E" />
                </div>
            </div>
            <div class="card p-2 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblid" runat="server" Text="Doctor ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocId" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblclinic" runat="server" Text="Clinic Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="CName" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEmail" runat="server" Text="Email ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="emailid" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblBranch" runat="server" Text="Branch Location:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="BLocation" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="First Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocFName" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblLName" runat="server" Text="Last Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocLName" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblLicense" runat="server" Text="License No:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocLicense" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDegree" runat="server" Text="Degree:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocDegree" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblContact" runat="server" Text="Contact No.:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocContact" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
