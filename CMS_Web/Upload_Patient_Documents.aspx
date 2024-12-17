<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="Upload_Patient_Documents.aspx.cs" Inherits="CMS_Web.Upload_Patient_Documents" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.3/css/all.min.css">

    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        // Handle button click to show modal
        //$(document).on('click', '.btn-view', function (e) {
        //    e.preventDefault();
        //    var fileUrl = $(this).data('url');
        //    $('#docIframe').attr('src', fileUrl);
        //    $('#docModal').modal('show');
        //});

        //$(document).ready(function () {
        //    $('#docModal').on('hidden.bs.modal', function () {
        //        setTimeout(function () {
        //            window.location.reload();
        //        }, 50); // Adjust the timeout duration as needed
        //    });
        //});
        $(document).on('click', '.btn-view', function (e) {
            e.preventDefault();
            var fileUrl = $(this).data('url');
            $('#docIframe').attr('src', fileUrl);
            $('#docModal').modal('show');
        });

        $(document).ready(function () {
            $('#docModal').on('hidden.bs.modal', function () {
                setTimeout(function () {
                    window.location.reload();
                }, 50); // Adjust the timeout duration as needed
            });
        });

    </script>
    <script type="text/javascript">
        function disableButton() {
            var btn = document.getElementById('<%= btnViewDocument.ClientID %>');
            if (btn) {
                btn.disabled = true; // Disable the button
            }
        }

    </script>
    <%--<script type="text/javascript"> 
        function setFolderPath(folderPath)
        {
            document.getElementById('txtFolderPath').value = folderPath;
        }
        function openFolder()
        {
            var folderPath = document.getElementById('txtFolderPath').value;
            if (folderPath)
            {
                window.location.href = 'file:///' + folderPath.replace(/\\/g, '/');
            }
        } </script>--%>
    <script type="text/javascript">
        function copyFolderPath() {
            var folderPathTextbox = document.getElementById('<%= txtFolderPath.ClientID %>');
            folderPathTextbox.select();
            folderPathTextbox.setSelectionRange(0, 99999); // For mobile devices
            document.execCommand("copy");
            alert("Copied the text: " + folderPathTextbox.value);
        }
