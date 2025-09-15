<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CMS_Web.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Aura CMS</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Content/all.css" rel="stylesheet" />
    <style>
        body {
            margin: 0;
            height: 100vh;
            font-family: 'Poppins', sans-serif;
            display: flex;
            justify-content: center;
            align-items: center;
            position: relative;
        }
         /* Optional dark overlay on background */
        body::before {
            content: "";
            position: absolute;
            top: 0; left: 0; right: 0; bottom: 0;
            background: rgba(0, 0, 0, 0.45);
            z-index: 0;
        }
        .login-card {
            width: 420px;
            padding: 40px;
            border-radius: 20px;
            backdrop-filter: blur(12px);
            background: rgba(255, 255, 255, 0.15);
            box-shadow: 0px 8px 32px rgba(0, 0, 0, 0.2);
            color: #fff;
        }

        .login-card img {
            width: 100px;
            margin-bottom: 20px;
        }

        .login-card h3 {
            font-weight: 600;
            margin-bottom: 25px;
        }

        .form-control {
            border-radius: 12px !important;
            border: none !important;
            padding: 12px;
            background: rgba(255, 255, 255, 0.85);
        }

        .form-control:focus {
            box-shadow: 0px 0px 6px #00c6ff;
        }

        .btn-custom {
            width: 100%;
            padding: 12px;
            border-radius: 12px;
            font-weight: 600;
            background: linear-gradient(90deg, #667eea, #764ba2);
            color: white;
            border: none;
            transition: 0.3s;
        }

        .btn-custom:hover {
            transform: scale(1.03);
        }

        .forgot {
            margin-top: 10px;
            text-align: right;
        }

        .forgot a {
            color: #ffe4f7;
            font-size: 14px;
            text-decoration: none;
        }

        .forgot a:hover {
            text-decoration: underline;
        }

        .note {
            font-size: 13px;
            margin-top: 15px;
            color: #e0e0e0;
        }
    </style>
</head>
<body style="background:url('<%= ResolveUrl("~/Images/hos.jpg") %>') no-repeat center center/cover; 
             background-size:cover;">
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <div class="login-card text-center">
            <img src="Images/medical.jpg" alt="Logo" />
            <h3>Welcome Back!</h3>

            <div class="form-group mb-3">
                <asp:TextBox ID="txtEmailID" CssClass="form-control" runat="server" placeholder="Email ID"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" 
                    ErrorMessage="Please enter Email ID" ControlToValidate="txtEmailID" 
                    Display="Dynamic" ForeColor="Red" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
                    ControlToValidate="txtEmailID" Display="Dynamic" ErrorMessage="Invalid Email Id"
                    ForeColor="Red" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" />
            </div>

            <div class="form-group mb-3 position-relative">
                <asp:TextBox ID="txtPassword" CssClass="form-control" runat="server" 
                    placeholder="Password" TextMode="Password"></asp:TextBox>
                <i id="showPassword" class="fas fa-eye position-absolute" 
                   style="right:15px; top:12px; cursor:pointer; color:#667eea;"></i>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" 
                    ErrorMessage="Please enter password" ControlToValidate="txtPassword"
                    ForeColor="Red" />
            </div>

            <div class="forgot">
                <a href="#" data-bs-toggle="modal" data-bs-target="#forgotPasswordModal">Forgot Password?</a>
            </div>

            <div class="form-group mt-4">
                <asp:Button CssClass="btn-custom" ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
            </div>
            <div class="form-group mt-2">
                <asp:Button CssClass="btn-custom" ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" />
            </div>

            <div class="note">
                <strong>Note:</strong> If you find error "IP Address mismatch" please click
                <asp:Button ID="btnResetLink" runat="server" Text="Reset" 
                    CssClass="btn-link text-light" CausesValidation="false" OnClick="btnResetLink_Click" />
            </div>
        </div>

        <!-- Forgot Password Modal -->
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <div class="modal fade" id="forgotPasswordModal" tabindex="-1" aria-hidden="true">
                    <div class="modal-dialog modal-dialog-centered">
                        <div class="modal-content p-3 rounded-3">
                            <div class="modal-header bg-gradient" style="background:linear-gradient(90deg,#667eea,#764ba2); color:white;">
                                <h5 class="modal-title">Reset Password</h5>
                                <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                            </div>
                            <div class="modal-body">
                                <asp:TextBox ID="txtForgotEmail" CssClass="form-control mb-2" runat="server" placeholder="Email ID" />
                                <asp:RequiredFieldValidator ID="rfvForgotEmail" runat="server" 
                                    ErrorMessage="Please enter Email ID" ControlToValidate="txtForgotEmail" Display="Dynamic" ForeColor="Red" />
                                <asp:TextBox ID="txtNewPassword" CssClass="form-control mb-2" runat="server" TextMode="Password" placeholder="New Password" />
                                <asp:RequiredFieldValidator ID="rfvNewPassword" runat="server" 
                                    ErrorMessage="Please enter a new password" ControlToValidate="txtNewPassword" Display="Dynamic" ForeColor="Red" />
                            </div>
                            <div class="modal-footer">
                                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-custom" Text="Save" OnClick="btnSave_Click1" />
                                <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                            </div>
                        </div>
                    </div>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>

    </form>

    <script src="Scripts/bootstrap.bundle.min.js"></script>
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
    </script>
</body>
</html>
