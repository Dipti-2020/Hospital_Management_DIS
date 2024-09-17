<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PaymentReceipt.aspx.cs" Inherits="CMS_Web.PaymentReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%--<link href="Css/CommonCss.css" rel="stylesheet" />--%>
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <style>
        /* Container for the receipt */
        .receipt-container {
            width: 20cm; /* Set width */
            height: 20cm; /* Set height */
            margin: 0 auto;
            font-family: Arial, sans-serif;
            background-color: #f9f9f9;
            color: #333;
            border: 3px solid #000;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
            box-sizing: border-box;
            overflow: hidden;
            display: flex;
            flex-direction: column;
            justify-content: space-between;
            
        }

        /* Header styling */
        /* Header styling */
        /* General header styling */
        .receipt-header {
            position: relative; /* Allow for absolute positioning of address */
            padding: 20px; /* Adjust padding around header */
            border-bottom: 1px solid #ddd;
            background-color: #fff; /* Background color for header */
        }

        /* Logo and message styling */
        .logo-message-container {
            text-align: center; /* Center the logo and message horizontally */
            margin-bottom: 40px; /* Space between logo/message and address */
        }

        /* Logo container styling */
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
        /* Logo styling */
        .clinic-logo {
            width: 120px; /* Set logo width */
            height: auto; /* Maintain aspect ratio */
        }

        /* Message styling */
        .message {
            margin-top: 5px; /* Space between logo and message */
            font-size: 16px; /* Adjust font size as needed */
            color: #333; /* Adjust text color as needed */
        }

        /* Address styling */
        .address {
            position: absolute; /* Position relative to the header */
            bottom: 20px; /* Distance from the bottom */
            right: 20px; /* Distance from the right edge */
            text-align: right; /* Align text to the right */
            font-size: 14px; /* Adjust font size as needed */
            color: #333; /* Adjust text color as needed */
            font-weight: normal; /* Ensure text is not bold */
        }

            /* Remove margin from paragraphs in address section */
            .address p {
                margin: 0; /* Remove margin */
                padding: 0; /* Remove padding */
            }
        /* Container for details */
        .details-container {
            margin: 20px; /* Space around the container */
        }

        /* Header styling */
        .details-header {
            display: flex; /* Use flexbox for layout */
            justify-content: space-between; /* Space out header items */
            margin-bottom: 0; /* Space below the header */
            padding-bottom: 0; /* Padding for spacing */
            /*border-bottom: 2px solid #000; */ /* Bottom border for separation */
            /*background-color: #f1f1f1;*/ /* Background color for header */
            padding-left: 10px;
        }

        /* Header item styling */
        .header-item {
            flex: 1; /* Take equal space for each header item */
            text-align: left; /* Center text within each item */
            font-weight: bold; /* Bold font for headers */
            padding: 10px; /* Padding around text */
            /* Right border to separate items */
        }

            /* Remove right border from last item */
            .header-item:last-child {
                border-right: none;
            }

        /* Content area styling */
        .details-content {
            display: flex; /* Use flexbox for layout */
            justify-content: space-between; /* Space out sections */
            padding: 0; /* Padding inside content */
        }

        /* Section styling */
        .details-section {
            width: 50%; /* Take up almost half the width */
            padding: 0px; /* Padding inside each section */
        }

            /* Text styling inside sections */
            .details-section p {
                margin: 0; /* Margin between paragraphs */
                font-size: 14px; /* Font size for text */
            }

            /* Strong tag styling for labels */
            .details-section strong {
                font-weight: bold; /* Ensure strong tags are bold */
            }
        /* Section styling */
        .invoice-details-section {
            margin: 20px 0; /* Margin around the section */
        }

        /* Section header styling */
        .section-header {
            font-size: 17px; /* Font size for the header */
            font-weight: bold; /* Bold text */
            margin-bottom: 10px; /* Space below the header */
            color: #333; /* Text color */
        }

        /* Table styling */
        .invoice-details-section table {
            width: 100%; /* Full width of the container */
            border-collapse: collapse; /* Collapse table borders */
        }

        /* Table header styling */
        .invoice-details-section th {
            background-color: #f2f2f2; /* Light background color for header */
            border: 2px solid #ddd; /* Border around table header */
            padding: 10px; /* Padding inside header cells */
            text-align: center; /* Center align text in header */
            font-weight: bold; /* Bold text in header */
        }

        /* Table data cell styling */
        .invoice-details-section td {
            border: 1px solid #ddd; /* Border around table data cells */
            padding: 10px; /* Padding inside data cells */
            text-align: right; /* Right align text in data cells */
        }

        /* Alternating row colors for readability */
        .invoice-details-section tbody tr:nth-child(even) {
            background-color: #f9f9f9; /* Light background for even rows */
        }

        .invoice-details-section tbody tr:nth-child(odd) {
            background-color: #fff; /* White background for odd rows */
        }

        /* Ensure the last row does not have extra border on bottom */
        .invoice-details-section tr:last-child td {
            border-bottom: none; /* Remove border from the bottom of the last row */
        }

        .summary-left {
            display: flex; /* Use flexbox for layout */
            flex-direction: column; /* Stack items vertically */
            gap: 10px; /* Space between items */
        }

            /* Summary paragraph styling */
            .summary-left p {
                margin: 0; /* Remove margin around paragraphs */
                font-size: 14px; /* Font size for text */
            }

                /* Ensure labels are styled consistently */
                .summary-left p asp\:label {
                    font-weight: normal; /* Regular font weight for labels */
                    margin-left: 5px; /* Space between label text and value */
                }

        .invoice-summary {
            margin: 20px 0; /* Margin around the summary section */
            font-size: 14px; /* Font size for summary text */
            color: #333; /* Text color */
        }
        /* Container for the receipt */


        /* Footer styling */
        .receipt-footer {
            text-align: center;
            padding: 10px; /* Padding inside the footer */
            background-color: #f9f9f9; /* Background color of the footer */
            border-top: 1px solid #ddd; /* Border on top of the footer */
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
                margin: 10px 0; /* Margin around paragraphs */
                font-size: 12px; /* Font size for footer text */
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="print-button">
            <hr />
            <button onclick="printReceipt()">Print Receipt</button>
        </div>
    </div>
    <asp:Panel ID="PrintPanel" runat="server">
        <div class="receipt-container">
            <!-- Header -->
            <header class="receipt-header">
                <%--<div class="header-content">--%>
                <div class="logo-container">
                    <img src="Images/LogoofAura.png" alt="Clinic Logo" class="clinic-logo" />
                    <div class="message">Saving Smiles! Enriching Lives</div>
                </div>
                <div class="info-container">
                    <div class="doctor-info">
                        <asp:Label ID="lblDoctor" runat="server"></asp:Label>
                    </div>
                    <div class="address">
                        <p>119/A, Doddakannelli-Chikkanayakanahalli Rd,</p>
                        <p>Doddakannelli, Bangalore - 560035</p>
                        <p>Phone: +91-9008509704</p>
                        <p>Email: docaura.dc@gmail.com</p>
                    </div>
                </div>
                <%--</div>--%>
            </header>

            <%--<div class="details-container">
                <div class="details-header">
                    <div class="header-item">
                        <span>Patient Details</span>
                    </div>
                    <div class="header-item">
                        <span>Invoice Details</span>
                    </div>
                </div>
                <div class="details-content">
                    <div class="details-section patient-details">
                        <p><strong>Name:</strong> <asp:Label ID="lblPatientName" runat="server"></asp:Label></p>
                        <p><strong>Address:</strong> <asp:Label ID="lblPatientAddress" runat="server"></asp:Label></p>
                        <p><strong>Phone:</strong> <asp:Label ID="lblPatientPhone" runat="server"></asp:Label></p>
                    </div>
                    <div class="details-section invoice-details">
                        <p><strong>Invoice No:</strong> <asp:Label ID="lblInvoiceNumber" runat="server"></asp:Label></p>
                        <p><strong>Date:</strong> <asp:Label ID="lblDateIssued" runat="server"></asp:Label></p>
                    </div>
                </div>
            </div>--%>
            <div class="details-container">
                <div class="details-header">
                    <div class="header-item">
                        <span>Patient Details</span>
                    </div>
                    <div class="header-item">
                        <span>Invoice Details</span>
                    </div>
                </div>
                <div class="details-content">
                    <div class="details-section patient-details">
                        <p>
                            <strong>Name:</strong>
                            <asp:Label ID="lblPatientName" runat="server"></asp:Label>
                        </p>
                        <p>
                            <strong>Address:</strong>
                            <asp:Label ID="lblPatientAddress" runat="server"></asp:Label>
                        </p>
                        <p>
                            <strong>Phone:</strong>
                            <asp:Label ID="lblPatientPhone" runat="server"></asp:Label>
                        </p>
                    </div>
                    <div class="details-section invoice-details">
                        <p>
                            <strong>Invoice No:</strong>
                            <asp:Label ID="lblInvoiceNumber" runat="server"></asp:Label>
                        </p>
                        <p>
                            <strong>Date:</strong>
                            <asp:Label ID="lblDateIssued" runat="server"></asp:Label>
                        </p>
                    </div>
                </div>
            </div>


            <div class="invoice-details-section">
                <h2 class="section-header">Dental Clinic Treatment Details:</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Treatment Plan</th>
                            <th>Treatment Amount</th>
                            <th>GST Amount</th>
                            <th>Total Amount</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptInvoiceDetails" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("TreatmentPlanName") %></td>
                                    <td><%# Eval("TotalAmountToPay") %></td>
                                    <td><%# Eval("TaxAmount") %></td>
                                    <td><%# Eval("TotalAmtWithTax") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="invoice-details-section">
                <h2 class="section-header">Payment Details:</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Transaction ID</th>
                            <th>Date</th>
                            <th>Payment Method</th>
                            <th>Payment Amount</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptPaymentDetails" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("TransactionID") %></td>
                                    <td><%# Eval("Date") %></td>
                                    <td><%# Eval("PaymentMethod") %></td>
                                    <td><%# Eval("AmountPaid") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="invoice-summary">
                <div class="summary-left">
                    <p>
                        Total Paid:
                        <asp:Label ID="lblSubtotal" runat="server"></asp:Label>
                    </p>
                    <p>
                        Balance Amount:
                        <asp:Label ID="lblBalance" runat="server"></asp:Label>
                    </p>
                </div>
            </div>

            <footer class="receipt-footer">
                <div class="footer-content">
                    <div class="footer-Center">
                        <p>Thank you for choosing Aura Dental Clinic, Saving Smiles! Enriching Lives</p>
                        <p>For any inquiries, please contact us at +91-9008509704 or mail us at docaura.dc@gmail.com</p>
                    </div>
                </div>
            </footer>

        </div>
    </asp:Panel>

    <script type="text/javascript">
        // JavaScript function for printing the receipt
        function printReceipt() {
            // Create a new window
            var printWindow = window.open('', '_blank');

            // Write HTML content to the new window
            printWindow.document.open();
            printWindow.document.write('<html><head><title>Print Receipt</title>');
            printWindow.document.write('<link href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0/css/bootstrap.min.css" rel="stylesheet">');
            printWindow.document.write('<style>' + document.querySelector('style').innerHTML + '</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write(document.querySelector('.receipt-container').outerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();

            // Wait for the content to load, then trigger print
            printWindow.onload = function () {
                printWindow.focus();
                printWindow.print();
                printWindow.close();
            };
        }
    </script>
</asp:Content>
