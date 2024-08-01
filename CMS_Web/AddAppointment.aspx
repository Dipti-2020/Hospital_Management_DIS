<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddAppointment.aspx.cs" Inherits="CMS_Web.AddAppointment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%--<link href="Css/commoncss.css" rel="stylesheet" />--%>
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=AppointmentGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblAppoinment" runat="server" Text="ADD APPOINMENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <%--<div class="input-group">--%>
                        <asp:Label ID="lblSearch" runat="server" Text="Search for Patient:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" Placeholder="Enter Mobile Number"></asp:TextBox>
                    </div>
                    <div class="col-lg-1">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" class="form-group btnStyle" OnClick="btnSearch_Click" />
                    </div>

                    <div class="col text-end">
                        <asp:Button ID="btnAddPatient" runat="server" Text="Add New Patient" class="form-group btnStyle" Width="150px" OnClick="btnAddPatient_Click" />
                    </div>
                </div>
                <div class="row mb-2">
                    <asp:Label ID="lblNewPatientInfo" runat="server" Text="Patient Information" CssClass="sub-heading" Style="font-size: 20px;"></asp:Label>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="First Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtFName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblLName" runat="server" Text="Last Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtLName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblGender" runat="server" Text="Gender<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:RadioButton ID="rbMale" runat="server" Text="Male" GroupName="gender" />
                        <asp:RadioButton ID="rbFemale" runat="server" Text="Female" GroupName="gender" />

                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblNumber" runat="server" Text="Contact No."></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtNumber" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtNumber" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic"></asp:RegularExpressionValidator>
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
                        <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblNotes" runat="server" Text="Treatment Details:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddTreatment" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblStartTime" runat="server" Text="Start Time"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:TextBox ID="txtStartTime" runat="server" TextMode="Time" CssClass="form-control textboxCss"></asp:TextBox>

                    </div>
                    <div class="col-lg-2">
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblBName" runat="server" Text="Branch Location:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddBName" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server">
                        </asp:DropDownList>
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEndTime" runat="server" Text="End Time"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:TextBox ID="txtEndTime" runat="server" TextMode="Time" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDentist" runat="server" Text="Doctor In-charge"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddDoctor" runat="server" data-toggle="dropdown" CssClass="form-select"></asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-8 offset-lg-2 text-center">
                        <asp:Button ID="btnSave" runat="server" Text="Save Appointment" class="form-group btnStyle" BorderColor="#028E8E" Width="150px" OnClick="btnSave_Click" />
                    </div>

                </div>
            </div>
        </div>
    </div>
    <div class="row overflow-auto">
        <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

        <asp:GridView ID="AppointmentGridView" runat="server" CssClass="p-5 table table-bordered table-striped" DataKeyNames="AppointmentID"
            OnRowEditing="AppointmentGridView_RowEditing" OnRowCancelingEdit="AppointmentGridView_RowCancelingEdit" OnRowDeleting="AppointmentGridView_RowDeleting" OnRowUpdating="AppointmentGridView_RowUpdating" AutoGenerateColumns="False" Width="100%">
            <Columns>
                <asp:TemplateField HeaderText="Appointment ID">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridAId" runat="server" Text='<%# Bind("AppointmentID") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridAId" runat="server" Text='<%# Bind("AppointmentID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Doctor Name">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridDName" runat="server" Text='<%# Bind("DoctorName") %>'></asp:TextBox>

                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridDName" runat="server" Text='<%# Bind("DoctorName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Patient Name">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridPName" runat="server" Text='<%# Bind("FirstName") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridPName" runat="server" Text='<%# Bind("FirstName") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Contact No.">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Appointment Date & Time">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridDate" runat="server" Text='<%# Bind("AppointmentDateTime") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridDate" runat="server" Text='<%# Bind("AppointmentDateTime") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Appointment Reason">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridAReason" runat="server" Text='<%# Bind("TreatmentDetails") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridAReason" runat="server" Text='<%# Bind("TreatmentDetails") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Treatment Details">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtGridTreatment" runat="server" Text='<%# Bind("TreatmentStatus") %>'></asp:TextBox>
                        <asp:HyperLink ID="hlTreatmentStatus" runat="server" 
                    NavigateUrl='<%# string.Format("AddTreatmentDetails.aspx?AppointmentID={0}", Eval("AppointmentID")) %>' 
                    Text="View Details">
                </asp:HyperLink>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblGridTreatment" runat="server" Text='<%# Bind("TreatmentStatus") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="Created by">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtCreated" runat="server" Text='<%# Bind("CreatedBy") %>' Enabled="False"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblcreated" runat="server" Text='<%# Bind("CreatedBy") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Created Date">
                    <EditItemTemplate>
                        <asp:TextBox ID="txtcreatedDate" runat="server" Text='<%# Bind("CreatedDate") %>' Enabled="False"></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblCreatedDate" runat="server" Text='<%# Bind("CreatedDate") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="UpdatedDate">
                    <EditItemTemplate>
                        <asp:TextBox runat="server" ID="txtGridUdate" Text='<%#Bind("UpdatedDate") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label runat="server" ID="lblGridUdate" Text='<%#Bind("UpdatedDate") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>--%>
                <%--<asp:TemplateField HeaderText="Status">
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
                </asp:TemplateField>--%>
            </Columns>
            <HeaderStyle BackColor="#CCCCCC" />

        </asp:GridView>
    </div>

</asp:Content>
