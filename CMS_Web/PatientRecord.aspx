<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PatientRecord.aspx.cs" Inherits="CMS_Web.PatientRecord" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%-- <link href="Css/CommonCss.css" rel="stylesheet" />--%>
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <style>
        .table {
            width: 100%;
            border-collapse: collapse;
        }

        .table-bordered {
            /*border: 2px solid #dee2e6;*/
        }

            .table-bordered th, .table-bordered td {
                /*border: 1px solid #dee2e6;*/
                padding: 0.75rem;
                /*vertical-align: middle;*/
            }

        .table td {
            /*vertical-align: middle;*/
        }

        @media print {
    table {
        border-collapse: collapse; /* Ensure borders collapse properly */
        width: 100%; /* Ensure table spans full width */
    }

    th, td {
        border: none; /* Remove borders from all cells */
        padding: 8px; /* Add padding for readability */
        text-align: left; /* Align text to the left */
        vertical-align: top;
    }

    tr {
        border-bottom: none; /* Ensure there is no bottom border for rows */
    }

    .print-button {
        display: none; /* Hide the print button during print */
    }
}
    </style>
    <%--<script type="text/javascript">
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
            printWindow.document.write('table { border-collapse: collapse; width: 100%; }');
            printWindow.document.write('th, td { border: 1px solid black; padding: 8px; text-align: left; }');
            printWindow.document.write('tr { border-bottom: 1px solid black; }');
            printWindow.document.write('@media print { .print-button { display: none; } }'); // Hide print button in print view
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write(printContent);
            printWindow.document.write('</body></html>');

            // Close the document and trigger the print dialog
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
        }
