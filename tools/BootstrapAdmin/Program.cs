using System;
using System.Linq;
using System.Text;
using AswaqnaDAL.Models;
using AswaqnaDAL.Security;
using Microsoft.EntityFrameworkCore;

if(Console.IsInputRedirected)throw new InvalidOperationException("Run interactively; no credentials are accepted as command-line arguments or redirected input.");
var connection=Environment.GetEnvironmentVariable("ConnectionStrings__AswaknaDB");
if(string.IsNullOrWhiteSpace(connection))throw new InvalidOperationException("Set ConnectionStrings__AswaknaDB for the intended database first.");
using var db=new AswaknaContext(new DbContextOptionsBuilder<AswaknaContext>().UseSqlServer(connection).Options);
if(db.Database.GetPendingMigrations().Any())throw new InvalidOperationException("Initialize the current schema first.");
if(db.AppUsers.Any(u=>u.RoleId==1))throw new InvalidOperationException("An administrator already exists. This tool never replaces or promotes existing accounts.");
Console.WriteLine("Create the first primary administrator for database: "+db.Database.GetDbConnection().Database);
Console.Write("Username: ");var name=Console.ReadLine()?.Trim();
Console.Write("Email: ");var email=Console.ReadLine()?.Trim();
Console.Write("Mobile number: ");var phone=Console.ReadLine()?.Trim();
if(string.IsNullOrWhiteSpace(name)||string.IsNullOrWhiteSpace(email)||PhoneLogin.Normalize(phone)==null)throw new InvalidOperationException("Username, email and a valid mobile number are required.");
string Secret(string prompt){Console.Write(prompt);var value=new StringBuilder();while(true){var key=Console.ReadKey(true);if(key.Key==ConsoleKey.Enter){Console.WriteLine();return value.ToString();}if(key.Key==ConsoleKey.Backspace){if(value.Length>0)value.Length--;continue;}if(!char.IsControl(key.KeyChar))value.Append(key.KeyChar);}}
var password=Secret("Password (hidden, minimum 8 characters): ");var confirm=Secret("Confirm password (hidden): ");
if(password.Length<8||password.Length>100||password!=confirm)throw new InvalidOperationException("Passwords must match and contain 8–100 characters.");
using var transaction=db.Database.BeginTransaction(System.Data.IsolationLevel.Serializable);
if(db.AppUsers.Any(u=>u.RoleId==1))throw new InvalidOperationException("An administrator was created concurrently; no changes made.");
var user=new AppUsers{UserName=name,Email=email,Phone=phone,RoleId=1,State=true,IsPrimaryAdmin=true,SubscrDate=DateTime.UtcNow.Date,SecurityStamp=Guid.NewGuid().ToString("N")};
AccountSecurity.SetPassword(user,password);password=null;confirm=null;
db.AppUsers.Add(user);db.SaveChanges();transaction.Commit();
Console.WriteLine("Primary administrator created. No password or hash was written to source files.");
