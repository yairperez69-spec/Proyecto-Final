using System;
using System.Net;
using System.Net.Mail;

namespace crafthub1._1
{
    public class EmailService
    {
        public static void EnviarCodigo(string correoDestino, string codigo)
        {
            var remitente = "yaird2996@gmail.com";
            var claveApp = "htcjnxzogdvpqwof";

            MailMessage mail = new MailMessage(remitente, correoDestino);
            mail.Subject = "Tu código de acceso - CraftHub";
            mail.Body = "Hola, usa este código para activar tu cuenta: " + codigo;

            using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
            {
                smtp.Credentials = new NetworkCredential(remitente, claveApp);
                smtp.EnableSsl = true;
                smtp.Send(mail);
            }
        }
    }
}