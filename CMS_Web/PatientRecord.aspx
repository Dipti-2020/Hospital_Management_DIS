<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PatientRecord.aspx.cs" Inherits="CMS_Web.PatientRecord" %>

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

        .receipt-footer {
            text-align: center;
            padding: 10px; /* Padding inside the footer */
            background-color: #f9f9f9; /* Background color of the footer */
            border-top: 1px solid #ddd; /* Border on top of the footer */
            margin-bottom:10px;
            
        }

        /* Centered content inside the footer */
        .footer-content {
            display: flex;
            justify-content: center;
        }

        /* Footer content styling */
        .footer-Center {
            max-width: 800px;
            margin: 0 auto;
        }

            .footer-Center p {
                margin: 0; /* Margin around paragraphs */
                font-size: 12px; /* Font size for footer text */
                justify-content: center;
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
            printWindow.document.write('.receipt-footer { margin-bottom:10px;}');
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
            <div class="print-button text-end">
                <button onclick="printReceipt()">Print Record</button>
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
                    <asp:Label ID="lblPRecord" runat="server" Text="Patient Record" Font-Bold="true" Font-Size="XX-Large"></asp:Label>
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
                                <td>Patient Name:</td>
                                <td>
                                    <asp:Label ID="lblPnameValue" runat="server" Font-Bold="true"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Age/Sex:</td>
                                <td>
                                    <asp:Label ID="lblAgeValue" runat="server" Font-Bold="true"></asp:Label></td>
                                <td>Marital Status:</td>
                                <td>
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
            </div>
            <div class="row mb-2">
                <div class="col-lg-8">
                    <asp:Label ID="lblDHistory" runat="server" Text="DENTAL HISTORY: " Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-12">
                    <table class="table table-bordered">
                        <tr>
                            <td>Have you visited  a doctor before:"</td>
                            <td>
                                <asp:Label ID="lblDentistBeforeValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblIfYes" runat="server" Text="If yes, for what?"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblIfYesValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-4">
                    <asp:Label ID="lblMedical" runat="server" Text="MEDICAL HISTORY: " Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-12">
                    <table class="table table-bordered">
                        <tr>
                            <td class="w-10">
                                <asp:Label ID="lblDibetes" runat="server" Text="Diabetes:"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblDibetesValue" runat="server" Font-Bold="true"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAllergies" runat="server" Text="Allergies:"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAllergiesValue" runat="server" Font-Bold="true"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAsthma" runat="server" Text="Asthma:"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAsthmaValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblHypertension" runat="server" Text="Hypertension:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblHypertensionValue" runat="server" Font-Bold="true"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblPregnancy" runat="server" Text="Pregnancy:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblPregnancyValue" runat="server" Font-Bold="true"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblOthers" runat="server" Text="Others:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblOthersValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblCardiac" runat="server" Text="Cardiac Problem:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblCardiacValue" runat="server" Font-Bold="true"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblThyroid" runat="server" Text="Thyroid:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblThyroidValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblHospital" runat="server" Text="Have you been hospitalized?"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblHospitalValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblYes" runat="server" Text="If yes, please give details"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblYesValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTrauma" runat="server" Text="Do you have history of abnormal bleeding with trauma? "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblTraumaValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTraumaYes" runat="server" Text="If yes, please give details "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblTraumaYesValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMedication" runat="server" Text="Are you on any medication"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMedicationValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMedicationYes" runat="server" Text="If yes, please give details "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMedicationYesValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblfollowing" runat="server" Text="Do you have any of the following"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblfollowingValue" runat="server" Font-Bold="true"></asp:Label></td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="row mb-2">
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
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblConsent" runat="server" Text="CONSENT FORM:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPoint1" runat="server" Text="1. The doctor has explained my dental condition, the proposed procedure, I understand the probable outcome of 
the procedure including that which are specific to me"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPoint2" runat="server" Text="2. The doctor has explained relevant treatment options and their associated risks .the doctor has explained me the 
prognosis of the procedure"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPoint3" runat="server" Text="3. I understand the details of the procedure and in case of any unexplained complication during or subsequent to 
treatment, will not hold either the treating doctor or the hospital authority responsible"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPoint4" runat="server" Text="4. I am willing to undergo the treatment"></asp:Label>
                </div>
            </div>
            <div class="row mb-5">
                <div class="col">
                    <asp:Label ID="lblPoint5" runat="server" Text="I hereby specify that the medical information provided to the doctor is the best of my knowledge"></asp:Label>
                </div>
            </div>
            <%--<div class="row mb-2">
            </div>
            <div class="row mb-2"></div>
            <div class="row mb-2"></div>
            <div class="row mb-2"></div>
            <div class="row mb-2"></div>
            <div class="row mb-2"></div>--%>
            <div class="row mb-2 mt-5">
                <div class="col text-lg-start">
                    <asp:Label ID="lblPoint6" runat="server" Text="Signature"></asp:Label>
                </div>
                <div class="col text-end">
                    <asp:Label ID="lblPoint7" runat="server" Text="Signature"></asp:Label>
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

            <footer class="receipt-footer">
                <div class="footer-content">
                    <div class="footer-Center text-center">
                        <p>Thank you for choosing Aura Dental Clinic, Saving Smiles! Enriching Lives <br />
                        For any inquiries, please contact us at +91-9008509704 or mail us at docaura.dc@gmail.com</p>
                    </div>
                </div>
            </footer>
        </asp:Panel>
    </div>

</asp:Content>
