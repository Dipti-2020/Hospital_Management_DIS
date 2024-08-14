<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddTreatmentDetails.aspx.cs" Inherits="CMS_Web.AddTreatmentDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=TreatmentDetailsGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });

    </script>

      <script type="text/javascript">
        document.addEventListener("DOMContentLoaded", function () {
            var docModal = document.getElementById('docModal');
            docModal.addEventListener('show.bs.modal', function (event) {
                var button = event.relatedTarget;
                var fileUrl = button.getAttribute('data-url');
                var iframe = docModal.querySelector('#docFrame');
                iframe.src = fileUrl;
            });
        });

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
                        <asp:Label ID="lblTPlan" runat="server" Text="Treatment Plan:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddTreatment" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDCharge" runat="server" Text="Doctor Charges:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDCharge" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblTCharges" runat="server" Text="Treatment Charges:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTCharges" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblNotes" runat="server" Text="Notes:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNotes" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblStatus" runat="server" Text="Treatment Status:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddStatus" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">

                        <asp:Label ID="lblMNotes" runat="server" Text="Medication Notes:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtMNotes" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="30" Columns="5"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDates" runat="server" Text="Re-Visit Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDates" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <%--<div class="row mb-2">
                    <div class="col-lg-12">
                        <asp:Literal ID="litFileLinks" runat="server"></asp:Literal>
                    </div>
                </div>--%>
                <div class="row overflow-auto">
                    <div class="col-lg-12 text-end">
                        <button type="button" class="form-group btnStyle mb-2 me-2" data-bs-toggle="modal" data-bs-target="#report" style="width: 150px">Upload Document</button>
                        <button type="button" class="form-group btnStyle mb-2 me-2" data-bs-toggle="modal" data-bs-target="#viewreport" style="width: 150px">View Document</button>
                        <asp:Button ID="btnSubmit" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />
                    </div>
                    <div class="modal fade" id="report" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="staticBackdropLabel">ADD MEDICAL REPORT</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <div class="row mb-2">
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblDocName" runat="server" Text="Medical Document Name:"></asp:Label>
                                        </div>
                                        <div class="col-lg-4">
                                            <asp:TextBox ID="txtDocName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                                        </div>
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblDocDate" runat="server" Text="Document Date:"></asp:Label>
                                        </div>
                                        <div class="col-lg-4">
                                            <asp:TextBox ID="txtDocDate" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row mb-2">
                                        <div class="col-lg-2">
                                            <asp:Label ID="lblAttachedReport" runat="server" Text="Attached Report:"></asp:Label>
                                        </div>
                                        <%--<div class="col-lg-2">
                                            <asp:TextBox ID="txtAttachedReport" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                                        </div>--%>
                                        <div class="col-lg-4">
                                            <asp:FileUpload ID="fileUplaodAttached" runat="server" CssClass="form-control" AllowMultiple="true" />
                                            <%--<input type="file" id="fileUploadAttached" name="fileUploadAttached" multiple />--%>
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
                    </div>
                    <div class="modal fade" id="viewreport" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="viewReportModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-lg">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="viewReportModalLabel">View Documents</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <asp:Literal ID="litFileLinks" runat="server"></asp:Literal>
                                </div>
                                <div class="modal-footer">
                                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="TreatmentDetailsGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="TreatmentDetailsID"
                Width="100%" AutoGenerateColumns="false" OnRowCommand="GridView1_RowCommand">
                <Columns>
                    <asp:TemplateField HeaderText="Patient Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:TemplateField HeaderText="Doctor Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridDName" runat="server" Text='<%# Bind("DoctorName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridDName" runat="server" Text='<%# Bind("DoctorName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Treatment Plan">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridTPlan" runat="server" Text='<%# Bind("TreatmentPlan") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridTPlan" runat="server" Text='<%# Bind("TreatmentPlan") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Attached Document">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkDownload" runat="server" CommandName="Download" CommandArgument='<%# Eval("DocumentLink") %>' Text="Download" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%--<asp:TemplateField HeaderText="Notes">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridNotes" runat="server" Text='<%# Bind("Notes") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridNotes" runat="server" Text='<%# Bind("Notes") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Total Charges">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridCharges" runat="server" Text='<%# Bind("TotalCharges") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridCharges" runat="server" Text='<%# Bind("TotalCharges") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Action">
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
                    <asp:TemplateField HeaderText="Go to Payment Screen">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnPaymentDetails" runat="server"
                                CommandName="PaymentStatus"
                                CommandArgument='<%# Eval("TreatmentDetailsID") %>'
                                OnClick="btnPaymentDetails_Click">Payment Status</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
                       <div class="modal fade" id="docModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="docModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="docModalLabel">Document View</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <iframe id="docFrame" src="" style="width: 100%; height: 600px;" frameborder="0"></iframe>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
