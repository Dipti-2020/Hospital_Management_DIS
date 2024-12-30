<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddTreatmentDetails.aspx.cs" Inherits="CMS_Web.AddTreatmentDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        $(document).ready(function () {
            // Initialize DataTable
            $('#<%=TreatmentDetailsGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblTreatment" runat="server" Text="TREATMENT PROCEDURE" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAId" runat="server" Text="Appointment ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtAId" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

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
                        <asp:Label ID="lblPName" runat="server" Text="Patient Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtPName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblTPlan" runat="server" Text="Treatment Plan:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddTreatment" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDCharge" runat="server" Text="Doctor Charges:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDCharge" runat="server" TextMode="Number" CssClass="form-control textboxCss" AutoPostBack="true" OnTextChanged="txtDCharge_TextChanged"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblTCharges" runat="server" Text="Treatment Charges:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTCharges" runat="server" TextMode="Number" CssClass="form-control textboxCss" AutoPostBack="true" OnTextChanged="txtTCharges_TextChanged"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblTax" runat="server" Text="Tax%:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTax" runat="server" CssClass="form-control textboxCss" AutoPostBack="true" OnTextChanged="txtTax_TextChanged"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblTotal" runat="server" Text="Total Amount:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTotalAmt" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblStatus" runat="server" Text="Treatment Status:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddStatus" CssClass="form-control form-select ddStyle" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDates" runat="server" Text="Re-Visit Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDates" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <%--<div class="col-lg-2">
                        <asp:Label ID="lblNotes" runat="server" Text="Treatment Description:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="5" Columns="30" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>--%>
                    <div class="col-lg-2">

                        <asp:Label ID="lblMNotes" runat="server" Text="Further Treatment:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtMNotes" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="30" Columns="5"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-12 text-end">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                        <%--<asp:Button ID="btnUpload" runat="server" Text="Upload Document" class="form-group btnStyle" BorderColor="#028E8E" Width="150px" OnClick="btnUpload_Click" />--%>
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" OnClientClick="return confirmAction('save');" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" />
                    </div>

                </div>
            </div>
        </div>
        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="TreatmentDetailsGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="TreatmentDetailsID"
                Width="100%" AutoGenerateColumns="false" OnRowCommand="TreatmentDetailsGridView_RowCommand" OnRowDeleting="TreatmentDetailsGridView_RowDeleting">
                <Columns>
                    <asp:TemplateField HeaderText="Patient Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridPName" runat="server" Text='<%# Bind("PatientName") %>' ReadOnly="true"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Doctor Charges">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridDCharge" runat="server" Text='<%# Bind("DoctorCharges") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridDCharge" runat="server" Text='<%# Bind("DoctorCharges") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Treatment Charges">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridTCharges" runat="server" Text='<%# Bind("TreatmentCharges") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridTCharges" runat="server" Text='<%# Bind("TreatmentCharges") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Total Charges">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridCharges" runat="server" Text='<%# Bind("TotalAmount") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridCharges" runat="server" Text='<%# Bind("TotalAmount") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Treatment Plan">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridplan" runat="server" Text='<%# Bind("TreatmentPlanName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridplan" runat="server" Text='<%# Bind("TreatmentPlanName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
                        <EditItemTemplate>
                            <%--<asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>--%>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("TreatmentDetailsID") %>'>View</asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditInfo" CommandArgument='<%# Eval("TreatmentDetailsID") %>'>Edit</asp:LinkButton>
                            <%--&nbsp;|&nbsp;
                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>
                            &nbsp;&nbsp;--%>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Add Treatment Desc">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnDesc" runat="server"
                                CommandName="TreatmentDesc"
                                CommandArgument='<%# Eval("TreatmentDetailsID") %>' OnClick="btnDesc_Click">
             Treatment Desc</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Payment Screen">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnPaymentDetails" runat="server"
                                CommandName="PaymentStatus"
                                CommandArgument='<%# Eval("TreatmentDetailsID") %>'
                                OnClick="btnPaymentDetails_Click">
                                Payment Status</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
