<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PaymentReceipt.aspx.cs" Inherits="CMS_Web.PaymentReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <%--<link href="Css/CommonCss.css" rel="stylesheet" />--%>
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <style>
        /* Container for the receipt */
        .receipt-container {
            width: 15cm; /* Set width to 10 cm */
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

        .logo-container {
            margin-bottom: 20px;
        }

        .clinic-logo {
            width: 120px; /* Adjust size as needed */
            height: auto;
        }

        .patient-info p {
            margin: 0;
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
                border: 1px solid #ddd; /* Border for table cells */
                padding: 8px; /* Add padding inside cells for better spacing */
                text-align: right;
                font-family: Arial, sans-serif; /* Consistent font family */
                font-size: 15px; /* Consistent font size */
                color: #333; /* Consistent text color */
            }


            .invoice-details-section th {
                background-color: #007bff; /* Light background for table headers */
                text-align: center; /* Center-align text in headers */
                font-weight: bold; /* Make header text bold */
            }

            .invoice-details-section td {
                text-align: right; /* Right-align text in table cells */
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
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="receipt-container">
        <!-- Header -->
        <header class="receipt-header">
            <div class="header-left">
                <div class="logo-container">
                    <img src="Images/LogoofAura.png" alt="Clinic Logo" class="clinic-logo" />
                </div>
                <%-- <div class="patient-info">
                    <p>Sarjapur Road, Bengaluru, Karnataka-560040</p>
                </div>--%>
                <div class="patient-info">
                    <p><strong>Billing To:</strong></p>
                    <asp:Label ID="lblPatientName" runat="server" CssClass="patient-name">></asp:Label>
                    <asp:Label ID="lblPatientAddress" runat="server" CssClass="patient-address"></asp:Label>
                </div>
            </div>
            <div class="header-right">
                <h1>Invoice</h1>
                <div class="invoice-details">
                    <p>
                        <strong>Invoice No:</strong>
                        <asp:Label ID="lblInvoiceNumber" runat="server"></asp:Label>
                    </p>
                    <p>
                        <strong>Dated Issued:</strong>
                        <asp:Label ID="lblDateIssued" runat="server"></asp:Label>
                    </p>
                </div>
            </div>
        </header>

        <div class="invoice-details-section">
            <table>
                <thead>
                    <tr>
                        <th>Treatment Plan</th>
                        <th>Payment Mode</th>
                        <th>Total Amount</th>
                        <th>Amount Paid</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptInvoiceDetails" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("TreatmentPlan") %></td>
                                <td><%# Eval("PaymentMode") %></td>
                                <td><%# Eval("TotalAmount", "{0:C}") %></td>
                                <td><%# Eval("PaidAmount", "{0:C}") %></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <div class="invoice-summary">
            <p>
                SUBTOTAL:
                <asp:Label ID="lblSubtotal" runat="server"></asp:Label>
            </p>
            <p>
                TAX:
                <asp:Label ID="lblTax" runat="server"></asp:Label>
            </p>
            <p>
                TOTAL PRICE:
                <asp:Label ID="lblTotalPrice" runat="server"></asp:Label>
            </p>
        </div>
        <div class="print-button">
            <button type="button" <%--onclick="printReceipt()"--%>>Print</button>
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
   <%-- <script>
        function printReceipt() {
            var printWindow = window.open('', '', 'height=300,width=400');
            printWindow.document.write('<html><head><title>Print Receipt</title>');
            printWindow.document.write('<link href="Content/bootstrap.min.css" rel="stylesheet" />'); // Include any necessary CSS
            printWindow.document.write('<style>');
            printWindow.document.write('body { font-family: Arial, sans-serif; }');
            printWindow.document.write('.receipt-container { width: 100%; margin: 0; padding: 20px; border: none; box-shadow: none; }');
            printWindow.document.write('.invoice-summary { text-align: right; font-size: 12px; color: #5bc0de; font-weight: bold; }');
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(document.querySelector('.receipt-container').innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
        }
    </script>--%>
</asp:Content>
