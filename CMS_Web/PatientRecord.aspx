<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="PatientRecord.aspx.cs" Inherits="CMS_Web.PatientRecord" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <style>
        .table {
            width: 100%;
            border-collapse: collapse;
        }

        .table-bordered {
            border: 1px solid #dee2e6;
        }

            .table-bordered th, .table-bordered td {
                border: 1px solid #dee2e6;
                padding: 0.75rem;
                vertical-align: middle;
            }

        .table td {
            vertical-align: middle;
        }

        /*.table .w-25 {
            width: 25%;
        }*/
        /*
        .table .w-75 {
            width: 75%;
        }*/
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblRecord" runat="server" Text="Patient Record" CssClass="HeadingLabel"></asp:Label>
        </div>


        <div class="row">
            <div class="col text-end">
                <!-- Print Button -->
                <asp:Button ID="btnPrintReport" runat="server" Text="Print Report" OnClick="btnPrintReport_Click" />
            </div>
        </div>
        <asp:Panel ID="PrintPanel" runat="server">
            <div class="row mb-2">
                <div class="col text-center">
                    <asp:Label ID="lblPRecord" runat="server" Text="Patient Record" CssClass="sub-heading"></asp:Label>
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
                    <asp:Label ID="lblDetails" runat="server" Text="PATIENT DETAILS:" CssClass="sub-heading"></asp:Label>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-12">
                        <table class="table table-bordered border-5">
                            <tr>
                                <td>
                                    <asp:Label ID="lblPanme" runat="server" Text="Patient Name:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblPnameValue" runat="server"></asp:Label></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblAge" runat="server" Text="Age/Sex:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblAgeValue" runat="server"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblMarital" runat="server" Text="Marital Status:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblMaritalValue" runat="server"></asp:Label></td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="lblOccupation" runat="server" Text="Occupation:"></asp:Label></td>
                                <td>
                                    <asp:Label ID="lblOccupationValue" runat="server"></asp:Label></td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="lblAddress" runat="server" Text="Address:"></asp:Label></td>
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
                    <asp:Label ID="lblDHistory" runat="server" Text="DENTAL HISTORY: " CssClass="sub-heading"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col-lg-12">
                    <table class="table table-bordered">
                        <tr>
                            <td>
                                <asp:Label ID="lblDentistBefore" runat="server" Text="Have you visited  a doctor before:"></asp:Label></td>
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
                    <asp:Label ID="lblMedical" runat="server" Text="MEDICAL HISTORY: " CssClass="sub-heading"></asp:Label>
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

                    <asp:Label ID="lblTreatment" runat="server" Text="TREATMENT PLAN:" CssClass="sub-heading"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <table>
                        <tr>
                            <asp:Label ID="lblTreatmentValue" runat="server" CssClass="form-control"></asp:Label>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblPlan" runat="server" Text="TREATMENT DONE:" CssClass="sub-heading"></asp:Label>
                    <table class="table table-bordered">

                        <tr>
                            <th>
                                <asp:Label ID="lblDate" runat="server" Text="Date:"></asp:Label></th>
                            <th>
                                <asp:Label ID="lblTreatmentName" runat="server" Text="Treatment done:"></asp:Label></th>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label ID="lblDate1" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName1" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDate2" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName2" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDate3" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName3" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <%--<tr>
                            <td>
                                <asp:Label ID="lblDate4" runat="server"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblTreatmentName4" runat="server"></asp:Label>
                            </td>
                        </tr>--%>
                    </table>
                </div>
            </div>

            <div class="row mb-2">
                <div class="col">
                    <asp:Label ID="lblFurther" runat="server" Text="FURTHER TREATMENT ADVISED:" CssClass="sub-heading"></asp:Label>
                </div>
            </div>
            <div class="row mb-2">
                <div class="col">
                    <table>
                        <tr>
                            <asp:Label ID="lblFurtherValue" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:Label>
                        </tr>
                    </table>

                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