</script>
    <style>
        body, .modal-title, .modal-body {
            font-family: 'Open Sans', sans-serif;
        }

        .modal-title {
            font-weight: bold;
            font-size: 16px;
            color: #dd449b;
            background-color: #dd449b;
            color: white;
        }

        .modal-header {
            background-color: #dd449b; /* Background color for the header */
            color: white; /* Text color for the header */
            padding: 15px;
        }
        .radioWithSpace input[type="radio"] 
        { 
            margin-right: 10px;

        } 
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:HiddenField ID="hiddenSelectedFolderPath" runat="server" />
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblAppoinment" runat="server" Text="UPLOAD DOCUMENT" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblSearch" runat="server" Text="Search for Patient: <span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control textboxCss" OnTextChanged="txtSearch_TextChanged" AutoPostBack="true" Placeholder="Search Name or Contact Number" MaxLength="10"></asp:TextBox>
                        <%--                        <asp:RegularExpressionValidator ID="revNumber" runat="server" ControlToValidate="txtSearch" ErrorMessage="Please enter a valid 10-digit mobile number." ValidationExpression="^\d{10}$" Display="Dynamic" ForeColor="Red"></asp:RegularExpressionValidator>--%>
                    </div>
                    <%--<div class="col-lg-1">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" class="form-group btnStyle" OnClick="btnSearch_Click" />
                    </div>--%>
                    <div class="col-lg-1">
                        <asp:Label ID="lblShow" runat="server" ForeColor="Red"></asp:Label>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblFName" runat="server" Text="Patient Name:<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-3">
                        <asp:DropDownList ID="ddPName" runat="server" data-toggle="dropdown" CssClass="form-control form-select textboxCss" AutoPostBack="true" OnSelectedIndexChanged="ddPName_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                </div>
                <div class="row mb-2">
                    <asp:Label ID="lblPatientId" runat="server" Text="" Visible="false"></asp:Label>
                </div>

                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDType" runat="server" Text="Document Type: <span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:DropDownList ID="ddDType" CssClass="form-control form-select textboxCss" data-toggle="dropdown" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddDType_SelectedIndexChanged">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-3">
                        <asp:RadioButton ID="rbExistingFolder" GroupName="folderOption" Text="ExistingFolder" CssClass="radioWithSpace" Checked="true" runat="server" AutoPostBack="true" OnCheckedChanged="rbExistingFolder_CheckedChanged" />
                    </div>
                    <div class="col-lg-3">
                        <asp:RadioButton ID="rbNewFolder" GroupName="folderOption" Text="NewFolder" runat="server" CssClass="radioWithSpace" AutoPostBack="true" OnCheckedChanged="rbNewFolder_CheckedChanged" />
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDocName" runat="server" Text="Medical Document Name:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDocName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-3">
                        <asp:DropDownList ID="ddExistingFolder" CssClass="form-control form-select textboxCss" runat="server">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-3">

                        <asp:TextBox ID="txtNewFolder" CssClass="form-control textboxCss" runat="server"></asp:TextBox>
                        <asp:Label ID="lblErrorMessage" CssClass="text-danger" runat="server" Visible="false"></asp:Label>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblAttachedReport" runat="server" Text="Attached Report:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:FileUpload ID="fileUplaodAttached" runat="server" CssClass="form-control" AllowMultiple="true" />
                    </div>

                </div>
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblDocDate" runat="server" Text="Document Date:"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtDocDate" runat="server" CssClass="form-control textboxCss" TextMode="Date"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg-6 text-end">
                        <asp:Label ID="lblError" runat="server" ForeColor="Red" Visible="False"></asp:Label>
                        <asp:Button ID="btnSave" runat="server" Text="Save" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSave_Click" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <asp:Label ID="lblView" runat="server" Text="VIEW DOCUMENT" CssClass="HeadingLabel"></asp:Label>
        </div>
        <div class="card p-3 border-0">
            <div class="row mb-2 align-items-center">
                <div class="col-lg-2">
                    <asp:Label ID="lblVDocType" runat="server" Text="Document Type:"></asp:Label>
                </div>
                <div class="col-lg-3">
                    <asp:DropDownList ID="ddVDocType" CssClass="form-control form-select textboxCss" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddVDocType_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-lg-2">
                    <asp:Label ID="lblVFolder" runat="server" Text="Folder Name:"></asp:Label>
                </div>
                <div class="col-lg-3">
                    <asp:DropDownList ID="ddVFolder" CssClass="form-control form-select textboxCss" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddVFolder_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-lg-2">
                    <button id="btnViewDocument" runat="server" type="button" class="form-group btnStyle mb-2 me-2" data-bs-toggle="modal" data-bs-target="#viewreport" style="width: 150px">View Document</button>
                    <%--                        <asp:Button ID="btnOpenFolder" runat="server" Text="Open Folder" class="form-group btnStyle mb-2 me-2" OnClick="btnOpenFolder_Click" style="width: 150px" />--%>
                </div>
            </div>
            <div class="row mb-2 align-items-center">
                <div class="col-lg-5"></div>
                <div class="col-lg-2">
                    <asp:Label ID="lblFolderPath" runat="server" Text="Folder Path:"></asp:Label>
                    <%--<label for="txtFolderPath">Folder Path:</label>--%>
                </div>
                <div class="col-lg-3">
                    <asp:TextBox ID="txtFolderPath" runat="server" CssClass="form-control textboxCss" ReadOnly="true"></asp:TextBox>

                    <%-- <input type="text" id="txtFolderPath" class="textboxCss" readonly>--%>
                </div>
                <div class="col-lg-2">
                    <button type="button" class="form-group btnStyle mb-2 me-2" style="width: 150px" onclick="copyFolderPath()">
                        <i class="fas fa-copy"></i><span style="margin-left: 5px;">Copy Path</span>

                    </button>
                </div>

            </div>
            <div class="modal fade" id="viewreport" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="viewReportModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="viewReportModalLabel">View Documents</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div class="row mb-2">
                            </div>
                            <asp:Literal ID="litFileLinks" runat="server"></asp:Literal>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                        </div>
                    </div>
                </div>
            </div>


            <div class="modal fade" id="docModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="docModalLabel" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="docModalLabel">Document View</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <iframe id="docIframe" src="" style="width: 100%; height: 400px;" frameborder="0"></iframe>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>

</asp:Content>
