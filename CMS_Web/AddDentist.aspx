<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddDentist.aspx.cs" Inherits="CMS_Web.AddDentist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet" />
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>

    <script>
        $(document).ready(function () {
            $('#<%=DentistGridView.ClientID %>')
                .prepend($("<thead></thead>").append($(this).find("tr:first")))
                .DataTable();
        });
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <!-- Page Title -->
    <h3 class="mb-4 text-center text-primary fw-semibold border-bottom pb-2">
        <i class="fas fa-user-md me-2 text-success"></i>Doctor Registration
    </h3>

    <!-- Doctor Form -->
    <div class="card shadow-sm border-0 mb-4">
        <div class="card-body">
            <div class="row g-3">
                <!-- Full Name -->
                <div class="col-md-6">
                    <label class="form-label">Full Name<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <!-- Specialization -->
                <div class="col-md-6">
                    <label class="form-label">Specialization<span class="text-danger">*</span></label>
                    <asp:DropDownList ID="ddSpecialization" runat="server" CssClass="form-select">
                        <asp:ListItem Text="-- Select --" Value="" />
                        <asp:ListItem>Dentist</asp:ListItem>
                        <asp:ListItem>Orthodontist</asp:ListItem>
                        <asp:ListItem>Surgeon</asp:ListItem>
                        <asp:ListItem>Pediatric</asp:ListItem>
                        <asp:ListItem>Cosmetic Specialist</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <!-- Experience -->
                <div class="col-md-6">
                    <label class="form-label">Experience (Years)</label>
                    <asp:TextBox ID="txtExperience" runat="server" CssClass="form-control" TextMode="Number" />
                </div>

                <!-- Fee -->
                <div class="col-md-6">
                    <label class="form-label">Consultation Fee (₹)<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtFee" runat="server" CssClass="form-control" TextMode="Number" />
                </div>

                <!-- License -->
                <div class="col-md-6">
                    <label class="form-label">License No</label>
                    <asp:TextBox ID="txtLicense" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <!-- Email -->
                <div class="col-md-6">
                    <label class="form-label">Email<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revEmail" runat="server"
                        ControlToValidate="txtEmail"
                        ValidationExpression="^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$"
                        ErrorMessage="Enter valid email."
                        ForeColor="Red" Display="Dynamic" />
                </div>

                <!-- Contact -->
                <div class="col-md-6">
                    <label class="form-label">Contact Number<span class="text-danger">*</span></label>
                    <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control" MaxLength="10" TextMode="Number"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="revNumber" runat="server"
                        ControlToValidate="txtNumber"
                        ValidationExpression="^\d{10}$"
                        ErrorMessage="Enter valid 10-digit number."
                        ForeColor="Red" Display="Dynamic" />
                </div>

<%--                <!-- Working Days -->
                <div class="col-md-6">
                    <label class="form-label">Working Days</label><br />
                    <asp:CheckBoxList ID="chkWorkingDays" runat="server" RepeatDirection="Horizontal" CssClass="form-check">
                        <asp:ListItem>Mon</asp:ListItem>
                        <asp:ListItem>Tue</asp:ListItem>
                        <asp:ListItem>Wed</asp:ListItem>
                        <asp:ListItem>Thu</asp:ListItem>
                        <asp:ListItem>Fri</asp:ListItem>
                        <asp:ListItem>Sat</asp:ListItem>
                        <asp:ListItem>Sun</asp:ListItem>
                    </asp:CheckBoxList>
                </div>--%>

                <!-- Shift -->
                <div class="col-md-6">
                    <label class="form-label">Shift Timing</label>
                    <asp:DropDownList ID="ddShift" runat="server" CssClass="form-select">
                        <asp:ListItem Text="-- Select --" Value="" />
                        <asp:ListItem>Morning</asp:ListItem>
                        <asp:ListItem>Evening</asp:ListItem>
                        <asp:ListItem>Full Day</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <!-- Photo -->
                <div class="col-md-6">
                    <label class="form-label">Profile Photo</label>
                    <asp:FileUpload ID="fileUpload" runat="server" CssClass="form-control" />
                    <asp:Label ID="lblPhotoSize" runat="server"
                        Text="Recommended: 150x150 px, under 100 KB (JPG/JPEG)."
                        CssClass="small text-muted d-block mt-1"></asp:Label>
                    <asp:Image ID="imgPreview" runat="server" CssClass="img-thumbnail mt-2" Visible="false" />
                </div>

                <!-- Buttons -->
                <div class="col-12 text-end pt-3">
                    <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="false" />
                    <asp:Button ID="btnSubmit" runat="server" Text="Save"
                        CssClass="btn btn-success me-2"
                        OnClick="btnSubmit_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                        CssClass="btn btn-secondary"
                        OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>
    </div>

    <!-- Grid -->
    <div class="card shadow-sm border-0">
        <div class="card-header bg-gradient bg-primary text-white fw-semibold">
            <i class="fas fa-users me-2"></i>Registered Doctors
        </div>
        <div class="card-body">
            <asp:GridView ID="DentistGridView" runat="server"
                CssClass="table table-hover align-middle"
                AutoGenerateColumns="False"
                DataKeyNames="DoctorID"
                >
                <Columns>
                    <asp:BoundField DataField="DoctorID" HeaderText="ID" />
                    <asp:BoundField DataField="FullName" HeaderText="Name" />
                    <asp:BoundField DataField="Specialization" HeaderText="Specialization" />
                    <asp:BoundField DataField="ConsultationFee" HeaderText="Fee" />
                    <asp:BoundField DataField="ContactNumber" HeaderText="Contact No." />
                    <asp:TemplateField HeaderText="Manage">
                        <ItemTemplate>
                            <div class="d-flex justify-content-center gap-2">
                                <asp:LinkButton ID="btnView" runat="server" CssClass="btn btn-sm btn-info text-white"
                                    CommandName="View" CommandArgument='<%# Eval("DoctorID") %>' ToolTip="View">
                                    <i class="fas fa-eye"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnEdit" runat="server" CssClass="btn btn-sm btn-warning text-dark"
                                    CommandName="EditInfo" CommandArgument='<%# Eval("DoctorID") %>' ToolTip="Edit">
                                    <i class="fas fa-edit"></i>
                                </asp:LinkButton>
                                <asp:LinkButton ID="btnDelete" runat="server" CssClass="btn btn-sm btn-danger" CommandName="DeleteInfo" CommandArgument='<%# Eval("DoctorID") %>' ToolTip="Delete">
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
