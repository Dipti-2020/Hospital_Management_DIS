<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Patient_Report_Details.aspx.cs" Inherits="CMS_Web.Patient_Report_Details" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%-- <link href="Css/CommonCss.css" rel="stylesheet" />--%>
    <link href="https://fonts.googleapis.com/css2?family=Open+Sans:wght@400;600&display=swap" rel="stylesheet">

    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <style>
        body {
            font-family: 'Open Sans', Arial, sans-serif;
            margin: 0;
        }

        .table {
            width: 100%;
            border-collapse: collapse;
        }

        .table-bordered th, .table-bordered td {
            padding: 0.75rem;
            border: 1px solid #dee2e6; /* Ensure borders are consistent */
            vertical-align: middle;
        }

        .table td {
            vertical-align: middle;
        }

        .clinic-logo {
            width: 120px; /* Adjust size as needed */
            height: auto;
        }

        .container {
            display: flex;
            flex-direction: column;
            min-height: 80vh; /* Ensure it takes full height */
            padding-top: 30px;
        }

        .logo-container {
            display: flex;
            flex-direction: column;
            justify-content: center;
            align-items: center;
            text-align: center;
        }

        .message {
            margin-top: 10px;
        }

        .info-container {
            display: flex;
            justify-content: space-between;
            margin-top: 10px;
        }

        .contact-info, .address {
            flex: 1;
            margin: 0;
        }

        .contact-info {
            text-align: left;
        }

        .address {
            text-align: right;
        }

            .contact-info p, .address p {
                margin: 0;
                font-weight: normal;
            }

        .custom-spacing {
            margin-top: 30px; /* Adjust this value as needed */
        }

        .section-title {
            font-size: 1.5rem;
            font-weight: bold;
            margin-bottom: 10px;
        }

        @media print {
            table {
                border-collapse: collapse; /* Ensure borders collapse properly */
                width: 100%; /* Ensure table spans full width */
            }

            th, td {
                border: 1px solid #dee2e6; /* Ensure borders are visible for print */
                padding: 0.75rem; /* Match padding for consistency */
                text-align: left; /* Align text to the left */
                vertical-align: middle; /* Ensure vertical alignment matches */
            }

            th {
                font-size: 1.1rem; /* Consistent font size for headers in print */
            }

            td {
                font-size: 1rem; /* Consistent font size for table data in print */
            }

            tr {
                border-bottom: 1px solid #dee2e6; /* Add bottom border for rows */
            }

            .container {
                display: flex;
                flex-direction: column;
                min-height: 80vh; /* Ensure it takes full height */
                padding-top: 40px;
                margin-top: 30px;
            }

            .print-button {
                display: none; /* Hide the print button during print */
            }

            .clinic-logo {
                width: 120px; /* Maintain the same size */
                height: auto;
            }

            .logo-container {
                display: flex;
                flex-direction: column;
                justify-content: center;
                align-items: center;
                text-align: center;
            }

            .info-container {
                display: flex;
                justify-content: space-between;
                margin-top: 10px;
            }

            .contact-info, .address {
                flex: 1;
                margin: 0;
            }

            .contact-info {
                text-align: left;
            }

            .address {
                text-align: right;
            }

                .contact-info p, .address p {
                    margin: 0;
                    font-weight: normal;
                }
        }
    </style>
    <script type="text/javascript">
        function printReceipt() {
            // Get the content of the PrintPanel
            var printContent = document.getElementById('<%= PrintPanel.ClientID %>').innerHTML;

            // Create a new window for printing
            var printWindow = window.open('', '', 'height=600,width=800');

            // Write the content to the new window
            printWindow.document.open();
            printWindow.document.write('<html><head><title>Print</title>');
            printWindow.document.write('<link href="Content/bootstrap.min.css" rel="stylesheet" />'); // Include your CSS here
            printWindow.document.write('<style>');
            printWindow.document.write('body { font-family: \'Open Sans\', Arial, sans-serif; margin: 0; }');
            printWindow.document.write('table { border-collapse: collapse; width: 100%; }');
            printWindow.document.write('th, td { padding: 0.75rem; border: none; text-align: left; vertical-align: middle; }');
            printWindow.document.write('th { font-size: 1.1rem; font-weight: bold; }');
            printWindow.document.write('td { font-size: 1rem; }');
            printWindow.document.write('tr { border-bottom: none; }');
            printWindow.document.write('.print-button { display: none; }');
            printWindow.document.write('.clinic-logo { width: 120px; height: auto; }');
            printWindow.document.write('.logo-container { display: flex; flex-direction: column; justify-content: center; align-items: center; text-align: center; }');
            printWindow.document.write('.info-container { display: flex; justify-content: space-between; margin-top: 10px; }');
            printWindow.document.write('.contact-info, .address { flex: 1; margin: 0; }');
            printWindow.document.write('.contact-info { text-align: left; }');
            printWindow.document.write('.address { text-align: right; }');
            printWindow.document.write('.contact-info p, .address p { margin: 0; font-weight: normal; }');
            printWindow.document.write('.container { padding-top: 40px; margin-top: 60px; }');
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write(printContent);
            printWindow.document.write('</body></html>');

            // Close the document and trigger the print dialog
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <div class="col text-end">
                <asp:Button ID="btnBack" runat="server" Text="Back" class="form-group btnStyle" Width="100px" BackColor="#157ede" ForeColor="White" OnClick="btnBack_Click"/>

                <button onclick="printReceipt()" style="background-color: #157ede; color: white;">Print Record</button>
            </div>
        </div>
        <asp:Panel ID="PrintPanel" runat="server">
            <div class="logo-container">
                <img src="Images/LogoofAura.png" alt="Clinic Logo" class="clinic-logo" />
                <div class="message">Saving Smiles! Enriching Lives</div>
            </div>
            <div class="info-container">
                <div class="contact-info">
                    <p>Phone: +91-9008509704</p>
                    <p>Email: docaura.dc@gmail.com</p>
                </div>
                <div class="address">
                    <p>119/A, Doddakannelli-Chikkanayakanahalli Rd,</p>
                    <p>Doddakannelli, Bangalore - 560035</p>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col text-center">
                    <asp:Label ID="lblPRecord" runat="server" Text="Patient Report" Font-Bold="true" Font-Size="XX-Large"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col">
                    <asp:Label ID="lblId" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="col-lg-2 text-end">
                    <asp:Label ID="lblHDateValue" runat="server" Font-Bold="true"></asp:Label>
                </div>

            </div>
            <div class="row mb-2"></div>
            <div class="row mb-2"></div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <asp:Label ID="lblDetails" runat="server" Text="PATIENT DETAILS:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-12">
                        <table class="table table-bordered">
                            <tr>
                                <td style="width: 20%;">Patient Name:</td>
                                <td style="width: 30%;">
                                    <asp:Label ID="lblPnameValue" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Age/Sex:</td>
                                <td>
                                    <asp:Label ID="lblAgeValue" runat="server" Font-Bold="true"></asp:Label></td>
                                <td style="width: 20%;">Marital Status:</td>
                                <td style="width: 30%;">
                                    <asp:Label ID="lblMaritalValue" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Occupation:</td>
                                <td>
                                    <asp:Label ID="lblOccupationValue" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Address:</td>
                                <td>
                                    <asp:Label ID="lblAddressValue" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblPhoneNumber" runat="server" Text="Phone Number:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblPhoneNumberValue" runat="server" Font-Bold="true"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblEmail" runat="server" Text="Email ID:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblEmailValue" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                        </table>
                    </div>
                </div>
                <%--<div class="row">
                    <div class="col-lg-12">
                        <h3 class="section-title">Chief Complaint</h3>
                        <asp:Label ID="lblComplaint" runat="server" Text="CHIEF COMPLAINT:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                        <table class="table table-bordered">
                        </table>
                    </div>
                </div>--%>

                <!-- On Examination -->
                <div class="row">
                    <div class="col-lg-12">
                        <%--<h3 class="section-title">On Examination</h3>--%>
                        <asp:Label ID="lblexamination" runat="server" Text="PATIENT EXAMINATION DETAILS:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                        <table class="table table-bordered">
                            <tr>
                                <td>1. Chief complaint:</td>
                                <td>
                                    <asp:Label ID="lblChiefComplaint" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>2. On examination:</td>
                                <td>
                                    <asp:Label ID="lblOnexamination" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <!-- Soft Tissue Examination -->
                            <tr>
                                <td style="width: 25%;">2.1 Soft tissue examination:</td>
                                <td style="width: 75%;">
                                    <asp:Label ID="lblSoftTissueExamination" runat="server" Font-Bold="true"></asp:Label>
                                </td>

                            </tr>
                            <!-- Hard Tissue Examination -->
                            <tr>
                                <td>2.2 Hard tissue examination:</td>
                                <td>
                                    <asp:Label ID="lblHardTissueExamination" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>2.2.1 Caries:</td>
                                <td>
                                    <asp:Label ID="lblCaries" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>2.2.2 Cervical Abrasions:</td>
                                <td>
                                    <asp:Label ID="lblCervicalAbrasions" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>2.2.3 Attrition:</td>
                                <td>
                                    <asp:Label ID="lblAttrition" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>

                            <!-- TMJ, Muscles of Mastication, Mouth Opening -->
                            <tr>
                                <td>2.3 TMJ:</td>
                                <td>
                                    <asp:Label ID="lblTMJ" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>2.4 Muscles of mastication:</td>
                                <td>
                                    <asp:Label ID="lblMusclesOfMastication" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>2.5  Mouth opening:</td>
                                <td>
                                    <asp:Label ID="lblMouthOpening" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>3. Diagnosis:</td>
                                <td>
                                    <asp:Label ID="lblDiagnosis" runat="server" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>

                <!-- Diagnosis -->
                <%--<div class="row">
                    <div class="col-lg-12">
                        <h3 class="section-title">Diagnosis</h3>
                        <asp:Label ID="lblDiago" runat="server" Text="DIAGNOSIS:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                        <table class="table table-bordered">
                        </table>
                    </div>
                </div>--%>
                <%--<div class="row mb-2">
                    <div class="col">
                        <asp:Label ID="lblPlan" runat="server" Text="TREATMENT DETAILS:" Font-Bold="true" Font-Size="Larger"></asp:Label>

                        <asp:Repeater ID="rptTreatmentDetails" runat="server">
                            <HeaderTemplate>
                                <table class="table table-bordered">
                                    <tr>
                                        <th>
                                            <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label></th>
                                        <th>
                                            <asp:Label ID="lblTreatmentName" runat="server" Text="Treatment Name"></asp:Label></th>
                                        <th>
                                            <asp:Label ID="lblFurtherValue" runat="server" Text="Further Treatment Advised"></asp:Label></th>
                                        <th>
                                            <asp:Label ID="lblNote" runat="server" Text="Clinical Examination" /></th>
                                    </tr>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDate" runat="server" Font-Bold="true" Text='<%# Eval("AppointmentDate" , "{0:MM/dd/yyyy}") %>' /></td>
                                    <td>
                                        <asp:Label ID="lblTreatmentName" runat="server" Font-Bold="true" Text='<%# Eval("TreatmentPlanName") %>' /></td>
                                    <td>
                                        <asp:Label ID="lblFurtherValue" runat="server" Font-Bold="true" Text='<%# Eval("MedicationNotes") %>' /></td>
                                    <td>
                                        <asp:Label ID="lblNote" runat="server" Font-Bold="true" Text='<%# Eval("Notes") %>'></asp:Label>
                                    </td>
                                </tr>
                            </ItemTemplate>

                            <FooterTemplate>
                                </tbody>
                </table>
           
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>--%>

            </div>
            <div class="container">

                <div class="row mb-2 custom-spacing">
                    <div class="col text-lg-start">
                        <asp:Label ID="lblPoint6" runat="server" Text="Signature" Font-Bold="true"></asp:Label>
                    </div>
                    <div class="col text-end">
                        <asp:Label ID="lblPoint7" runat="server" Text="Signature" Font-Bold="true"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col text-lg-start">
                        <asp:Label ID="lblPoint8" runat="server" Text="(Doctor)"></asp:Label>
                    </div>
                    <div class="col text-end">
                        <asp:Label ID="lblPoint9" runat="server" Text="(Parent/Guardian, if minor)"></asp:Label>
                    </div>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
