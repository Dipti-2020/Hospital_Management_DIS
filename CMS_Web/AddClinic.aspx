<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddClinic.aspx.cs" Inherits="CMS_Web.AddClinic" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <%--<script src="Scripts/DataTables/jquery.dataTables.min.js"></script>--%>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=ClinicGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Page Title -->
    <h3 class="mb-4 text-center text-primary fw-semibold border-bottom pb-2">
    <i class="fas fa-plus-circle me-2 text-success"></i>Add Clinic
</h3>


    <!-- Form Card -->
    <div class="card shadow-sm border-0 mb-4">
        <div class="card-body">
            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label">Clinic Title<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtCName" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
    <label class="form-label">Clinic Branch<span class="text-danger">*</span></label>
    <asp:TextBox ID="txtBranchName" runat="server" CssClass="form-control" />
</div>
                              

                <div class="col-md-6">
                   <label class="form-label">Select Country<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddCountry" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddCountry_SelectedIndexChanged1">
                    </asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">State<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddState" runat="server" CssClass="form-select"
                        AutoPostBack="true" OnSelectedIndexChanged="ddState_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>

                <div class="col-md-6">
                    <label class="form-label">City<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddCity" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
                 <div class="col-md-6">
     <label class="form-label">Phone Number<span class="text-danger">*</span></label>
     <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control" MaxLength="10" TextMode="Number" />
     <asp:RegularExpressionValidator ID="revNumber" runat="server"
         ControlToValidate="txtNumber"
         ErrorMessage="Enter a valid 10-digit mobile number."
         ValidationExpression="^\d{10}$"
         Display="Dynamic"
         ForeColor="Red" />
 </div>
                <div class="col-md-6">
                    <label class="form-label">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
                </div>

                <div class="col-md-12 text-end pt-3">
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Save"
                        CssClass="btn btn-success me-2"
                        OnClick="btnSubmit_Click"
                        OnClientClick="return confirmAction('save');" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                        CssClass="btn btn-secondary"
                        OnClick="btnCancel_Click"
                        OnClientClick="return confirmAction('cancel');" />
                </div>
            </div>
        </div>
    </div>

    <!-- Grid View -->
    <div class="card shadow-sm border-0 mb-4">
    <div class="card-header bg-gradient bg-primary text-white fw-semibold">
        <i class="fas fa-clinic-medical me-2"></i>Registered Clinic Branches
    </div>
    <div class="card-body">
        <asp:GridView ID="ClinicGridView" runat="server" CssClass="table table-hover align-middle"
            AutoGenerateColumns="False"
            DataKeyNames="ClinicID"
            OnRowCommand="ClinicGridView_RowCommand">
            <Columns>
                <asp:BoundField DataField="ClinicName" HeaderText="Clinic Title" />

                <asp:BoundField DataField="ContactNumber" HeaderText="Phone Number" />
                <asp:BoundField DataField="Address" HeaderText="Address" />

                <asp:TemplateField HeaderText="Manage">
                    <ItemTemplate>
                        <div class="d-flex justify-content-center gap-2">
                            <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-info text-white" CommandName="View" CommandArgument='<%# Eval("ClinicID") %>' ToolTip="View">
                                <i class="fas fa-eye"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-warning text-dark" CommandName="EditInfo" CommandArgument='<%# Eval("ClinicID") %>' ToolTip="Edit">
                                <i class="fas fa-edit"></i>
                            </asp:LinkButton>
                            <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger" CommandName="DeleteInfo" CommandArgument='<%# Eval("ClinicID") %>' ToolTip="Delete" OnClientClick="return confirm('Are you sure you want to delete this clinic?');">
                                <i class="fas fa-trash-alt"></i>
                            </asp:LinkButton>
                        </div>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

            <HeaderStyle CssClass="table-light text-primary text-uppercase" />
            <RowStyle CssClass="align-middle" />
        </asp:GridView>
    </div>
</div>

</asp:Content>