using System.Net.Mail;
using System.Net;
using System.Globalization;
using AadhakiloBackOfficeAPI.Entities;

namespace AadhakiloBackOfficeAPI.Services
{
    public class EmailService
    {
        // Send Email Asynchronously
        public async static Task<bool> SendEmail(string customerEmail, string emailBody, string emailSubject, IConfiguration configuration)
        {
            bool isEmailSent = false;

            try
            {
                var Username = configuration["smtpUsername"];
                var password = configuration["smtpPassword"];

                //string ccEmail = "praveen@aadhakilo.com";

                using var smtpClient = new SmtpClient("smtp.aadhakilo.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential(Username, password),
                    EnableSsl = true,
                };

                // Customize Display Name in From Email
                var fromAddress = new MailAddress(Username, "Aadhakilo");

                using var mailMessage = new MailMessage
                {
                    From = fromAddress,
                    Subject = emailSubject,
                    Body = emailBody,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(customerEmail);

                // Add CC recipient(s)
               // mailMessage.Bcc.Add(ccEmail); // e.g., "someone@example.com" or multiple: mailMessage.CC.Add(new MailAddress("someone@example.com", "Display Name"));

                // Asynchronous Email Sending
                await smtpClient.SendMailAsync(mailMessage);

                return isEmailSent = true;
            }
            catch (Exception ex)
            {
                return isEmailSent = false;
            }
        }

        public static string PrepareEmailBody(GetOrdersDetailsResponse response)
        {

            CultureInfo culture = new CultureInfo("en-IN");

            string emailBody = $@"
<html>
<head>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
</head>
<body style='margin:0; padding:20px; background-color:#f4f4f4; font-family:Arial, sans-serif;'>
    <table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f4f4f4;'>
        <tr>
            <td align='center'>
                <table width='600' cellpadding='0' cellspacing='0' border='0' style='background:#ffffff; padding:20px; border-radius:8px; box-shadow:0px 0px 10px rgba(0,0,0,0.1);'>
                    <tr>
                        <td align='center' style='padding-bottom:10px;'>
                            <img src='https://aadhakilo.blob.core.windows.net/images/aadhakilo_tm.png' alt='Aadhakilo Logo' style='height:50px; display:block;'/>
                        </td>
                    </tr>
                    <tr>
                        <td align='center'>
                            <h2 style='color:{(response.OrdersDetails.DeliveryStatus == "Order Placed" || response.OrdersDetails.DeliveryStatus == "Order Delivered" ? "#1aed3d" : "#d32f2f")}; margin:0;'>{response.OrdersDetails.DeliveryStatus}</h2>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding-top:10px;'>
                            <p style='font-size:14px; color:#555; line-height:1.6;'>Hello <strong>{response.OrdersDetails.UserName ?? ""}</strong>,</p>
                            <p style='font-size:14px; color:#555; line-height:1.6;'>Your order ID <strong>{response.OrdersDetails.ReferenceID}</strong> is currently <strong>{response.OrdersDetails.DeliveryStatus}</strong>.</p>
                        </td>
                    </tr>
                    <tr>
                        <td style='background:#f8f8f8; padding:15px; border-radius:5px; margin:15px 0;'>
                            <p style='margin:5px 0; font-size:14px;'>{response.OrdersDetails.DeliveryTime}</p>
                        </td>
                    </tr>
                    <tr>
                        <td style='background:#f8f8f8; padding:15px;'>
                            <p style='margin:5px 0; font-size:14px;'><strong>Delivery To:</strong></p>
                            <p style='margin:5px 0; font-size:14px;'>{response.OrdersDetails.SelectedAddress}</p>
                        </td>
                    </tr>
                    <tr>
                        <td style='background:#f8f8f8; padding:15px;'>
                            <p style='margin:5px 0; font-size:14px;'><strong>Items Amount:</strong> {response.OrdersDetails.ItemAmount.ToString("C", culture)}</p>
                            <p style='margin:5px 0; font-size:14px;'><strong>Handling Fee:</strong> {response.OrdersDetails.HandlingFee.ToString("C", culture)}</p>
                            <p style='margin:5px 0; font-size:14px;'><strong>Delivery Fee:</strong> {response.OrdersDetails.DeliveryFee.ToString("C", culture)}</p>
                            <p style='margin:5px 0; font-size:14px;'><strong>CGST:</strong> {response.OrdersDetails.CGST.ToString("C", culture)}</p>
                            <p style='margin:5px 0; font-size:14px;'><strong>SGST:</strong> {response.OrdersDetails.SGST.ToString("C", culture)}</p>
                            <p style='margin:5px 0; font-size:14px;'><strong>Discount:</strong> {response.OrdersDetails.Discount.ToString("C", culture)}</p>
                            <p style='margin:5px 0; font-size:14px;'><strong>Total Amount:</strong> <strong style='color:#d32f2f;'>{response.OrdersDetails.TotalAmount.ToString("C", culture)}</strong></p>
                        </td>
                    </tr>
                    <tr>
                        <td align='center' style='padding-top:20px;'>
                            <h3 style='color:#333;'>Order Details:</h3>
                        </td>
                    </tr>
                    <tr>
                        <td style='padding-top:10px;'>
                            <table width='100%' cellpadding='0' cellspacing='0' border='1' style='border-collapse:collapse;'>
                                <thead>
                                    <tr style='background-color:#2e7d32; color:#ffffff;'>
                                        <th align='left' style='padding:10px;'>Item</th>
                                        <th align='left' style='padding:10px;'>Quantity</th>
                                        <th align='left' style='padding:10px;'>Price</th>
                                        <th align='left' style='padding:10px;'>Total</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    {string.Join("", response.OrderProducts.ConvertAll(bp =>
                                         $"<tr>" +
                                         $"<td style='padding:10px;'>{bp.SubCategory}</td>" +
                                         $"<td style='padding:10px;font-size:12px;'>{bp.Units} * {bp.Quantity}</td>" +
                                         $"<td style='padding:10px;'>{bp.Price.ToString("C", culture)}</td>" +
                                         $"<td style='padding:10px;'>{bp.TotalPrice.ToString("C", culture)}</td>" +
                                         $"</tr>"
                                     ))}
                                </tbody>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td align='center' style='padding-top:20px;'>
                            <p style='font-size:14px; color:#555;'>Thank you for shopping with <strong>Aadhakilo</strong>! We appreciate your business.</p>
                        </td>
                    </tr>
                    <tr>
                        <td align='center' style='padding-top:10px; font-size:12px; color:#777;'>
                            <p>&copy; {DateTime.Now.Year} Aadhakilo. All rights reserved.</p>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
    </table>
</body>
</html>";

            return emailBody;
        }


    }
}
