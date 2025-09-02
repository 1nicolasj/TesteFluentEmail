using FluentEmail.Core;
using FluentEmail.Smtp;

static async Task Main(string[] args)
{
    Console.WriteLine("FluenEmail testing");
   // Console.ReadKey();

    var sender = new SmtpSender(() => new System.Net.Mail.SmtpClient("localhost") // server name
    {
        EnableSsl = false, // for demo purposes
        DeliveryMethod = System.Net.Mail.SmtpDeliveryMethod.SpecifiedPickupDirectory,
        PickupDirectoryLocation = @"C:\temp\Emails" // directory to save emails locally
    });

    // configure with the SMTP sender
    Email.DefaultSender = sender;

    // send a test email
    var email = await Email
        .From("1nicolas.dasilvaa@gmail.com")
        .To("nicolasdasilvadossantos@gmail.com")
        .Subject("Testing FluentEmail lib")
        .Body("This is a test email using FluentEmail library")
        .SendAsync();

    if(email.Successful)
        Console.WriteLine("Email sent successfully");
    else
        Console.WriteLine("Failed to send email: " + string.Join(", ", email.ErrorMessages));
}