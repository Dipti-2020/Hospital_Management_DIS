<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="ConsolidatedPayment_Receipt.aspx.cs" Inherits="CMS_Web.ConsolidatedPayment_Receipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/ReceiptCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script type="text/javascript">
        function printConsolidatedReceipt() {
            var printContent = document.getElementById('<%= PrintPanel.ClientID %>').innerHTML;
            var printWindow = window.open('', '', 'height=600,width=800');
            printWindow.document.open();
            printWindow.document.write('<html><head><title>Print Consolidated Receipt</title>');
            printWindow.document.write('<link href="Content/bootstrap.min.css" rel="stylesheet" />');
            printWindow.document.write('<link href="Css/ReceiptCss.css" rel="stylesheet" />');
            printWindow.document.write('<style>@media print {.invoice-summary, .receipt-footer { page-break-inside: avoid; } .receipt-container { max-height: 95vh; overflow: hidden; margin-bottom: 50px; }} </style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write(printContent);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="print-button">
            <hr />
            <asp:Button ID="btnBack" runat="server" Text="Back" class="form-group btnStyle" Width="100px" BackColor="#157ede" ForeColor="White" OnClick="btnBack_Click"/>

            <button onclick="printConsolidatedReceipt()">Print Receipt</button>
        </div>
    </div>

    <asp:Panel ID="PrintPanel" runat="server">
        <div class="receipt-container">
            <!-- Header Section -->
            <div class="logo-container">
                <img src="Images/LogoofAura.png" alt="Clinic Logo" class="clinic-logo" />
                <div class="message">Saving Smiles! Enriching Lives</div>
            </div>

            <div class="info-container">
                <div class="contact-info">
                    <p>
                        <asp:Label ID="lblDoctor" runat="server" Font-Bold="true"></asp:Label>
                    </p>
                    <p>Dental Surgeon</p>
                </div>
                <div class="address">
                    <p>119/A, Doddakannelli-Chikkanayakanahalli Rd,</p>
                    <p>Doddakannelli, Bangalore - 560035</p>
                    <p>Phone: +91-9008509704</p>
                    <p>Email: docaura.dc@gmail.com</p>
                </div>
            </div>
            <hr />

            <!-- Patient Info Section -->
            <div class="invoice-details-section">
                <table class="patient-invoice-table">
                    <thead>
                        <tr>
                            <th>Patient Details</th>
                            <th>Invoice Details</th>
                        </tr>
                    </thead>
                </table>

                <div class="details-content">
                    <div class="details-section patient-details m-2">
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
                    <div class="details-section invoice-details m-3">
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
            <hr />

            <!-- Treatment Details Table -->
            <div class="invoice-details-section">
                <h2 class="section-header">Dental Clinic Treatment Details:</h2>
                <table class="treatment-table">
                    <thead>
                        <tr>
                            <th>Treatment Plan</th>
                            <th>Treatment Amount</th>
                            <th>GST</th>
                            <th>Total Amount</th>
                        </tr>
                    </thead>
                    <tbody>
                        <asp:Repeater ID="rptInvoiceDetails" runat="server">
                            <ItemTemplate>
                                <tr>
                                    <td><%# Eval("TreatmentPlanName") %></td>
                                    <td><%# Eval("TotalAmount") %></td>
                                    <td><%# Eval("TaxPercentage") %></td>
                                    <td><%# Eval("AmountWithTax") %></td>

                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>
            <div class="invoice-summary">
                <div class="summary-right me-5">
                    <p>
                        <strong>Total Treatment Amount: </strong>
                        <asp:Label ID="lblTotalTreatmentAmount" runat="server"></asp:Label>
                    </p>
                </div>
            </div>

            <!-- Payment Details Table -->
            <div class="invoice-details-section">
                <h2 class="section-header">Payment Details:</h2>
                <table class="payment-table">
                    <thead>
                        <tr>
                            <th>Treatment Plan Name</th>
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
                                    <td><%# Eval("TreatmentPlanName") %></td>
                                    <td><%# Eval("TransactionID") %></td>
                                    <td><%# Convert.ToDateTime(Eval("Date")).ToString("dd/MM/yyyy") %></td>
                                    <td><%# Eval("PaymentMethod") %></td>
                                    <td><%# Eval("AmountPaid") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>


            <!-- Invoice Summary -->
            <div class="invoice-summary">
                <div class="summary-right me-5">
                    <p>
                        <strong>Total Paid: </strong>
                        <asp:Label ID="lblTotalPaid" runat="server"></asp:Label>
                    </p>
                    <p>
                        <strong>Balance Amount: </strong>
                        <asp:Label ID="lblBalanceAmount" runat="server"></asp:Label>
                    </p>
                </div>
            </div>

            <!-- Footer Section -->
            <div class="invoice-summary">
                <div class="summary-right">
                    <p>
                        (Doctor's Signature)
    
                    </p>
                </div>
            </div>

            <footer class="receipt-footer">
                <div class="footer-content">
                    <div class="footer-Center text-center">
                        <p>Thank you for choosing Aura Dental Clinic, Saving Smiles! Enriching Lives</p>
                        <p>For any inquiries, please contact us at +91-9008509704 or mail us at docaura.dc@gmail.com</p>
                    </div>
                </div>
            </footer>
        </div>
    </asp:Panel>
</asp:Content>
