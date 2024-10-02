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
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblClinic" runat="server" Text="ADD CLINIC" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-6">
                        <asp:Label ID="lblClinicInfo" runat="server" Text="Clinic Information" CssClass="sub-heading"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblCName" runat="server" Text="Clinic Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtCName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact No:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNumber" runat="server" TextMode="Number" CssClass="form-control textboxCss" MaxLength="10"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblBranchName" runat="server" Text="Branch Location:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtBranchName" runat="server" CssClass="form-control textboxCss" ></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblCountry" runat="server" Text="Country:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                       <asp:DropDownList ID="ddCountry" runat="server" data-toggle="dropdown" CssClass="form-select ddStyle" AutoPostBack="true" OnSelectedIndexChanged="ddCountry_SelectedIndexChanged1"></asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">

                    <div class="col-lg-2">
                        <asp:Label ID="lblState" runat="server" Text="State:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddState" runat="server" data-toggle="dropdown" CssClass="form-select ddStyle" AutoPostBack="true" OnSelectedIndexChanged="ddState_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblCity" runat="server" Text="City:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddCity" runat="server" data-toggle="dropdown" CssClass="form-select ddStyle"></asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2 align-items-end justify-content-end">
                    <div class="col-lg-2 d-flex align-items-start">
                        <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="5" Columns="30" Height="51px"></asp:TextBox>
                    </div>
                    <div class="col-lg text-end">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" OnClientClick="return confirmAction('save');" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" />
                    </div>
                </div>
            </div>
        </div>
        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>
            <asp:GridView ID="ClinicGridView" runat="server" CssClass=" gridStyle p-5 table table-bordered table-striped table-hover" DataKeyNames="ClinicID"
                 AutoGenerateColumns="False" OnRowCommand="ClinicGridView_RowCommand" Width="100%">
                <Columns>
                    <asp:TemplateField HeaderText="Clinic Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridClinic" runat="server" Text='<%# Bind("ClinicName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridClinic" runat="server" Text='<%# Bind("ClinicName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Contact Number">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:TextBox>
                        <asp:RegularExpressionValidator ID="revGridNumber" runat="server" ControlToValidate="txtGridNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>

                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Branch Location">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridBLoc" runat="server" Text='<%# Bind("BranchLocation") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridBLoc" runat="server" Text='<%# Bind("BranchLocation") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Address">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridAddress" runat="server" Text='<%# Bind("Address") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridAddress" runat="server" Text='<%# Bind("Address") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <EditItemTemplate>
                           <%-- <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>--%>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("ClinicID") %>'>View</asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditInfo" CommandArgument='<%# Eval("ClinicID") %>'>Edit</asp:LinkButton>
                           
                    
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />

            </asp:GridView>
        </div>
    </div>
</asp:Content>
