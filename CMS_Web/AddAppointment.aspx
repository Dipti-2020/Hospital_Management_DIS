<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddAppointment.aspx.cs" Inherits="CMS_Web.AddAppointment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <%--<script src="Scripts/DataTables/jquery.dataTables.min.js"></script>--%>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=AppointmentGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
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
            <asp:Label ID="lblAppoinment" runat="server" Text="ADD APPOINMENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblSearch" runat="server" Text="Search for Patient:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control textboxCss" OnTextChanged="txtSearch_TextChanged" AutoPostBack="true" Placeholder="Search Name or Contact Number" MaxLength="10" TabIndex="1"></asp:TextBox>
<%--                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtSearch" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>--%>
                    </div>
                    <%--<div class="col-lg-1">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" class="form-group btnStyle" OnClick="btnSearch_Click" TabIndex="2" />
                    </div>--%>
                    <div class="col-lg-3">
                        <asp:Label ID="lblShow" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                    <div class="col text-end">
                        <asp:Button ID="btnAddPatient" runat="server" Text="Add New Patient" class="form-group btnStyle" Width="150px" OnClick="btnAddPatient_Click" />
                    </div>

                </div>
                <div class="row mb-2">
                    <%--<asp:Label ID="lblNewPatientInfo" runat="server" Text="Patient Information" CssClass="sub-heading"></asp:Label>--%>
                    <asp:Label ID="lblPatientId" runat="server" Text="" Visible="false"></asp:Label>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="Patient Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <%--<asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>--%>
                        <asp:DropDownList ID="ddPName" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" AutoPostBack="true" OnSelectedIndexChanged="ddPName_SelectedIndexChanged" TabIndex="3"></asp:DropDownList>
                    </div>

                </div>

                <div class="row mb-2">
                    <div class="col-lg-4">
                        <span style="font-size: 20px;">📅</span>
                        <asp:Label ID="lblDetails" runat="server" Text="Appointment Details" CssClass="sub-heading"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDate" runat="server" Text="Date:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="form-control textboxCss" TabIndex="4"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblTreatment" runat="server" Text="Treatment Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddTreatment" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server" TabIndex="7">
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblStartTime" runat="server" Text="Start Time:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:TextBox ID="txtStartTime" runat="server" TextMode="Time" CssClass="form-control textboxCss" TabIndex="5"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:DropDownList ID="ddDuration" runat="server" CssClass="form-control form-select textboxCss" data-toggle="dropdown" TabIndex="6"></asp:DropDownList>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblBName" runat="server" Text="Branch Location:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddBName" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server" TabIndex="8">
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEndTime" runat="server" Visible="false" Text="End Time:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:TextBox ID="txtEndTime" runat="server" TextMode="Time" Visible="false" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDentist" runat="server" Text="Doctor In-charge:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddDoctor" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" TabIndex="9"></asp:DropDownList>
                    </div>
                </div>
               
                <div class="row mb-2">
                    <div class="col-lg-8 offset-lg-2 d-flex justify-content-center">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="form-group btnStyle me-2" BorderColor="#028E8E" Width="150px" OnClick="btnSave_Click" OnClientClick="return confirmAction('save');" TabIndex="10" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle ms-2" BorderColor="#028E8E" Width="150px" OnClick="btnCancel_Click" OnClientClick="return confirmAction('cancel');" TabIndex="11" />
                    </div>
                    <%--<div class="col-lg-2 d-flex justify-content-end">
                        <asp:Button ID="btnAddConsetForm" runat="server" Text="Add Consent Form" class="form-group btnStyle me-2" Width="150px" />
                        <asp:Button ID="btnAddDentalHistory" runat="server" Text="Add Medical History" class="form-group btnStyle ms-2" Width="150px" OnClick="btnAddDentalHistory_Click" />

                    </div>--%>

                </div>
            </div>
            <div class="row overflow-auto">
                <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

                <asp:GridView ID="AppointmentGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="AppointmentID"
                    OnRowDeleting="AppointmentGridView_RowDeleting" OnRowCommand="AppointmentGridView_RowCommand" AutoGenerateColumns="False" Width="100%">
                    <Columns>
                        <asp:TemplateField HeaderText="App No.">
                            <ItemTemplate>
                                <asp:Label ID="lblGridAId" runat="server" Text='<%# Bind("AppointmentID") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblGridAId" runat="server" Text='<%# Bind("AppointmentID") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Patient Name">
                            <ItemTemplate>
                                <asp:Label ID="lblGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblGridPName" runat="server" Text='<%# Bind("PatientName") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Doctor Name">
                            <ItemTemplate>
                                <asp:Label ID="lblGridDName" runat="server" Text='<%# Bind("DoctorName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="lblGridDName" runat="server" Text='<%# Bind("DoctorName") %>'></asp:Label>
                            </EditItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Contact No.">
                            <EditItemTemplate>
                                <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Date">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtGridDate" runat="server" Text='<%# Bind("AppointmentDate","{0:dd-MM-yyyy}") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblGridDate" runat="server" Text='<%# Bind("AppointmentDate","{0:dd-MM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Time">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtGridTime" runat="server" Text='<%# Bind("StartTime") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblGridTime" runat="server" Text='<%# Bind("StartTime") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action">
                            <EditItemTemplate>
                                <%--<asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>--%>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnView" runat="server" CommandName="View" CommandArgument='<%# Eval("AppointmentID") %>'>View</asp:LinkButton>
                                &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="EditInfo" CommandArgument='<%# Eval("AppointmentID") %>'>Edit</asp:LinkButton>
                                &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete" OnClientClick="return confirm('Are you sure you want to delete this record?');">Delete</asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                       <%-- <asp:TemplateField HeaderText="Patient Record">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnPatientRecord" runat="server"
                                    CommandName="PatientRecord"
                                    CommandArgument='<%# Eval("PatientId")%>'>
                                View Patient Record</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Treatment Page">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnTreatmentDetails" runat="server"
                                    CommandName="TreatmentStatus"
                                    CommandArgument='<%# Eval("AppointmentID") %>'
                                    OnClick="btnTreatmentDetails_Click">
                                Treatment Status</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                    <HeaderStyle BackColor="#CCCCCC" />

                </asp:GridView>
            </div>
        </div>
        </div>
</asp:Content>