</script>--%>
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
            printWindow.document.write('table { border-collapse: collapse; width: 100%; }');
            printWindow.document.write('th, td { padding: 8px; text-align: left; border: none; }'); // Remove borders
            printWindow.document.write('tr { border-bottom: none; }'); // Remove borders // Ensure the last row has a bottom border
            printWindow.document.write('@media print { .print-button { display: none; } }'); // Hide print button in print view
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
        <%--<div class="row">
            <asp:Label ID="lblRecord" runat="server" Text="Patient Record" CssClass="HeadingLabel"></asp:Label>
        </div>--%>


        <div class="row">
            <%--<div class="col text-end">
                <!-- Print Button -->
                <asp:Button ID="btnPrintReport" runat="server" Text="Print Report" OnClick="btnPrintReport_Click" />
            </div>--%>
            <div class="print-button">
                <button onclick="printReceipt()">Print Record</button>
            </div>
        </div>
        <asp:Panel ID="PrintPanel" runat="server">
            <div class="row mb-2">
                <div class="col text-center">
                    <asp:Label ID="lblPRecord" runat="server" Text="Patient Record" Font-Bold="true" Font-Size="XX-Large"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col text-center">
                    <asp:Label ID="lblCAdress" runat="server"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col">
                    <asp:Label ID="lblId" runat="server"></asp:Label>
                </div>
                <div class="col-lg-2 text-end">
                    <asp:Label ID="lblHDateValue" runat="server"></asp:Label>
                </div>

            </div>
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
                                    <asp:Label ID="lblPnameValue" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Age/Sex:</td>
                                <%--<asp:Label ID="lblAge" runat="server" Text="Age/Sex:"></asp:Label></td>--%>
                                <td>
                                    <asp:Label ID="lblAgeValue" runat="server"></asp:Label></td>
                                <td>Marital Status:</td>
                                <%--<asp:Label ID="lblMarital" runat="server" Text="Marital Status:"></asp:Label></td>--%>
                                <td>
                                    <asp:Label ID="lblMaritalValue" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Occupation:</td>
                                <td>
                                    <asp:Label ID="lblOccupationValue" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>Address:</td>
                                <td>
                                    <asp:Label ID="lblAddressValue" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblPhoneNumber" runat="server" Text="Phone Number:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblPhoneNumberValue" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblEmail" runat="server" Text="Email ID:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblEmailValue" runat="server"></asp:Label></td>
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
                                <asp:Label ID="lblDentistBeforeValue" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblIfYes" runat="server" Text="If yes, for what?"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblIfYesValue" runat="server"></asp:Label></td>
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
                                <asp:Label ID="lblDibetesValue" runat="server"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAllergies" runat="server" Text="Allergies:"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAllergiesValue" runat="server"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAsthma" runat="server" Text="Asthma:"></asp:Label></td>
                            <td class="w-10">
                                <asp:Label ID="lblAsthmaValue" runat="server"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblHypertension" runat="server" Text="Hypertension:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblHypertensionValue" runat="server"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblPregnancy" runat="server" Text="Pregnancy:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblPregnancyValue" runat="server"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblOthers" runat="server" Text="Others:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblOthersValue" runat="server"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblCardiac" runat="server" Text="Cardiac Problem:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblCardiacValue" runat="server"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblThyroid" runat="server" Text="Thyroid:"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblThyroidValue" runat="server"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblHospital" runat="server" Text="Have you been hospitalized?"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblHospitalValue" runat="server"></asp:Label></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblYes" runat="server" Text="If yes, please give details"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblYesValue" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTrauma" runat="server" Text="Do you have history of abnormal bleeding with trauma? "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblTraumaValue" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblTraumaYes" runat="server" Text="If yes, please give details "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblTraumaYesValue" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMedication" runat="server" Text="Are you on any medication"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMedicationValue" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMedicationYes" runat="server" Text="If yes, please give details "></asp:Label></td>
                            <td>
                                <asp:Label ID="lblMedicationYesValue" runat="server"></asp:Label></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblfollowing" runat="server" Text="Do you have any of the following"></asp:Label></td>
                            <td>
                                <asp:Label ID="lblfollowingValue" runat="server"></asp:Label></td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-8">
                    <asp:Label ID="lblClinical" runat="server" Text="CLINICAL EXAMINATION:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Repeater ID="rptClinicalNotes" runat="server">
                    <ItemTemplate>
                        <div class="clinical-note">
                            <asp:Label ID="lblSerialNo" runat="server" Text='<%# (Container.ItemIndex + 1).ToString() + ". " %>' />
                            <asp:Label ID="lblNote" runat="server" Text='<%# Eval("Notes") %>' />
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                </div>
            </div>
            <%--<div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblValue2" runat="server"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblValue3" runat="server"></asp:Label>
                </div>
            </div>--%>
            <%--<div class="row mb-2">
                <div class="col-lg-8">
                    <asp:Label ID="lblTreatment" runat="server" Text="TREATMENT PLAN:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <table class="table table-bordered">
                        <tr>

                            <asp:Label ID="lblTreatmentValue" runat="server" CssClass="form-control"></asp:Label>

                        </tr>
                    </table>
                </div>
            </div>--%>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPlan" runat="server" Text="TREATMENT DETAILS:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                    <%--<table class="table table-bordered">

                        <tr>
                            <th>
                                <asp:Label ID="lblDate" runat="server" Text="Date:"></asp:Label></th>
                            <th>
                                <asp:Label ID="lblTreatmentName" runat="server" Text="Treatment Name:"></asp:Label></th>
                            <th>
                                <asp:Label ID="lblFurtherValue" runat="server" Text="Further Treatment Advised:"></asp:Label></th>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblDate1" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName1" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblFurtherValue1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDate2" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName2" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblFurtherValue2" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDate3" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName3" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblFurtherValue3" runat="server"></asp:Label>
                            </td>
                        </tr>
                    </table>--%>
                    <asp:Repeater ID="rptTreatmentDetails" runat="server">
                    <HeaderTemplate>
                        <table class="table table-bordered">
                            <tr>
                                <th><asp:Label ID="lblDate" runat="server" Text="Date:"></asp:Label></th>
                                <th><asp:Label ID="lblTreatmentName" runat="server" Text="Treatment Name:"></asp:Label></th>
                                <th><asp:Label ID="lblFurtherValue" runat="server" Text="Further Treatment Advised:"></asp:Label></th>
                            </tr>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td><asp:Label ID="lblDate" runat="server" Text='<%# Eval("AppointmentDate", "{0:yyyy-MM-dd}") %>' /></td>
                            <td><asp:Label ID="lblTreatmentName" runat="server" Text='<%# Eval("TreatmentPlanName") %>' /></td>
                            <td><asp:Label ID="lblFurtherValue" runat="server" Text='<%# Eval("MedicationNotes") %>' /></td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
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
treatment, will not hold either the treating doctor or the hospital authority responsible"
                        ></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPoint4" runat="server" Text="4. I am willing to undergo the treatment"
                        ></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPoint5" runat="server" Text="I hereby specify that the medical information provided to the doctor is the best of my knowledge"
                        ></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
            </div>
            <div class="row mb-2"></div>
            <div class="row mb-2"></div>
            <div class="row mb-2">
                <div class="col text-lg-start">
                    <asp:Label ID="lblPoint6" runat="server" Text="Doctor Signature"></asp:Label>
                </div>
                <div class="col text-end">
                    <asp:Label ID="lblPoint7" runat="server" Text="Patient Signature"></asp:Label>
                </div>
            </div>

            <%-- <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblFurther" runat="server" Text="FURTHER TREATMENT ADVISED:" Font-Bold="true" Font-Size="Larger"></asp:Label>
                </div>
            </div>--%>
            <%--<div class="row mb-2">
                <div class="col">
                    <table class="table table-bordered">
                        <tr>

                            <asp:Label ID="lblFurtherValue" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:Label>
                        </tr>
                    </table>

                </div>
            </div>--%>
        </asp:Panel>
    </div>

</asp:Content>
