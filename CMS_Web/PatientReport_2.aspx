<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PatientReport_2.aspx.cs" Inherits="CMS_Web.PatientReport_2" %>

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
            <asp:Label ID="lblPReport" runat="server" Text="PATIENT RECORD" CssClass="HeadingLabel"></asp:Label>
        </div>
        <div class="row mb-2">
            <div class="col-lg-8">

                <asp:Label ID="lblTreatment" runat="server" Text="TREATMENT PLAN:" CssClass="sub-heading"></asp:Label>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-8">
                <asp:TextBox ID="txtTreatmentValue" runat="server" CssClass="form-control"></asp:TextBox>

            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-8">
                <asp:Label ID="lblPlan" runat="server" Text="TREATMENT DONE:" CssClass="sub-heading"></asp:Label>
                <table class="table table-bordered">

                    <tr>
                        <th>
                            <asp:Label ID="lblDate" runat="server" Text="Date:"></asp:Label></th>
                        <th>
                            <asp:Label ID="lblTreatmentName" runat="server" Text="Treatment done:"></asp:Label></th>
                    </tr>

                    <tr>
                        <td class="blank-row"></td>
                        <td class="blank-row"></td>
                    </tr>
                    <tr>
                        <td class="blank-row"></td>
                        <td class="blank-row"></td>
                    </tr>
                    <tr>
                        <td class="blank-row"></td>
                        <td class="blank-row"></td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-8">
                <asp:Label ID="lblFurther" runat="server" Text="FURTHER TREATMENT ADVISED:" CssClass="sub-heading"></asp:Label>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-lg-8">
                <asp:TextBox ID="txtFurther" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
            </div>
        </div>
    </div>
</asp:Content>
