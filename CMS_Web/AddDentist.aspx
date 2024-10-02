<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddDentist.aspx.cs" Inherits="CMS_Web.AddDentist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />

    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <link href="Content/DataTables/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=DentistGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });

    </script>

    <script type="text/javascript">
        // Store the password value before postback
        function savePassword() {
            var passwordField = document.getElementById('<%= txtPass.ClientID %>');
            var hiddenPasswordField = document.getElementById('<%= hiddenPassword.ClientID %>');
            hiddenPasswordField.value = passwordField.value;
        }

        // Restore the password value after postback
        window.onload = function () {
            var passwordField = document.getElementById('<%= txtPass.ClientID %>');
            var hiddenPasswordField = document.getElementById('<%= hiddenPassword.ClientID %>');
            if (hiddenPasswordField.value !== "") {
                passwordField.value = hiddenPasswordField.value;
            }
        }
    </script>
    <script type="text/javascript">
        function confirmAction(action) {
            var errorLabel = document.getElementById('<%= lblError.ClientID %>');
            if (errorLabel && errorLabel.style.display !== 'none') {
                return true;
            }

            // Show confirmation dialog only if there are no errors
            return confirm('Are you sure you want to ' + actionType + '?');
        }
    </script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblDentist" runat="server" Text="ADD DOCTOR" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-6 text-start">
                        <asp:Label ID="lblDoctorInfo" runat="server" Text="Doctor Information" CssClass="sub-heading"></asp:Label>
                    </div>
                    <div class="col-6 text-end">
                        <%--<asp:Label ID="lblAppointment" runat="server" CssClass="icon-label" Text='<i class="fas fa-calendar-plus"></i>'></asp:Label>--%>
                        <asp:LinkButton ID="btnAddAppointment" runat="server" CssClass=" action-button" Width="150px" OnClick="btnAddAppointment_Click">
        Add Appointment
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblCName" runat="server" Text="Clinic Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtCName" runat="server" CssClass="form-control textboxCss" ReadOnly="True"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblBName" runat="server" Text="Branch Location:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddBName" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="First Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblLName" runat="server" Text="Last Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEmail" runat="server" Text="Email:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" ErrorMessage="Please enter a valid email address." Display="Dynamic" ForeColor="Red"> </asp:RegularExpressionValidator>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblPswd" runat="server" Text="Password:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtPass" runat="server" TextMode="Password" CssClass="form-control textboxCss"></asp:TextBox>
                        &nbsp;
                    </div>
                    <input type="hidden" id="hiddenPassword" runat="server" />
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblRole" runat="server" Text="Role:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddRole" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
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
                    <div class="col-lg-2">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact No:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control textboxCss" TextMode="Number" MaxLength="10"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblPhoto" runat="server" Text="Photo:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:FileUpload ID="fileUpload" runat="server" />
                        <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" class="form-group btnStyle" Width="85px" OnClientClick="savePassword()" />
                        <asp:Label ID="lblUploadStatus" runat="server" Text="" ForeColor="Green"></asp:Label>
                        <asp:Label ID="lblPhotoFilePath" runat="server" Text="" Visible="false"></asp:Label>
                        <asp:Label ID="lblPhotoSize" runat="server" Text="Recommended size: 150x150 pixels. File size should be under 100 KB. Accepted formats: JPG, JPEG." ForeColor="Gray" CssClass="mt-2"></asp:Label>
                        <asp:Image ID="imgPreview" runat="server" CssClass="mt-2" Visible="false" />
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblNameAppear" runat="server" Text="Name to appear in Prescription:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNameAppear" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>

                <div class="row text-end mb-2">
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                    <div class="col-lg">
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" OnClientClick="return confirmAction('save');" />
                        &nbsp;&nbsp;
                   <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" />

                    </div>
                </div>
            </div>
        </div>
        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="DentistGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="DoctorID"
                AutoGenerateColumns="False" OnRowCommand="DentistGridView_RowCommand" Width="100%">
                <Columns>

                    <asp:TemplateField HeaderText="First Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridFName" runat="server" Text='<%# Bind("FirstName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridFName" runat="server" Text='<%# Bind("FirstName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Last Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridLName" runat="server" Text='<%# Bind("LastName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridLName" runat="server" Text='<%# Bind("LastName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Email">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridEmail" runat="server" Text='<%# Bind("Email") %>'></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revGridEmail" runat="server" ControlToValidate="txtGridEmail" ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" ErrorMessage="Please enter a valid email address." Display="Dynamic" ForeColor="Red"> </asp:RegularExpressionValidator>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridEmail" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Contact No.">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:TextBox>
                            <asp:RegularExpressionValidator ID="revGridNumber" runat="server" ControlToValidate="txtGridNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Branch">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridBranch" runat="server" Text='<%# Bind("BranchLocation") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridBranch" runat="server" Text='<%# Bind("BranchLocation") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <EditItemTemplate>
                            <%--<asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>--%>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("DoctorID") %>'>View</asp:LinkButton>
                            &nbsp;|&nbsp;
    <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditInfo" CommandArgument='<%# Eval("DoctorID") %>'>Edit</asp:LinkButton>


                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />

            </asp:GridView>
        </div>
    </div>

</asp:Content>
