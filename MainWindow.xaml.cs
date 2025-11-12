private void Window_Closed(object sender, EventArgs e)
Application. Curent Shutdown;
private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
System.Diagnostics.Process.GetCurrentProcess().Kill();
}

]
private void login_Click(object sender, RoutedEventArgs e)
string n1, n2;
n 1 = user.Text;
n2 = pass.Password;
if (n1 == "admin" && n2 == "admin")
{
MessageBox.Show("Logged in successfully");
Window1 w1 = new Window1();
this.Hide();
w1.ShowDialog();
}
else
{
MessageBox.Show("Invalid username/password");
this.Hide();
System.Diagnostics.Process.GetCurrentProcess().Kill);
}
}
