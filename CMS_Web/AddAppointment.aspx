<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddAppointment.aspx.cs" Inherits="CMS_Web.AddAppointment" %>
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
        <asp:Label ID="lblAppoinment" runat="server" Text="ADD APPOINMENT" CssClass="HeadingLabel"></asp:Label>
        <div class="card p-3 border-0">
            <div class="row mb-2">
                <asp:Label ID="lblNewPatientInfo" runat="server" Text="Patient Information" Style="font-size: 20px;"></asp:Label>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblFName" runat="server" Text="First Name:<span style='color:red'>*</span>"></asp:Label>
                </div>
                </div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblLName" runat="server" Text="Last Name:<span style='color:red'>*</span>"></asp:Label>
                </div>
                </div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblGender" runat="server" Text="Gender<span style='color:red'>*</span>"></asp:Label>
                </div>
             </div>
            <div class="row mb-2">
                <div class="col-lg-6">
                    <asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="gender" />
                    <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="gender" />
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblNumber" runat="server" Text="Contact No."></asp:Label>
                </div>
                </div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <span style="font-size: 20px;">📅</span> 
                    <asp:Label ID="lblDetails" runat="server" Text="Appointment Details"></asp:Label>
                </div>
                
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label>
                </div>
                </div><div class="row mb-2">
                <div class="col-lg-4">
                    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblStartTime" runat="server" Text="Start Time"></asp:Label>
                </div>
                <div class="col-lg-2">
                    <asp:Label ID="lblEndTime" runat="server" Text="End Time"></asp:Label>
                    
                </div>
                </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:TextBox ID="txtStartTime" runat="server" TextMode="Time" CssClass="form-control textboxCss"></asp:TextBox>                </div>
                <div class="col-lg-2">
                    <asp:TextBox ID="txtEndTime" runat="server" TextMode="Time" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
                </div>
                </div><div class="row mb-2">
                <div class="col-lg-4">
                    <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-2">
                    <asp:Label ID="lblDentist" runat="server" Text="Dentist In-charge"></asp:Label>
                </div>
                </div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <asp:DropDownList ID="ddDentist" runat="server" data-toggle="dropdown" CssClass="form-select"></asp:DropDownList>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-6">
                   <asp:Button ID="btnSave" runat="server" Text="Save Appointment" class="form-group btnStyle" BorderColor="#028E8E" Width="100px" />
                   
               </div>
            </div>
            
        </div>
    </div>
</div>
</asp:Content>
