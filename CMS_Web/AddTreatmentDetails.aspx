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

            <%--// Handle button click to show modal
            $(document).on('click', '.btn-view', function (e) {
                e.preventDefault();
                var fileUrl = $(this).data('url');
                $('#docIframe').attr('src', fileUrl);
                $('#docModal').modal('show');
            });

            // Toggle folder fields
            const rbExistingFolder = $('#<%= rbExistingFolder.ClientID %>');
            const rbNewFolder = $('#<%= rbNewFolder.ClientID %>');
            const ddExistingFolder = $('#<%= ddExistingFolder.ClientID %>');
            const txtNewFolder = $('#<%= txtNewFolder.ClientID %>');

            function toggleFolderFields() {
                if (rbExistingFolder.is(':checked')) {
                    ddExistingFolder.show();
                    txtNewFolder.hide();
                } else if (rbNewFolder.is(':checked')) {
                    ddExistingFolder.hide();
                    txtNewFolder.show();
                }
            }
            toggleFolderFields();
            rbExistingFolder.change(toggleFolderFields);
            rbNewFolder.change(toggleFolderFields);
        });
        function dropdownChanged() {
            // Handle the dropdown change event without postback
            var selectedValue = document.getElementById('<%= ddDType.ClientID %>').value;
            console.log('Selected Value:', selectedValue);

            // Optionally, perform AJAX calls to update data without refreshing the page
        }--%>
        <%--function confirmAction(action) {
            var errorLabel = document.getElementById('<%= lblError.ClientID %>');
            if (errorLabel && errorLabel.style.display !== 'none') {
                return true;  // Allow action if error label is visible
            }

            // Show confirmation dialog only if there are no errors
            return confirm('Are you sure you want to ' + action + '?');
        }--%>
    </script>

    <%--<style>
        body, .modal-title, .modal-body {
            font-family: 'Open Sans', sans-serif;
        }

        .modal-title {
            font-weight: bold;
            font-size: 16px;
            color: #dd449b;
            background-color: #dd449b;
            color: white;
        }

        .modal-header {
            background-color: #dd449b; /* Background color for the header */
            color: white; /* Text color for the header */
            padding: 15px;
        }
    </style>--%>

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
                        <asp:TextBox ID="txtDCharge" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblTCharges" runat="server" Text="Treatment Charges:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTCharges" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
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
                    <div class="col-lg-2">
                        <asp:Label ID="lblNotes" runat="server" Text="Clinical Examination:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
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
                        <%--<button type="button" id="btnUploadDocument" class="form-group btnStyle mb-2 me-2" data-bs-toggle="modal" data-bs-target="#report" style="width: 150px">Upload Document</button>--%>
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" OnClientClick="return confirmAction('save');" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" />
                    </div>
                   <%-- <div class="modal fade" id="report" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                        <div class="modal-dialog modal-xl">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">ADD MEDICAL REPORT </h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <div class="row mb-2">
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblDType" runat="server" Text="Document Type:"></asp:Label>
                                        </div>
                                        <div class="col-lg-4">
                                            <asp:DropDownList ID="ddDType" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:RadioButton ID="rbExistingFolder" GroupName="folderOption" Text="ExistingFolder" Checked="true" runat="server" AutoPostBack="false" />
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:RadioButton ID="rbNewFolder" GroupName="folderOption" Text="NewFolder" runat="server" AutoPostBack="false" />
                                        </div>
                                    </div>
                                    <div class="row mb-2">
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblDocName" runat="server" Text="Medical Document Name:"></asp:Label>
                                        </div>
                                        <div class="col-lg-4">
                                            <asp:TextBox ID="txtDocName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-3">
                                            <asp:DropDownList ID="ddExistingFolder" CssClass="form-control form-select textboxCss" runat="server">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-lg-3">

                                            <asp:TextBox ID="txtNewFolder" CssClass="form-control textboxCss" runat="server"></asp:TextBox>
                                            <asp:Label ID="lblErrorMessage" CssClass="text-danger" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                    <div class="row mb-2">
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblAttachedReport" runat="server" Text="Attached Report:"></asp:Label>
                                        </div>
                                        <div class="col-lg-4">
                                            <asp:FileUpload ID="fileUplaodAttached" runat="server" CssClass="form-control" AllowMultiple="true" />
                                        </div>
                                    </div>
                                    <div class="row mb-2">
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblDocDate" runat="server" Text="Document Date:"></asp:Label>
                                        </div>
                                        <div class="col-lg-4">
                                            <asp:TextBox ID="txtDocDate" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer">
                                    <div class="row mb-2">
                                        <div class="col-lg text-end">
                                            <asp:Button ID="btnSaveModal" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSaveModal_Click" />
                                            &nbsp;&nbsp;
                                            <asp:Button ID="btnCancelModal" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancelModal_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>--%>
                    <%--<div class="modal fade" id="viewreport" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="viewReportModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="viewReportModalLabel">View Documents</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <div class="row mb-2">
                                    </div>
                                    <asp:Literal ID="litFileLinks" runat="server"></asp:Literal>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>--%>
                    <%--<div class="modal fade" id="docModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="docModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="docModalLabel">Document View</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">

                                    <iframe id="docIframe" src="" style="width: 100%; height: 600px;" frameborder="0"></iframe>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>--%>
                <%--<div class="row mb-2">
                    <asp:Label ID="lblViewFolder" runat="server" Text="VIEW FOLDER DETAILS:-" CssClass="sub-heading"></asp:Label>
                </div>--%>
                <%--<div class="row mb-2 align-items-center">
                    <div class="col-lg-2">
                        <asp:Label ID="lblVDocType" runat="server" Text="Document Type:"></asp:Label>
                    </div>
                    <div class="col-lg-3">
                        <asp:DropDownList ID="ddVDocType" CssClass="form-control form-select textboxCss" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddVDocType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblVFolder" runat="server" Text="Folder Name:"></asp:Label>
                    </div>
                    <div class="col-lg-3">
                        <asp:DropDownList ID="ddVFolder" CssClass="form-control form-select textboxCss" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddVFolder_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <button type="button" class="form-group btnStyle mb-2 me-2" data-bs-toggle="modal" data-bs-target="#viewreport" style="width: 150px">View Document</button>
                    </div>
                </div>--%>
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
                    <asp:TemplateField HeaderText="Payment Screen">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnPaymentDetails" runat="server"
                                CommandName="PaymentStatus"
                                CommandArgument='<%# Eval("TreatmentDetailsID") %>'
                                OnClick="btnPaymentDetails_Click">Payment Status</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
