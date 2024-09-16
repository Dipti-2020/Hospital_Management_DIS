<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PaymentReceipt.aspx.cs" Inherits="CMS_Web.PaymentReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%--<link href="Css/CommonCss.css" rel="stylesheet" />--%>
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <style>
        /* Container for the receipt */
        .receipt-container {
            width: 20cm; /* Set width to 10 cm */
            height: 20cm; /* Set height to 20 cm */
            margin: 0 auto;
            font-family: Arial, sans-serif;
            background-color: #f9f9f9;
            color: #333;
            border: 3px solid #000;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
            box-sizing: border-box; /* Include padding and border in the container's total width and height */
            overflow: hidden; /* Prevents content from overflowing */
            position: relative; /* Allows positioning of footer at the bottom */
            display: flex;
            flex-direction: column;
            justify-content: space-between;
        }

        /* Header section */
        .receipt-header {
            width: calc(100% + 10px);
            background-color: #ffffff; /* White background for the header */
            display: flex;
            justify-content: space-between;
            align-items: flex-start;
            padding: 10px 20px;
            box-sizing: border-box;
            border-bottom: 1px solid #ddd;
        }

        .header-left {
            display: flex;
            flex-direction: column;
            flex: 2;
        }

        .info-container {
            display: flex;
            justify-content: space-between;
            margin-top: 10px;
        }

        .logo-container {
            margin-bottom: 20px;
        }

        .clinic-logo {
            width: 120px; /* Adjust size as needed */
            height: auto;
        }

        .patient-info p {
            margin: 0;
            padding: 0;
        }

        .message {
            margin-top: 10px;
        }

        .patient-name,
        .patient-address {
            display: block; /* Ensures labels are on separate lines */
            margin: 0;
            padding: 0;
        }

        .header-right {
            flex: 1;
            text-align: right;
        }

            .header-right h1 {
                margin: 0;
                font-size: 36px; /* Adjust font size as needed */
                font-weight: bold; /* Make text bold */
                color: #333;
            }

        .invoice-details {
            font-size: 12px;
        }

            .invoice-details p {
                margin: 5px 0;
            }

        /* Table styling */
        .invoice-details-section {
            margin: 20px 0;
            flex: 1; /* Allow table section to take available space */
        }

            .invoice-details-section table {
                width: 100%;
                border-collapse: collapse; /* Ensures borders are collapsed into a single border */
            }

            .invoice-details-section th,
            .invoice-details-section td {
                border: 2px solid #ddd; /* Border for table cells */
                padding: 8px; /* Add padding inside cells for better spacing */
                text-align: right;
                font-family: Arial, sans-serif; /* Consistent font family */
                font-size: 15px; /* Consistent font size */
                color: #333; /* Consistent text color */
            }


            .invoice-details-section th {
                background-color: #d3d3d3; /* Light background for table headers */
                text-align: center; /* Center-align text in headers */
                font-weight: bold; /* Make header text bold */
                border: 2px solid #000000;
            }

            .invoice-details-section td {
                text-align: right; /* Right-align text in table cells */
            }

        .doctor-info, .address {
            flex: 1;
            margin: 0;
        }

        .contact-info {
            text-align: left;
        }

        .address {
            text-align: right;
        }

            .address p {
                margin: 0; /* Removes margin around paragraphs */
                padding: 0; /* Removes padding around paragraphs */
                white-space: nowrap;
            }
        /* Footer section */
        .receipt-footer {
            width: calc(100% + 10px);
            display: flex;
            flex-direction: column;
            justify-content: flex-end; /* Aligns items to the bottom */
            padding: 10px 0; /* Adjust padding for a tighter fit */
            font-size: 12px; /* Adjust font size for better fit */
            border-top: 1px solid #ddd;
            margin-top: auto; /* Push footer to the bottom of the container */
            flex: 0 0 auto; /* Prevent footer from growing */
            box-sizing: border-box;
        }

        .footer-content {
            display: flex;
            justify-content: space-between; /* Distribute space between address and signature */
            align-items: flex-start;
        }

        .footer-left,
        .footer-right {
            width: 45%; /* Adjust width for each section */
        }

            .footer-left p,
            .footer-right p {
                margin: 0; /* Margin for each paragraph */
            }

        .footer-right {
            text-align: right; /* Right-align text in the right section */
        }

        .footer-signature {
            border-top: 1px solid #333; /* Add a line below the signature */
            padding-top: 5px; /* Padding above the line */
        }

        .invoice-summary {
            margin: 20px 0;
            text-align: center; /* Center-align text */
            font-size: 12px; /* Match font size with table */
            font-family: Arial, sans-serif; /* Match font category with table */
            color: #5bc0de; /* Match text color with table */
        }

            .invoice-summary p {
                margin: 5px 0; /* Margin for spacing between lines */
                /*color: #5bc0de;*/ /* Light blue text color */
                font-weight: bold; /* Make text bold */
            }

        .section-header {
            font-size: 18px; /* Adjust font size as needed */
            font-weight: bold; /* Makes the header bold */
            margin-bottom: 0px; /* Space below the header */
            text-align: left; /* Center-aligns the header */
        }

        .table-header {
            background-color: #d3d3d3; /* Slightly different background for section headers */
            text-align: center; /* Center-align text for section headers */
            font-size: 18px; /* Larger font size for section headers */
            padding: 10px 0; /* Padding for section headers */
            border: 2px solid #ddd; /* Border for section headers */
        }
        .details-container {
    width: 100%;
    margin: 20px 0;
}

