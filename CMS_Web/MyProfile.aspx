<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="MyProfile.aspx.cs" Inherits="CMS_Web.MyProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <%--<script src="Scripts/DataTables/jquery.dataTables.min.js"></script>--%>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {
            $('#<%=ProfileGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });
    </script>
    <style>
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container mt-3 ">
        <div class="row">
            <div class="row">
                <asp:Label ID="lblProfile" runat="server" Text="MY PROFILE" CssClass="HeadingLabel"></asp:Label>
            </div>
            <div class="row mt-3 align-items-baseline mb-2">
                <div class="col-8">
                    <asp:Label ID="lblinfo" runat="server" class="sub-heading" Text="Basic Information"></asp:Label>
                </div>
                <%--<div class="col-lg-4">
                    <asp:Button ID="btnSave" class="form-group btnStyle" runat="server" Text="EDIT" BorderColor="#028E8E" />
                </div>--%>
            </div>

            <div class="card border-0 mb-5 ">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblclinic" runat="server" Text="Clinic Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="CName" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblBranch" runat="server" Text="Branch Location:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="BLocation" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDName" runat="server" Text="Doctor Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocName" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblid" runat="server" Text="Doctor ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocId" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblLicense" runat="server" Text="License No:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocLicense" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDegree" runat="server" Text="Degree:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocDegree" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblEmail" runat="server" Text="Email ID:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="emailid" CssClass="record_style" runat="server" Text="admin@example.com"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblContact" runat="server" Text="Contact No.:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:Label ID="DocContact" CssClass="record_style" runat="server" Text=""></asp:Label>
                    </div>
                </div>
            </div>
            <div class="row action-container mb-2">
                <div class="col d-flex">
                    <asp:Label ID="Label82" runat="server" CssClass="icon-label" Text='<i class="fas fa-user-plus"></i>'></asp:Label>
                    <asp:LinkButton ID="btnAddPatient" runat="server" CssClass="action-button me-2" Width="135px" OnClick="btnAddPatient_Click">
                            Add Patient
                    </asp:LinkButton>
                    <%-- </div>

                <div class="col d-flex">--%>
                    <asp:Label ID="Label1" runat="server" CssClass="icon-label" Text='<i class="fas fa-calendar-plus"></i>'></asp:Label>
                    <asp:LinkButton ID="btnAddAppointment" runat="server" CssClass=" action-button" Width="135px" OnClick="btnAddAppointment_Click">
                            Add Appointment
                    </asp:LinkButton>
                </div>
                <%--<div class="col-2 d-flex">
                    <asp:Label ID="Label2" runat="server" CssClass="icon-label" Text='<i class="fas fa-credit-card"></i>'></asp:Label>
                    <asp:LinkButton ID="btnAddPayment" runat="server" CssClass="action-button" Width="120px" OnClick="btnAddPayment_Click">
                             Add Payment
                    </asp:LinkButton>
                </div>--%>
            </div>

            <%--<div class="row">
                <asp:Calendar ID="Calendar1" runat="server"></asp:Calendar>
                <asp:Label ID="lblGridView" runat="server" CssClass="HeadingLabel"></asp:Label>

            </div>--%>
            <div class="row">
                <div style="display: flex; align-items: center; background-color: #dd449b; color: white; border-radius: 4px;">

                    <asp:ImageButton ID="imgCalendar" runat="server" ImageUrl="~/Images/calendar-icon.png" OnClick="imgCalendar_Click" Style="width: 15px; height: 15px; filter: invert(1); margin-right: 10px" />
                    <div style="position: relative;">
                        <asp:Calendar ID="Calendar1" runat="server" Visible="false" OnSelectionChanged="Calendar1_SelectionChanged" Style="position: absolute; top: 100%; z-index: 10; background-color: #cadaf8;" />
                    </div>
                    <asp:Label ID="lblSelectedDate" runat="server" CssClass="HeadingLabel" Text="" Style="align-items: center"></asp:Label>

                </div>
            </div>

            <div class="row mt-1 mb-2">
                <div class="col-4">
                    <asp:DropDownList ID="ddDoctor" runat="server" data-toggle="dropdown" CssClass="form-select ddStyle" AutoPostBack="true" OnSelectedIndexChanged="ddDoctor_SelectedIndexChanged"></asp:DropDownList>
                </div>
                <div class="col-8">
                    <asp:Button ID="btnAllAppointments" runat="server" class="form-group btnStyle" Text="All" OnClick="btnAllAppointments_Click" />
                    <asp:Button ID="btnPendingAppointments" runat="server" class="form-group btnStyle" Text="Pending" OnClick="btnPendingAppointments_Click" />
                </div>
            </div>
            <div class="row overflow-auto">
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
                        <asp:TemplateField HeaderText="Contact No.">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:TextBox>
                                <asp:RegularExpressionValidator ID="revContactNumber" runat="server" ControlToValidate="txtGridNumber" ErrorMessage="Contact Number must be numeric and up to 10 digits only."
                                    ValidationExpression="^\d{1,10}$" ForeColor="Red" Display="Dynamic" />
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblGridNumber" runat="server" Text='<%# Bind("ContactNumber") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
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
                <asp:Label ID="lblMessage" runat="server" ForeColor="Red" Visible="False"></asp:Label>
            </div>
        </div>
    </div>
</asp:Content>
