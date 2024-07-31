<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddPatients.aspx.cs" Inherits="CMS_Web.AddPatients" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=PatientGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblPatient" runat="server" Text="ADD PATIENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <asp:Label ID="lblPatientInfo" runat="server" Text="Patient Information" CssClass="sub-heading" Style="font-size: 20px;"></asp:Label>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="First Name<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss" placeholder="Enter First name"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblMName" runat="server" Text="Middle Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtMName" runat="server" CssClass="form-control textboxCss" placeholder="Enter Middle name"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblLName" runat="server" Text="Last Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss" placeholder="Enter Last name"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblGender" runat="server" Text="Gender:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="gender" />
                        <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="gender" />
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
                    <div class="col-lg-2">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact Number:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblBirthDate" runat="server" Text="Birth Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtBirthDate" runat="server" TextMode="Date" CssClass="form-control textboxCss" AutoPostBack="True" OnTextChanged="txtBirthDate_TextChanged"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblAge" runat="server" Text="Age:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAge" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-6">
                        <asp:Label ID="lblAllergies" runat="server" Text="Does the patient have allergies?" AssociatedControlID="cbAllergies"></asp:Label>
                        <asp:CheckBox ID="cbAllergies" runat="server" CssClass="ml-2 mt-1" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblProfession" runat="server" Text="Profession/Job:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtProfession" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblIdentification" runat="server" Text="Identification No:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtIdentification" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">

                    <div class="col-lg-2">
                        <asp:Label ID="lblCountry" runat="server" Text="Country"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddCountry" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddCountry_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblState" runat="server" Text="State:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddState" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddState_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblCity" runat="server" Text="City:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddCity" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" Rows="5" Columns="30" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>

                </div>

                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblemergency" runat="server" Text="In case of Emergency" CssClass="sub-heading" Style="font-size: 20px;"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblName" runat="server" Text="Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblENumber" runat="server" Text="Contact Number:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtENumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtENumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAbout" runat="server" Text="How did you hear about us?"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddAbout" runat="server" data-toggle="dropdown" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="row text-end mb-2">
                    <div class="col-lg">

                        <asp:Button ID="btnSave" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSave_Click" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />
                    </div>
                </div>

            </div>
        </div>
        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="PatientGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="PatientID"
                OnRowEditing="PatientGridView_RowEditing" OnRowCancelingEdit="PatientGridView_RowCancelingEdit" OnRowDeleting="PatientGridView_RowDeleting" OnRowUpdating="PatientGridView_RowUpdating" AutoGenerateColumns="False" Width="100%">
                <Columns>
                    <asp:TemplateField HeaderText="Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridFName" runat="server" Text='<%# Bind("FirstName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridFName" runat="server" Text='<%# Bind("FirstName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Email">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridEmail" runat="server" Text='<%# Bind("Email") %>'></asp:TextBox>

                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridEmail" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Contact No">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:TextBox>

                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Created by">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtCreated" runat="server" Text='<%# Bind("CreatedBy") %>' Enabled="False"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblcreated" runat="server" Text='<%# Bind("CreatedBy") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Created Date">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtcreatedDate" runat="server" Text='<%# Bind("CreatedDate") %>' Enabled="False"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedDate" runat="server" Text='<%# Bind("CreatedDate") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UpdatedDate">
                        <EditItemTemplate>
                            <asp:TextBox runat="server" ID="txtGridUdate" Text='<%#Bind("UpdatedDate") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblGridUdate" Text='<%#Bind("UpdatedDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <EditItemTemplate>
                            <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit">Edit</asp:LinkButton>
                            &nbsp;|&nbsp;
    <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>
                            &nbsp;&nbsp;
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />

            </asp:GridView>
        </div>
    </div>
</asp:Content>
