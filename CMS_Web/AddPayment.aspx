<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddPayment.aspx.cs" Inherits="CMS_Web.AddPayment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=PaymentGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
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
            <asp:Label ID="lblPayment" runat="server" Text="ADD PAYMENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblTreatment" runat="server" Text="TreatmentDetails ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTreatment" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblAId" runat="server" Text="Appointment ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAId" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblPName" runat="server" Text="Patient Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtPName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDName" runat="server" Text="Doctor Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblTPlan" runat="server" Text="Treatment Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTPlan" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblPType" runat="server" Text="Payment Type:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddPType" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddPType_SelectedIndexChanged">
                            <asp:ListItem Text="Select Payment Type"></asp:ListItem>
                            <asp:ListItem Text="Full Payment"></asp:ListItem>
                            <asp:ListItem Text="Installment"></asp:ListItem>
                            <asp:ListItem Text="Partial Payment"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblPMethod" runat="server" Text="Payment Method:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddPMethod" CssClass="form-control form-select ddStyle" data-toggle="dropdown" AutoPostBack="true" OnSelectedIndexChanged="ddPMethod_SelectedIndexChanged" runat="server">
                            <asp:ListItem Text="Select Payment Method"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblAmount" runat="server" Text="Amount to be paid:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAmount" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>

                </div>
                <div class="row mb-2">
                    <%--<div class="col-lg-2">
                        <asp:Label ID="lblTax" runat="server" Text="Tax%:"></asp:Label>
                    </div>
                    <div class="col-lg-1">
                        <asp:TextBox ID="txtTax" runat="server" CssClass="form-control textboxCss" AutoPostBack="true" OnTextChanged="txtTax_TextChanged"></asp:TextBox>
                    </div>
                    <%--<div class="col-lg-2">
                        <asp:Label ID="lblTaxAmt" runat="server" Text="Tax Amount:"></asp:Label>
                    </div>--%>
                    <%--<div class="col-lg-3">
                        <asp:TextBox ID="txtTaxAmt" runat="server" CssClass="form-control textboxCss" AutoPostBack="true" OnTextChanged="txtTaxAmt_TextChanged"></asp:TextBox>
                    </div>--%>
                    <div class="col-lg-2">
                        <asp:Label ID="lblInstallmentAmount" runat="server" Text="Paid Amount:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtInstallmentAmount" runat="server" TextMode="Number" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDate" runat="server" Text="Date of Payment:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDate" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblTransactionNo" runat="server" Text="Transaction No:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTransactionNo" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblRemarks" runat="server" Text="Remarks:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="5" Columns="30"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblPlanName" runat="server" Text="Installment Plan:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddPlanName" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                            <asp:ListItem Text="Select Plan Name"></asp:ListItem>
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg text-end">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSave_Click" OnClientClick="return confirmAction('save');" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" />
                    </div>
                </div>
            </div>

        </div>

        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="PaymentGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="PaymentID"
                AutoGenerateColumns="False" OnRowCommand="PaymentGridView_RowCommand" Width="100%" OnRowDeleting="PaymentGridView_RowDeleting">
                <Columns>

                    <asp:TemplateField HeaderText="Patient Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Treatment Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridTName" runat="server" Text='<%# Bind("TreatmentPlanName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridTName" runat="server" Text='<%# Bind("TreatmentPlanName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Payment Type">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridType" runat="server" Text='<%# Bind("PaymentType") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridType" runat="server" Text='<%# Bind("PaymentType") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="EMI">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridEMI" runat="server" Text='<%# Bind("InstallmentPlan") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridEMI" runat="server" Text='<%# Bind("InstallmentPlan") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount to be paid">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridAPaid" runat="server" Text='<%# Bind("TotalAmount") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridAPaid" runat="server" Text='<%# Bind("TotalAmount") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Amount Paid">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridPaid" runat="server" Text='<%# Bind("AmountPaid") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridPaid" runat="server" Text='<%# Bind("AmountPaid") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Balance">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridPending" runat="server" Text='<%# Bind("BalanceAmount") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridPending" runat="server" Text='<%# Bind("BalanceAmount") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <EditItemTemplate>
                            <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("PaymentID") %>'>View</asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Change" CommandArgument='<%# Eval("PaymentID") %>'>Edit</asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');">Delete</asp:LinkButton>
                            &nbsp;&nbsp;
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Receipt">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnGenerateReceipt" runat="server"
                                CommandName="GenerateReceipt"
                                CommandArgument='<%# Eval("PaymentID") %>'>Receipt</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>

                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />

            </asp:GridView>
        </div>
    </div>
</asp:Content>
