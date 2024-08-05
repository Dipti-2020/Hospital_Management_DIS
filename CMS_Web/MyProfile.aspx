<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="MyProfile.aspx.cs" Inherits="CMS_Web.MyProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $('#<%=ProfileGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });
    </script>
    <style>
        .action-container {
            display: flex;
            align-items: center;
            justify-content: left;
            /*background-color: #cce3f8; */ /* Light green background */
            padding: 10px;
            border-radius: 5px;
            flex-wrap: nowrap;
        }

        .icon-label {
            /*margin-right: 10px;*/
            font-size: 18px; /* Adjust size as needed */
            color: white; /* Icon color */
            background-color: #157ede; /* Blue background */
            padding: 10px;
            /*border-radius: 5px;*/
            text-align: right;
            width: 50px;
            height: 40px;
            display: flex;
            align-items: center;
            justify-content: center;
        }

        .action-button {
            background-color: #157ede; /* Blue button */
            color: white; /* White text */
            border: none;
            padding: 10px 10px;
            /*border-radius: 5px;*/
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            margin: 0;
        }

            .action-button:hover {
                background-color: #0056b3; /* Darker blue on hover */
                color: white;
            }

        .action-container .col-3 {
            display: flex;
            align-items: center;
            justify-content: center; /* Center items within the column */
            padding: 0; /* Remove padding inside columns */
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3 ">
        <div class="row">

            <asp:Label ID="lblProfile" runat="server" Text="MY PROFILE" CssClass="HeadingLabel"></asp:Label>
            <div class="row mt-3 align-items-baseline">
                <div class="col-8">
                    <h5 class="sub-heading">Basic Information</h5>
                </div>

            </div>
            <div class="card p-2 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblclinic" runat="server" Text="Clinic Name:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="CName" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblBranch" runat="server" Text="Branch Location:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="BLocation" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDName" runat="server" Text="Doctor Name:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="DocName" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblid" runat="server" Text="Doctor ID:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="DocId" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblLicense" runat="server" Text="License No:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="DocLicense" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDegree" runat="server" Text="Degree:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="DocDegree" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEmail" runat="server" Text="Email ID:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="emailid" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblContact" runat="server" Text="Contact No.:"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="DocContact" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                </div>
                <div class="row mb-2">
                </div>
                <div class="row mb-2">
                    <div class="col-lg-4 text-center">
                        <asp:Button ID="btnSave" class="form-group btnStyle" runat="server" Text="EDIT" BorderColor="#028E8E" />
                    </div>
                    <%--<div class="col-lg-4 d-flex align-items-center">
                        <asp:Button ID="btnSave" class="form-group btnStyle" runat="server" Text="EDIT" BorderColor="#028E8E" />
                    </div>--%>
                </div>

                <%--<div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:LinkButton ID="btnAddPatient" runat="server" CssClass="action-button" OnClick="btnAddPatient_Click">
            Add Patient
        </asp:LinkButton>
                    </div>
                    <div class="col-lg-2">
                        <asp:LinkButton ID="btnAddAppointment" runat="server" CssClass="action-button" OnClick="btnAddAppointment_Click">
            Add Appointment
        </asp:LinkButton>
                    </div>
                    <div class="col-lg-2">
                        <asp:LinkButton ID="btnAddPayment" runat="server" CssClass="action-button" OnClick="btnAddPayment_Click">
            Add Payment
        </asp:LinkButton>
                    </div>
                </div>--%>
                <div class="row action-container">
                    <div class="col-3 d-flex">
                        <asp:Label ID="Label82" runat="server" CssClass="icon-label" Text='<i class="fas fa-user-plus"></i>'></asp:Label>
                        <asp:LinkButton ID="btnAddPatient" runat="server" CssClass="action-button" Width="120px" OnClick="btnAddPatient_Click">
                            Add Patient
                        </asp:LinkButton>
                    </div>

                    <div class="col-3 d-flex">
                        <asp:Label ID="Label1" runat="server" CssClass="icon-label" Text='<i class="fas fa-calendar-plus"></i>'></asp:Label>
                        <asp:LinkButton ID="btnAddAppointment" runat="server" CssClass="action-button" Width="130px" OnClick="btnAddAppointment_Click">
                            Add Appointment
                        </asp:LinkButton>
                    </div>

                    <div class="col-3 d-flex">
                        <asp:Label ID="Label2" runat="server" CssClass="icon-label" Text='<i class="fas fa-credit-card"></i>'></asp:Label>
                        <asp:LinkButton ID="btnAddPayment" runat="server" CssClass="action-button" Width="120px" OnClick="btnAddPayment_Click">
                             Add Payment
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="row overflow-auto">
                    <asp:Label ID="lblGridView" runat="server" CssClass="HeadingLabel"></asp:Label>
                    <%--<asp:Label ID="lblCurrentDate" runat="server" CssClass="HeadingLabel"></asp:Label>--%>
                    <div class="row mb-2">
                        <div class="col-12">
                            <asp:Button ID="btnAllAppointments" runat="server" class="form-group btnStyle" Text="All" />
                            <asp:Button ID="btnPendingAppointments" runat="server" class="form-group btnStyle" Text="Pending" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-lg-4">
                            <asp:DropDownList ID="ddDoctor" runat="server" data-toggle="dropdown" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddDoctor_SelectedIndexChanged"></asp:DropDownList>
                        </div>
                    </div>
                    <asp:GridView ID="ProfileGridView" runat="server" CssClass="table table-bordered table-striped table-hover" DataKeyNames="AppointmentID" AutoGenerateColumns="false">
                        <Columns>
                            <asp:TemplateField HeaderText="Appointment ID">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("AppointmentID") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label81" runat="server" Text='<%# Bind("AppointmentID") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Patient Name">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("PatientName") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label82" runat="server" Text='<%# Bind("PatientName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Doctor Name">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("DoctorName") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label83" runat="server" Text='<%# Bind("DoctorName") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Time">
                                <EditItemTemplate>
                                    <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("StartTime") %>'></asp:TextBox>
                                </EditItemTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="Label84" runat="server" Text='<%# Bind("StartTime") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Treatment Details">
                                <ItemTemplate>
                                    <asp:LinkButton ID="btnTreatmentDetails" runat="server"
                                        CommandName="TreatmentStatus"
                                        CommandArgument='<%# Eval("AppointmentID") %>'
                                        OnClick="btnTreatmentDetails_Click">Treatment Status</asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
