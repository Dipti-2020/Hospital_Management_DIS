<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Patient_TreatmentDetails_Report.aspx.cs" Inherits="CMS_Web.Patient_TreatmentDetails_Report" %>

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
                .lblTreatmentDescription { display: block; white-space: pre-wrap; word-wrap: break-word; padding: 5px; overflow: hidden; }
        }
          .lblTreatmentDescription {
        display: block;
        white-space: pre-wrap;
        word-wrap: break-word;
        padding: 5px;           /* Optional: add padding for better look */
        overflow: hidden;       /* Ensures no drag handles appear */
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
            printWindow.document.write('.lblTreatmentDescription { display: block; white-space: pre-wrap; word-wrap: break-word; padding: 5px; overflow: hidden; }');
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
                <asp:Button ID="btnBack" runat="server" Text="Back" class="form-group btnStyle" Width="100px" BackColor="#157ede" ForeColor="White" OnClick="btnBack_Click" />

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
                    <asp:Label ID="lblPRecord" runat="server" Text="Patient Treatment Report" Font-Bold="true" Font-Size="XX-Large"></asp:Label>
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
                <div class="row mb-2">
                    <div class="col">
                        <asp:Label ID="lblPlan" runat="server" Text="TREATMENT PLAN:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                        <asp:Repeater ID="rptTreatmentplan" runat="server">
                            <HeaderTemplate>
                                <table class="table table-bordered">
                                    <tr>
                                        <th>
                                            <asp:Label ID="lblPlan" runat="server" Text="Plan Name"></asp:Label></th>
                                        <th>
                                            <asp:Label ID="lblDescription" runat="server" Text="Description"></asp:Label></th>
                                    </tr>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblPlan" runat="server" Text='<%# Eval("TreatmentPlanName") %>' /></td>
                                    <td>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("MedicationNotes") %>' /></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
</table>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col">
                        <asp:Label ID="lblDone" runat="server" Text="TREATMENT DONE:" Font-Bold="true" Font-Size="Larger"></asp:Label>

                        <asp:Repeater ID="rptTreatmentDone" runat="server">
                            <HeaderTemplate>
                                <table class="table table-bordered">
                                    <tr>
                                        <th>
                                            <asp:Label ID="lblDate" runat="server" Text="Date"></asp:Label></th>
                                        <th>
                                            <asp:Label ID="lblTreatmentDescription" runat="server" Text="Treatment Done"></asp:Label></th>
                                        <th>
                                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor" /></th>
                                    </tr>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDate" runat="server" Text='<%# Convert.ToDateTime(Eval("date")).ToString("dd-MM-yyyy") %>' /></td>
                                     <td>
                                        <asp:Label ID="lblTreatmentDescription" CssClass="lblTreatmentDescription" runat="server" Text='<%# Eval("treatmentDescription") %>'/></td>
                                    <%--<td>
                                        <asp:TextBox ID="lblTreatmentDescription" runat="server" ReadOnly="true" BorderStyle="None" BackColor="Transparent" Text='<%# Eval("treatmentDescription") %>' TextMode="MultiLine" Rows="5" Columns="30"></asp:TextBox>--%>
                                   <%-- </td>--%>
                                    <td>
                                        <asp:Label ID="lblDoctor" runat="server" Text='<%# Eval("DoctorName") %>'></asp:Label>
                                    </td>
                                </tr>
                            </ItemTemplate>

                            <FooterTemplate>
                                </tbody>
</table>
           
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>
                </div>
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
