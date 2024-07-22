<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddPatients.aspx.cs" Inherits="CMS_Web.AddPatients" %>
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
            <asp:Label ID="lblPatient" runat="server" Text="ADD PATIENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <asp:Label ID="lblPatientInfo" runat="server" Text="Patient Information" Style="font-size: 20px;"></asp:Label>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblFName" runat="server" Text="First Name<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss" placeholder="Enter First name"></asp:TextBox>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblMName" runat="server" Text="Middle Name:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblAllergies" runat="server" Text="Does the patient have allergies?" AssociatedControlID="cbAllergies"></asp:Label>
                        <asp:CheckBox ID="cbAllergies" runat="server" CssClass="ml-2 mt-1" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtMName" runat="server" CssClass="form-control textboxCss" placeholder="Enter Middle name"></asp:TextBox>
                    </div>
                    <div class="col-lg-6">
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblLName" runat="server" Text="Last Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblProfession" runat="server" Text="Profession/Job:"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss" placeholder="Enter Last name"></asp:TextBox>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtProfession" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblBirthDate" runat="server" Text="Birth Date:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblIdentification" runat="server" Text="Identification No:"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtBirthDate" runat="server" TextMode="Date" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtIdentification" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblGender" runat="server" Text="Gender:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblemergency" runat="server" Text="In case of Emergency" Style="font-size: 20px;"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="gender" />
                        <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="gender" />
                    </div>
                    <div class="col-lg-6">
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" ErrorMessage="Please enter a valid email address." Display="Dynamic"> </asp:RegularExpressionValidator>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact Number:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblENumber" runat="server" Text="Contact Number:"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtENumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtENumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblAbout" runat="server" Text="How did you hear about us?"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="5" Columns="30" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-6">
                        <asp:DropDownList ID="ddAbout" runat="server" data-toggle="dropdown" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2 center">
                    
                        <asp:Button ID="btnSave" runat="server" Text="Save & Continue" class="form-group btnStyle" BorderColor="#028E8E" Width="100px" />

                </div>

            </div>
        </div>
    </div>
</asp:Content>
