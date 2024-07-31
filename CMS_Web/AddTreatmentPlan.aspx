<%@ Page Title="" Language="C#" MasterPageFile="~/CMS.Master" AutoEventWireup="true" CodeBehind="AddTreatmentPlan.aspx.cs" Inherits="CMS_Web.AddTreatmentPlan" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
    <link href="Css/CommonCss.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.13.5/css/jquery.dataTables.min.css" rel="stylesheet">
    <script src="Scripts/DataTables/jquery.dataTables.min.js"></script>
    <script src="Scripts/jquery-3.4.1.min.js"></script>
    <script>
        $(document).ready(function () {

            $('#<%=TreatmentPlanGridView.ClientID %>').prepend($("<thead></thead>").append($(this).find("tr:first"))).DataTable();
        });

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container p-3">
        <div class="row">
            <asp:Label ID="lblTreatment" runat="server" Text="ADD TREATMENT DETAILS" CssClass="HeadingLabel"></asp:Label>
            <div class="card p-3 border-0">
                <div class="row mb-2">
                    <div class="col-lg-2">
                        <asp:Label ID="lblTName" runat="server" Text="Treatment Name<span style='color:red'>*</span>"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="txtTName" runat="server" CssClass="form-control textboxCss"></asp:TextBox>
                    </div>
                    <div class="col-lg-2">
                        <asp:Label ID="lblDesc" runat="server" Text="Treatment Plan Description"></asp:Label>
                    </div>
                    <div class="col-lg-4">
                        <asp:TextBox ID="TxtDesc" runat="server" CssClass="form-control textboxCss" TextMode="MultiLine" Rows="5" Columns="30"></asp:TextBox>
                    </div>
                </div>
                <div class="row mb-2">
                    <div class="col-lg text-end">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" class="form-group btnStyle" BorderColor="#028E8E" Width="85px" OnClick="btnSubmit_Click" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" class="form-group btnStyle" BorderColor="#028E8E" Width="90px" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </div>
        </div>
        <div class="row overflow-auto">
            <asp:Label ID="lblGridView" runat="server" Text="VIEW DETAILS" CssClass="HeadingLabel"></asp:Label>

            <asp:GridView ID="TreatmentPlanGridView" runat="server" CssClass="table table-bordered table-striped table-hover" DataKeyNames="TreatmentID"
                OnRowEditing="TreatmentPlanGridView_RowEditing" OnRowCancelingEdit="TreatmentPlanGridView_RowCancelingEdit" OnRowDeleting="TreatmentPlanGridView_RowDeleting" OnRowUpdating="TreatmentPlanGridView_RowUpdating" AutoGenerateColumns="False" Width="100%">
                <Columns>
                    <asp:TemplateField HeaderText="Treatment Plan ID">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridTID" runat="server" Text='<%# Bind("TreatmentID") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridTID" runat="server" Text='<%# Bind("TreatmentID") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Treatment Name">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridTName" runat="server" Text='<%# Bind("TreatmentPlanName") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridTName" runat="server" Text='<%# Bind("TreatmentPlanName") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Treatment Desc">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtGridTDesc" runat="server" Text='<%# Bind("TreatmentDescription") %>'></asp:TextBox>

                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblGridTDesc" runat="server" Text='<%# Bind("TreatmentDescription") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Created by">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtCreated" runat="server" Text='<%# Bind("CreatedBy") %>' Enabled="False"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblcreated" runat="server" Text='<%# Bind("CreatedBy") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Created Date">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtcreatedDate" runat="server" Text='<%# Bind("CreatedDate") %>' Enabled="False"></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblCreatedDate" runat="server" Text='<%# Bind("CreatedDate") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="UpdatedDate">
                        <EditItemTemplate>
                            <asp:TextBox runat="server" ID="txtGridUdate" Text='<%#Bind("UpdatedDate") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:Label runat="server" ID="lblGridUdate" Text='<%#Bind("UpdatedDate") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <EditItemTemplate>
                            <asp:LinkButton ID="btnUpdate" runat="server" CommandName="Update">Update</asp:LinkButton>
                            &nbsp;|&nbsp;<asp:LinkButton ID="btnCan" runat="server" CommandName="cancel">Cancel</asp:LinkButton>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:LinkButton ID="btnEdit" runat="server" CommandName="Edit">Edit</asp:LinkButton>
                            &nbsp;|&nbsp;
                            <asp:LinkButton ID="btnDelete" runat="server" CommandName="Delete">Delete</asp:LinkButton>
                            &nbsp;&nbsp;
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />

            </asp:GridView>
        </div>
    </div>
</asp:Content>
