<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ValidateForm.aspx.cs" Inherits="WebApplicationASPday2_.ValidateForm" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Validate Form</title>
    <script>
        function IsValidate(source, args) {
            if (args.Value == "") {
                args.IsValid = false;
                alert("Empty Text, Enter Valid Data..");
            }
            else {
                if (args.Value.length > 6) {
                    args.IsValid = true;
                    alert("Validation Suceeded");
                }
                else {
                    args.IsValid = false;
                    alert("Validation Failed...");
                }
            }
        }

    </script>
</head>
<body>
    <form id="form1" runat="server">
        <h1 style="color:brown">Register</h1>
        <div>
            Enter name : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="txtname" runat="server"></asp:TextBox>
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Enter valid  Name " ForeColor="Red" ControlToValidate="txtname"></asp:RequiredFieldValidator>

            <br />
            <br />
            Enter password : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="txtpass" runat="server"></asp:TextBox>
            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Password must be greater than 6 characters" ForeColor="Red" ControlToValidate="txtpass"></asp:RequiredFieldValidator>
            <asp:CustomValidator ID="CustomValidator1" runat="server" ControlToValidate="txtpass" ErrorMessage="Password must be greater than 6 characters" ForeColor="Red" OnServerValidate="CustomValidator1_ServerValidate" ClientValidationFunction="IsValidate" ValidateEmptyText="True"></asp:CustomValidator>

            </div>
        <p>

            <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />

             </p>
         <asp:label ID="lblmsg" runat="server"></asp:label>
    </form>
</body>
</html>
