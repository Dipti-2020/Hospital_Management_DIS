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
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const birthDateInput = document.getElementById('txtBirthDate');
            const ageInput = document.getElementById('txtAge');

            function calculateAge(birthDate) {
                const today = new Date();
                const birthDateObj = new Date(birthDate);
                let age = today.getFullYear() - birthDateObj.getFullYear();
                const monthDifference = today.getMonth() - birthDateObj.getMonth();

                if (monthDifference < 0 || (monthDifference === 0 && today.getDate() < birthDateObj.getDate())) {
                    age--;
                }
                return age;
            }

            function updateAge() {
                if (birthDateInput.value) {
                    const age = calculateAge(birthDateInput.value);
                    ageInput.value = age;
                }
            }
            //birthDateInput.addEventListener('change', updateAge);

        });
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblPatient" runat="server" Text="ADD PATIENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <asp:Label ID="lblPatientInfo" runat="server" Text="Patient Information" CssClass="sub-heading"></asp:Label>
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
                        <asp:Label ID="lblLName" runat="server" Text="Last Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss" placeholder="Enter Last name"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblGender" runat="server" Text="Gender:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddGender" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                        <%--<asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="gender" />
                        <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="gender" />--%>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEmail" runat="server" Text="Email:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$" ErrorMessage="Please enter a valid email address." Display="Dynamic" ForeColor="Red"> </asp:RegularExpressionValidator>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact Number:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNumber" runat="server" TextMode="Number" CssClass="form-control textboxCss" MaxLength="10"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblBirthDate" runat="server" Text="Birth Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtBirthDate" runat="server" TextMode="Date" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblAge" runat="server" Text="Age:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAge" runat="server" TextMode="Number" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RangeValidator ID="rvAge" runat="server" ControlToValidate="txtAge"
                            MinimumValue="-12" MaximumValue="120" Type="Integer"
                            ErrorMessage="Please enter a valid age"
                            ForeColor="Red" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <%--<div class="col-lg-6">
                        <asp:Label ID="lblAllergies" runat="server" Text="Does the patient have allergies?" AssociatedControlID="cbAllergies"></asp:Label>
                        <asp:CheckBox ID="cbAllergies" runat="server" CssClass="ml-2 mt-1" />
                    </div>--%>
                    <div class="col-lg-2">
                        <asp:Label ID="lblMarital" runat="server" Text="Marital Status:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddMarital" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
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
                        <asp:Label ID="lblCountry" runat="server" Text="Country:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddCountry" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddCountry_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblState" runat="server" Text="State:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddState" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddState_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblCity" runat="server" Text="City:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddCity" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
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
                        <asp:Label ID="lblemergency" runat="server" Text="In case of Emergency" CssClass=" sub-heading"></asp:Label>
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
                        <asp:TextBox ID="txtENumber" runat="server" TextMode="Number" CssClass="form-control textboxCss" MaxLength="10"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtENumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAbout" runat="server" Text="How did you hear about us?"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddAbout" runat="server" data-toggle="dropdown" CssClass="form-control form-select ddStyle"></asp:DropDownList>
                    </div>
                </div>
                <div class="row text-end mb-2">
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                    <div class="col-lg">
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSave_Click" OnClientClick="return confirmAction('save');" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" />
                    </div>
                </div>
            </div>
        </div>
        <div class="row overflow-auto mt-0">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="PatientGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="PatientID"
                Width="100%" AutoGenerateColumns="false" OnRowCommand="PatientGridView_RowCommand">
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
                    <asp:TemplateField HeaderText="Age">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridAge" runat="server" Text='<%# Bind("Age") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridAge" runat="server" Text='<%# Bind("Age") %>'></asp:Label>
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
                    <asp:TemplateField HeaderText="Address">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridAddress" runat="server" Text='<%# Bind("Address") %>'></asp:TextBox>

                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridAddress" runat="server" Text='<%# Bind("Address") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Status">
                        <EditItemTemplate>
                            <%--<asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>--%>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("PatientID") %>'>View</asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditInfo" CommandArgument='<%# Eval("PatientID") %>'>Edit</asp:LinkButton>


                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Consent Report">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnConsentForm" runat="server"
                                CommandName="ConsentReport" OnClick="btnConsentForm_Click"
                                CommandArgument='<%# Eval("PatientID") %>'>
            
        Add Consent Report</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />

            </asp:GridView>
        </div>
    </div>
</asp:Content>
