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
    height: 30cm; /* Set height */
    margin: 0 auto;
    font-family: Arial, sans-serif;
    background-color: #f9f9f9;
    color: #333;
    border: 3px solid #000;
    box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
    padding: 20px;
    box-sizing: border-box;
    overflow: hidden;
    position: relative;
    display: flex;
    flex-direction: column;
    justify-content: space-between;
}

/* Header section */
.receipt-header {
    background-color: #ffffff;
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    padding: 10px 20px;
    border-bottom: 1px solid #ddd;
}

.header-left {
    display: flex;
    flex-direction: column;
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
    width: 120px;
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
    display: block;
    margin: 0;
    padding: 0;
}

.header-right {
    text-align: right;
}

.header-right h1 {
    margin: 0;
    font-size: 36px;
    font-weight: bold;
    color: #333;
}

/* Table styling */
.invoice-details-section {
    margin: 10px 0; /* Reduced margin to decrease gap */
}

.invoice-details-section table {
    width: 100%;
    border-collapse: collapse;
}

.invoice-details-section th,
.invoice-details-section td {
    border: 2px solid #ddd;
    padding: 8px;
    text-align: right;
    font-size: 15px;
    color: #333;
}

.invoice-details-section th {
    background-color: #d3d3d3;
    text-align: center;
    font-weight: bold;
    border: 2px solid #000;
}

/* Adjustments for summary section */
.invoice-summary {
    margin: 10px 0; /* Reduced margin to decrease gap */
    font-size: 12px;
    color: #5bc0de;
    display: flex;
    justify-content: space-between;
}

.summary-left p {
    margin: 5px 0;
    font-weight: bold;
}

.summary-right p {
    margin: 5px 0;
    text-align: right;
}

/* Footer styling */
.receipt-footer {
    text-align: center;
    padding: 20px;
    background-color: #f9f9f9;
}

.footer-content {
    display: flex;
    justify-content: center;
}

.footer-Center {
    max-width: 800px;
    margin: 0 auto;
}

.footer-Center p {
    margin: 10px 0;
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
                        <p><strong>Date:</strong> <asp:Label ID="lblDateIssued" runat="server"></asp:Label></p>
                    </div>
                </div>
            </div>

            <div class="invoice-details-section">
                <h2 class="section-header">Dental Clinic Treatment Details</h2>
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
                <h2 class="section-header">Payment Details</h2>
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
                    <p>Total Paid: <asp:Label ID="lblSubtotal" runat="server"></asp:Label></p>
                    <p>Balance Amount: <asp:Label ID="lblBalance" runat="server"></asp:Label></p>
                </div>
                <%--<div class="summary-right">
                    <p>(Doctor's Signature)</p>
                </div>--%>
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
