<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PaymentReceipt.aspx.cs" Inherits="CMS_Web.PaymentReceipt" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/ReceiptCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script type="text/javascript">
        function printReceipt() {
            // Get the content of the PrintPanel
            var printContent = document.getElementById('<%= PrintPanel.ClientID %>').innerHTML;

            // Create a new window for printing
            var printWindow = window.open('', '', 'height=600,width=800');

            printWindow.document.open();
            printWindow.document.write('<html><head><title>Print Receipt</title>');
            printWindow.document.write('<link href="Content/bootstrap.min.css" rel="stylesheet" />'); // Include Bootstrap CSS
            printWindow.document.write('<link href="Css/ReceiptCss.css" rel="stylesheet" />'); // Include Receipt CSS
            printWindow.document.write('<style>');
            printWindow.document.write('@media print {');
            printWindow.document.write('.invoice-summary, .receipt-footer { page-break-inside: avoid; }');
            printWindow.document.write('.receipt-container { max-height: 95vh; overflow: hidden; margin-bottom: 50px; }');
            printWindow.document.write('}</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write(printContent);
            printWindow.document.write('</body></html>');

            // Close the document and trigger the print dialog
            printWindow.document.close();
            printWindow.focus();
            printWindow.print();
        }
</script>
    <style>
        @media print {
            .invoice-summary, .receipt-footer {
                display: flex;
                flex-direction: column;
                page-break-inside: avoid;
            }

            .receipt-container {
                max-height: 95vh; /* Adjust as necessary */
                overflow: hidden;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="print-button">
            <hr />
            <button onclick="printReceipt()">Print Receipt</button>
            <asp:Button ID="btnPayment" runat="server" Text="Back to Add Payment" class="form-group btnStyle" Width="180px" BackColor="#157ede" ForeColor="White" OnClick="btnPayment_Click"/>
        </div>
    </div>
    <asp:Panel ID="PrintPanel" runat="server">
        <div class="receipt-container">
            <!-- Header -->
            <%--<header class="receipt-header">--%>
            <%--<div class="header-content">--%>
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
                                    <td><%# Eval("TotalAmountToPay") %></td>
                                    <td><%# Eval("TaxPercentage") %></td>
                                    <td><%# Eval("TotalAmtWithTax") %></td>

                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="invoice-details-section">
                <h2 class="section-header">Payment Details:</h2>
                <table class="payment-table">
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
                                    <td><%# Convert.ToDateTime(Eval("Date")).ToString("dd/MM/yyyy") %></td>
                                    <td><%# Eval("PaymentMethod") %></td>
                                    <td><%# Eval("AmountPaid") %></td>
                                </tr>
                            </ItemTemplate>
                        </asp:Repeater>
                    </tbody>
                </table>
            </div>

            <div class="invoice-summary">
                <div class="summary-right me-5">
                    <p>
                        <asp:Label ID="lblTotal" runat="server" Text="Total Paid   :" CssClass="me-3"></asp:Label>
                       <asp:Label ID="lblSubtotal" runat="server"></asp:Label>
                        
                    </p>
                    <p>
                        <asp:Label ID="lblBal" runat="server" Text="Balance Amount  :" CssClass="me-3"></asp:Label>
                       
                        <asp:Label ID="lblBalance" runat="server"></asp:Label>
                    </p>
                </div>
            </div>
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
