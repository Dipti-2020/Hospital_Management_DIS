<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CMS_Web.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/all.css" rel="stylesheet" />
    <link href="Css/Login.css" rel="stylesheet" />
    <style>
        /*Additional CSS style to override existing styles*/
        .forgot a {
            color: #BD4F8D !important;
        }

        .form-control {
            border-radius: 0 10px 10px 0 !important;
        }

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
    </style>
</head>

<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <!----------------------- Main Container -------------------------->

        <div class="container d-flex justify-content-center align-items-center min-vh-100">

            <!----------------------- Login Container -------------------------->

            <div class="row border rounded-3 p-3 bg-white shadow box-area">

                <!--------------------------- Left Box ----------------------------->

                <div class="col-md-6 rounded-4 d-flex justify-content-center align-items-center flex-column left-box">
                    <div class="featured-image mb-2">
                        <img src="Images/Login_image_of_aura1.jpeg" class="img-fluid" style="width: 600px; height: 450px" />
                    </div>
                </div>

                <!-------------------- ------ Right Box ---------------------------->

                <div class="col-md-6 right-box">
                    <div class="row">
                        <div class="header-text mb-3 text-center ">
                            <img src="Images/Logo_of_Aura.jpeg" style="width: 150px;" />
                        </div>
                        <div>
                            <p class="mb-3" style="font-family: Verdana, Geneva, Tahoma, sans-serif; font-size: 22px;">
                                Welcome Back !
                            </p>
                        </div>
                        <center>
                            <div style="width: 80%;">
                                <div class="form-group mb-2">
                                    <div class="input-group">
                                        <span class="input-group-text" style="background-color: white; border-color: #1F5EC5; border-block-width: 2px">
                                            <i class="fa fa-envelope" style="color: #1F5EC5; font-size: 18px;"></i></span>
                                        <asp:TextBox ID="txtEmailID" CssClass="form-control" runat="server" placeholder="Email ID" BorderColor="#5D94E4" BorderWidth="2px"></asp:TextBox>
                                    </div>
                                    <div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Please enter Email ID" ControlToValidate="txtEmailID" Display="Dynamic" Font-Names="Verdana" Font-Size="Smaller" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmailID" Display="Dynamic" ErrorMessage="Invalid Email Id" ForeColor="Red" SetFocusOnError="True" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Font-Names="Verdana" Font-Size="Smaller"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="form-group mb-1 position-relative">
                                    <div class="input-group">
                                        <span class="input-group-text" style="background-color: white; border-color: #1F5EC5; border-block-width: 2px">
                                            <i class="fas fa-lock" style="color: #1F5EC5; font-size: 18px;"></i>
                                        </span>
                                        <asp:TextBox ID="txtPassword" CssClass="form-control" runat="server" placeholder="Password" TextMode="Password" BorderColor="#5D94E4" BorderWidth="2px"></asp:TextBox>
                                        <span class="position-absolute top-50 end-0 translate-middle-y" style="right: 10px; border: none">
                                            <i id="showPassword" class="fas fa-eye" style="color: #1F5EC5; margin-right: 10px; font-size: 18px; cursor: pointer;"></i>
                                        </span>
                                    </div>
                                    <div class="forgot">
                                        <a href="#" data-bs-toggle="modal" data-bs-target="#forgotPasswordModal">Forgot Password?</a>
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Plese enter password" ControlToValidate="txtPassword"
                                        Font-Names="Verdana" Font-Size="Smaller" ForeColor="Red" SetFocusOnError="True"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="form-group p-1 mb-3 justify-content-between ">
                                <asp:Button CssClass="btn" ID="btnLogin" runat="server" Text="Login" BackColor="#1F5EC5" ForeColor="White" Width="100px" OnClick="btnLogin_Click" />
                                <asp:Button CssClass="btn" ID="btnReset" runat="server" Text="Reset" BackColor="#1F5EC5" ForeColor="White" Width="100px" OnClick="btnReset_Click" />
                            </div>
                            <div class="message mt-3">
                                <p style="font-size: 12px; color: #1F5EC5;">
                                    <strong>Note:</strong> If you find error "IP Address mismatch" Please click on
                   
                                    <asp:Button ID="btnResetLink" runat="server" Text="Reset" OnClick="btnResetLink_Click"  CssClass="btn-reset-link" CausesValidation="false" />
                                </p>
                            </div>
                        </center>
                    </div>
                </div>
            </div>
        </div>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="modal fade" id="forgotPasswordModal" tabindex="-1" aria-labelledby="forgotPasswordModalLabel" aria-hidden="true">
                    <div class="modal-dialog">
                        <div class="modal-content">
                            <div class="modal-header">
                                <h5 class="modal-title" id="forgotPasswordModalLabel">Reset Password</h5>
                                <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                            </div>
                            <div class="modal-body">
                                <asp:TextBox ID="txtForgotEmail" CssClass="form-control mb-2" runat="server" placeholder="Email ID" />
                                <asp:RequiredFieldValidator ID="rfvForgotEmail" runat="server" ErrorMessage="Please enter Email ID" ControlToValidate="txtForgotEmail" Display="Dynamic" ForeColor="Red" />
                                <%--<asp:TextBox ID="txtContactNo" CssClass="form-control mb-2" runat="server" placeholder="Contact Number" MaxLength="10" />--%>
                                <asp:TextBox ID="txtNewPassword" CssClass="form-control mb-2" runat="server" TextMode="Password" placeholder="New Password" />
                                <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" ErrorMessage="Please enter a new password" ControlToValidate="txtNewPassword" Display="Dynamic" ForeColor="Red" />
                                <%--<asp:TextBox ID="txtConfirmPassword" CssClass="form-control mb-2" runat="server" TextMode="Password" placeholder="Confirm Password" />
                                <asp:RequiredFieldValidator ID="rfvConfirmPassword" runat="server" ErrorMessage="Please confirm your password" ControlToValidate="txtConfirmPassword" Display="Dynamic" ForeColor="Red" />
                                <asp:CompareValidator ID="cvPassword" runat="server" ControlToValidate="txtConfirmPassword" ControlToCompare="txtNewPassword" ErrorMessage="Passwords do not match" ForeColor="Red" />--%>
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-primary" Text="Save" BackColor="#1F5EC5" ForeColor="White" OnClick="btnSave_Click1" />
                                <button type="button" class="btn btn-secondary" style="background-color: #1F5EC5; color: white;" data-bs-dismiss="modal">Close</button>

                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </form>
    <script src="Scripts/jquery-3.4.1.slim.min.js"></script>
    <script src="Scripts/bootstrap.bundle.min.js"></script>
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script>
        const showPasswordIcon = document.getElementById("showPassword");
        const passwordField = document.getElementById("<%= txtPassword.ClientID %>");

        showPasswordIcon.addEventListener("click", function () {
            if (passwordField.type === "password") {
                passwordField.type = "text";
                showPasswordIcon.classList.remove("fa-eye");
                showPasswordIcon.classList.add("fa-eye-slash");
            } else {
                passwordField.type = "password";
                showPasswordIcon.classList.remove("fa-eye-slash");
                showPasswordIcon.classList.add("fa-eye");
            }
        });
        $('#forgotPasswordModal').on('hidden.bs.modal', function () {
            // Clear inputs and reset styles if necessary
            //$(this).find('input').val('');
        });
        $('#forgotPasswordModal').modal('hide');
    </script>
</body>
</html>