.details-header {
    display: flex;
    justify-content: space-between;
    /*border-bottom: 2px solid #157ede;*/ /* Underline for the header */
    padding-bottom: 5px;
    margin-bottom: 5px;
    font-weight: bold;
    font-size: 18px;
}

.header-item {
    flex: 1;
    text-align: left;
}

.details-content {
    display: flex;
    justify-content: space-between;
}

.details-section {
    width: 48%; /* Adjust if needed */
}

.patient-details {
    /* Additional styles if necessary */
}

.invoice-details {
    /* Additional styles if necessary */
}

.details-section p {
    margin: 5px 0;
}

.details-section strong {
    font-weight: bold;
}

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="print-button">
            <button onclick="printReceipt()">Print Receipt</button>
        </div>
    </div>
    <asp:Panel ID="PrintPanel" runat="server">
        <div class="receipt-container">
            <!-- Header -->
            <header class="receipt-header">
                <div class="header-left">
                    <div class="logo-container text-center">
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
                </div>
            </header>
         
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
            <p><strong>Name:</strong> <asp:Label ID="lblPatientName" runat="server"></asp:Label></p>
            <p><strong>Address:</strong> <asp:Label ID="lblPatientAddress" runat="server"></asp:Label></p>
            <p><strong>Phone:</strong> <asp:Label ID="lblPatientPhone" runat="server"></asp:Label></p>
        </div>
        <div class="details-section invoice-details">
            <p><strong>Invoice No:</strong> <asp:Label ID="lblInvoiceNumber" runat="server"></asp:Label></p>
            <p><strong>Date Issued:</strong> <asp:Label ID="lblDateIssued" runat="server"></asp:Label></p>
        </div>
    </div>
</div>

            <div class="invoice-details-section">
                <h2 class="section-header">Dental Clinic Treatment Details</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Treatment Plan</th>
                            <th>Net Amount</th>
                            <th>Tax%</th>
                            <th>Tax Amount</th>
                            <th>Total Amount</th>

                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptInvoiceDetails" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("TreatmentPlanName") %></td>
                                    <td><%# Eval("TotalAmountToPay") %></td>
                                    <td><%# Eval("TaxPercentage") %></td>
                                    <td><%# Eval("TaxAmount") %></td>
                                    <td><%# Eval("TotalAmtWithTax") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <div class="invoice-details-section">
                <table>
                    <thead>
                        <tr>
                            <th>TransactionID</th>
                            <th>Date</th>
                            <th>Payment Type</th>
                            <th>Amount</th>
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
                <p>
                    Total Paid:
                <asp:Label ID="lblSubtotal" runat="server"></asp:Label>
                </p>
                <p>
                    Balance Amount:
                <asp:Label ID="lblBalance" runat="server"></asp:Label>
                </p>
            </div>
            <footer class="receipt-footer">
                <div class="footer-content">
                    <div class="footer-left">
                        <p>Aura Dental Clinic, Bengaluru, Karnataka-560040</p>
                    </div>
                    <div class="footer-right">
                        <p>Signature: ________________________</p>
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
