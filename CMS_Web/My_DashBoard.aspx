<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="My_DashBoard.aspx.cs" Inherits="CMS_Web.My_DashBoard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        function updateTime() {
            var now = new Date();
            var date = now.toLocaleDateString();
            var time = now.toLocaleTimeString();

            document.getElementById('currentDate').textContent = date;
            document.getElementById('currentTime').textContent = time;
        }

        // Update time every second
        setInterval(updateTime, 1000);

        // Initial call to set time immediately on page load
        updateTime();
</script>
    <style>
        .action-button {
            display: flex;
            align-items: center;
            justify-content: center;
            background-color: #157ede;
            color: white;
            border: none;
            border-radius: 5px;
            padding: 20px;
            text-align: center;
            font-size: 18px;
            cursor: pointer;
            text-decoration: none;
            width: 100%;
            height: 100px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
            transition: background-color 0.3s, box-shadow 0.3s;
        }

            .action-button:hover {
                background-color: #0056b3;
                box-shadow: 0 6px 8px rgba(0, 0, 0, 0.2);
            }

            .action-button i {
                font-size: 24px;
                margin-right: 10px;
            }
        /* Light blue background color for each card */
        .card {
            background-color: #e3f2fd; /* Light blue color */
            border: none; /* Remove the default card border if needed */
            border-radius: 8px; /* Optional: Add rounded corners */
        }

        .card-body {
            padding: 20px; /* Adjust padding inside the card */
        }

        /* Optionally, style the card labels */
        .card label {
            font-weight: bold;
            color: #0277bd; /* A darker shade of blue for the labels */
        }

        .card .form-control-plaintext {
            font-size: 16px; /* Adjust font size if needed */
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <!-- Welcome Message -->
            <div class="col-6">
                <h2 id="welcomeMessage" class="welcome-text">Welcome Dr.*****
                    <asp:Label ID="lblDoctorName" runat="server" CssClass="doctor-name"></asp:Label>
                </h2>
            </div>
            <!-- Date and Time -->
            <div class="col-6 text-end">
                <span id="currentDate" class="date-time"></span>| 
               
                <span id="currentTime" class="date-time"></span>
            </div>
        </div>
        <div class="row justify-content-center">
            <div class="col-md-3 mb-3">
                <asp:LinkButton ID="btnAddPatient" runat="server" CssClass="action-button" OnClick="btnAddPatient_Click">
                <i class="fas fa-user-plus"></i> Add Patient
            </asp:LinkButton>
            </div>
            <div class="col-md-3 mb-3">
                <asp:LinkButton ID="btnAddAppointment" runat="server" CssClass="action-button" OnClick="btnAddAppointment_Click">
                <i class="fas fa-calendar-plus"></i> Add Appointment
            </asp:LinkButton>
            </div>
            <div class="col-md-3 mb-3">
                <asp:LinkButton ID="btnAddPayment" runat="server" CssClass="action-button" OnClick="btnAddPayment_Click">
                <i class="fas fa-credit-card"></i> Add Payment
            </asp:LinkButton>
            </div>
        </div>
        <div class="row">
            <!-- Card 1 -->
            <div class="col-md-3 mb-3">
                <div class="card">
                    <div class="card-body">
                        <label>Total Patients</label>
                        <asp:Label ID="lblCard1ID" runat="server" CssClass="form-control-plaintext"></asp:Label><br />
                        <%--<label>lblCount</label>--%>
                        <asp:Label ID="lblCard1Name" runat="server" CssClass="form-control-plaintext"></asp:Label>
                    </div>
                </div>
            </div>
            <!-- Card 2 -->
            <div class="col-md-3 mb-3">
                <div class="card">
                    <div class="card-body">
                        <label>Patients for Re-call</label>
                        <asp:Label ID="lblCard2ID" runat="server" CssClass="form-control-plaintext"></asp:Label><br />
                        <%--<label>Name:</label>--%>
                        <asp:Label ID="lblCard2Name" runat="server" CssClass="form-control-plaintext"></asp:Label>
                    </div>
                </div>
            </div>
            <!-- Card 3 -->
            <div class="col-md-3 mb-3">
                <div class="card">
                    <div class="card-body">
                        <label>Upcoming Birthdays</label>
                        <asp:Label ID="lblCard3ID" runat="server" CssClass="form-control-plaintext"></asp:Label><br />
                        <%--<label>Name:</label>--%>
                        <asp:Label ID="lblCard3Name" runat="server" CssClass="form-control-plaintext"></asp:Label>
                    </div>
                </div>
            </div>
            <!-- Card 4 -->
            <div class="col-md-3 mb-3">
                <div class="card">
                    <div class="card-body">
                        <label>Upcoming Appointments</label>
                        <asp:Label ID="lblCard4ID" runat="server" CssClass="form-control-plaintext"></asp:Label><br />
                        <%--<label>Name:</label>--%>
                        <asp:Label ID="lblCard4Name" runat="server" CssClass="form-control-plaintext"></asp:Label>
                    </div>
                </div>
            </div>
        </div>

    </div>
</asp:Content>
