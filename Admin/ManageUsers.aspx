<%@ Page Title="Users" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ManageUsers.aspx.cs" Inherits="StayBuddy.Admin.ManageUsers" %>

<asp:Content ContentPlaceHolderID="MainContent" runat="server">

    <div class="tools">
        <asp:TextBox
            ID="txtSearch"
            runat="server"
            placeholder="Search registered students by name, email...">
        </asp:TextBox>

        <asp:Button
            ID="btnSearch"
            runat="server"
            Text="Search"
            CssClass="btn-or"
            OnClick="btnSearch_Click" />

        <asp:Button
            ID="btnNewUser"
            runat="server"
            Text="+ Add New User"
            CssClass="btn-or push-right"
            OnClick="btnNewUser_Click" />
    </div>

    <asp:Panel ID="pnlUserForm" runat="server" Visible="false" CssClass="panel user-form">
        <h4><asp:Literal ID="litFormTitle" runat="server" Text="Add New User" /></h4>
        <asp:HiddenField ID="hfUserId" runat="server" Value="0" />

        <div class="g2">
            <div>
                <label>FULL NAME</label>
                <asp:TextBox ID="txtUserName" runat="server" MaxLength="50" placeholder="Enter full name"></asp:TextBox>
            </div>
            <div>
                <label>EMAIL ADDRESS</label>
                <asp:TextBox ID="txtUserEmail" runat="server" MaxLength="50" TextMode="Email" placeholder="Enter email"></asp:TextBox>
            </div>
        </div>

        <div class="g2">
            <div>
                <label>CONTACT NUMBER</label>
                <asp:TextBox ID="txtUserMobile" runat="server" MaxLength="25" placeholder="+91 98000 00000"></asp:TextBox>
            </div>
            <div>
                <label><asp:Literal ID="litPasswordLabel" runat="server" Text="PASSWORD" /></label>
                <asp:TextBox ID="txtUserPassword" runat="server" MaxLength="50" TextMode="Password" placeholder="Enter password"></asp:TextBox>
            </div>
        </div>

        <asp:Label ID="lblUserMsg" runat="server" CssClass="msg"></asp:Label>

        <div class="form-actions">
            <asp:Button ID="btnSaveUser" runat="server" Text="Save User" CssClass="btn-or" OnClick="btnSaveUser_Click" />
            <asp:Button ID="btnCancelUser" runat="server" Text="Cancel" CssClass="btn-sec" OnClick="btnCancelUser_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <div class="table-wrap">
        <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">

            <HeaderTemplate>
                <table class="tbl">
                    <tr>
                        <th>NAME</th>
                        <th>EMAIL ADDRESS</th>
                        <th>CONTACT NUMBER</th>
                        <th>ACTIONS</th>
                    </tr>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td>
                        <span class="avatar s">&#128104;&#8205;&#128188;</span>
                        <b><%# HttpUtility.HtmlEncode((string)Eval("Name")) %></b>
                    </td>

                    <td>
                        <%# HttpUtility.HtmlEncode((string)Eval("Email")) %>
                    </td>

                    <td>
                        <%# HttpUtility.HtmlEncode((string)Eval("Mobile")) %>
                    </td>

                    <td class="actions">
                        <asp:LinkButton
                            runat="server"
                            CssClass="edit"
                            CommandName="editUser"
                            CommandArgument='<%# Eval("Id") %>'
                            ToolTip="Edit user">
                            &#9998;
                        </asp:LinkButton>
                        <asp:LinkButton
                            runat="server"
                            CssClass="del"
                            CommandName="del"
                            CommandArgument='<%# Eval("Id") %>'
                            ToolTip="Delete user"
                            OnClientClick="return confirm('Delete this user?');">
                            &#128465;
                        </asp:LinkButton>
                    </td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                </table>
            </FooterTemplate>

        </asp:Repeater>
    </div>

</asp:Content>
