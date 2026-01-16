<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Students.aspx.
    cs" Inherits="StudentWebApp.Students" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student CRUD</title>
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body { 
            font-family: Arial, sans-serif; 
            padding: 20px; 
            background:  #f5f5f5; 
        }
        .container { 
            max-width:  1200px; 
            margin:  0 auto; 
            background: white; 
            padding: 20px; 
            border-radius: 8px; 
            box-shadow: 0 2px 4px rgba(0,0,0,0.1);
        }
        h1 { 
            color: #333; 
            margin-bottom: 20px; 
            text-align: center; 
        }
        .form-box { 
            background: #f9f9f9; 
            padding: 20px; 
            border-radius: 5px; 
            margin-bottom: 20px; 
        }
        .form-row { 
            margin-bottom: 15px; 
        }
        .form-row label { 
            display: inline-block; 
            width:  120px; 
            font-weight: bold; 
        }
        .form-row input { 
            width: 300px; 
            padding: 8px; 
            border:  1px solid #ddd; 
            border-radius: 4px; 
        }
        .btn { 
            padding: 10px 20px; 
            margin: 5px; 
            border: none; 
            border-radius: 4px; 
            cursor: pointer; 
            font-size: 14px; 
            color: white;
        }
        .btn-add { background: #c3e6cb; }
        .btn-update { background: #155724; }
        .btn-delete { background: #ddd; }
        .btn-clear { background: #721c24; }
        .btn:hover { opacity: 0.5; }
        .msg { 
            padding: 10px; 
            margin: 10px 0; 
            border-radius: 4px; 
        }
        .success { 
            background: red; 
            color: #155724; 
            border:  1px solid #c3e6cb; 
        }
        .error { 
            background: #f8d7da; 
            color: #721c24; 
            border: 1px solid #f5c6cb; 
        }
        table { 
            width: 100%; 
            border-collapse:  collapse; 
            margin-top: 20px; 
        }
        table th { 
            background: #f8d7da; 
            color:  white; 
            padding: 12px; 
            text-align: left; 
        }
        table td { 
            padding: 10px; 
            border-bottom: 1px solid #ddd; 
        }
        table tr:hover { background: #f5f5f5; }
        .required { color: red; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Student Management System</h1>
            
            <asp:Label ID="lblMessage" runat="server" Visible="false"></asp:Label>
            
            <div class="form-box">
                <h2>Student Details</h2>
                
                <div class="form-row">
                    <label>ID:</label>
                    <asp:TextBox ID="txtID" runat="server" ReadOnly="true" BackColor="#e9ecef"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <label>First Name:  <span class="required">*</span></label>
                    <asp:TextBox ID="txtFirstName" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <label>Last Name: <span class="required">*</span></label>
                    <asp:TextBox ID="txtLastName" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <label>Email: </label>
                    <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <label>Phone:</label>
                    <asp:TextBox ID="txtPhone" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <label>Course:</label>
                    <asp:TextBox ID="txtCourse" runat="server"></asp:TextBox>
                </div>
                
                <div class="form-row">
                    <label>&nbsp;</label>
                    <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btn-add" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-update" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-delete" OnClick="btnDelete_Click" OnClientClick="return confirm('Delete this student?');" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-clear" OnClick="btnClear_Click" />
                </div>
            </div>
            
            <h2>Students List</h2>
            <asp:GridView ID="gvStudents" runat="server" 
                          AutoGenerateColumns="False" 
                          OnRowCommand="gvStudents_RowCommand"
                          CellPadding="10"
                          GridLines="None"
                          Width="100%">
                <Columns>
                    <asp:BoundField DataField="StudentID" HeaderText="ID" />
                    <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                    <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                    <asp:BoundField DataField="Email" HeaderText="Email" />
                    <asp:BoundField DataField="Phone" HeaderText="Phone" />
                    <asp:BoundField DataField="Course" HeaderText="Course" />
                    <asp:ButtonField ButtonType="Button" CommandName="SelectRow" Text="Select" />
                </Columns>
                <HeaderStyle BackColor="#007bff" ForeColor="White" Font-Bold="True" />
                <RowStyle BackColor="White" />
                <AlternatingRowStyle BackColor="#f5f5f5" />
            </asp:GridView>
        </div>
    </form>
</body>
</html>