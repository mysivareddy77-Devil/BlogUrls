using AadhakiloBackOfficeAPI.DTO;
using AadhakiloBackOfficeAPI.Entities;
using AadhakiloBackOfficeAPI.Repositories;
using AadhakiloBackOfficeAPI.Services;
using Microsoft.Extensions.Configuration;

namespace AadhakiloBackOfficeAPI.EndPoint;

public static class AadhakiloEndPoint
{
    public static RouteGroupBuilder MapAadhakiloEndPoint(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/").WithParameterValidation();

        //GetOrders with post a date range
        group.MapPost("/GetOrders", async (IAadhakiloRepository repository, GetOrdersDateRangeReq request) =>
        {          
            var orders = await repository.GetOrdersAsync(request);
            return Results.Ok(orders);
        });
     
        //UpdateDeliveryStatus this api only used in backoffice and partner portal to update order status
        group.MapPost("/UpdateDeliveryStatus", async (IAadhakiloRepository repository, UpdateDeliveryStatusReq request) =>
        {
            await repository.UpdateDeliveryStatus(request);

            if (request.DeliveryStatus == "Order Delivered")
            {
                await repository.InsertInvoices(request.OrderID);
            }
            return Results.Ok();
        });

        //Get Orders Details with OrderID
        group.MapGet("/GetOrdersDetails/{OrderID}", async (long OrderID, IAadhakiloRepository repository) =>
        {
            var orderdetails = repository.GetOrderDetailsByIdAsync(OrderID);
            var orderproducts = await repository.GetOrderProductsByOrderIdAsync(OrderID);
            var communicationLog =  repository.GetCommunicationLog(OrderID);
            Invoices Invoices = await repository.GetInvoiceID(OrderID);


            bool isverifyEmail = false;

            if (!string.IsNullOrWhiteSpace(orderdetails.Email))
            {
                isverifyEmail = repository.GetEmailVerifyStatus(orderdetails.PhoneNumber, orderdetails.Email);
            }

            GetOrdersDetailsResponse response = new GetOrdersDetailsResponse();
            response.OrdersDetails = orderdetails;
            response.OrderProducts = orderproducts;
            response.communicationLog = communicationLog; 
            response.isEmailVerify = isverifyEmail;
            if (Invoices != null)
            {
                response.InvoiceID = Invoices.id;
            }

            return Results.Ok(response);
        });

        //Daily Demand
        group.MapGet("/DailyDemand", async (IAadhakiloRepository repository) =>
        {
            var demand = await repository.GetDemandAsync();
            return Results.Ok(demand);
        });

        //get categories
        group.MapGet("/GetCategories", async (IAadhakiloRepository repository) =>
        {
            var categories = await repository.GetCategories();
            return Results.Ok(categories);
        });

        //Add categories
        group.MapPost("/AddCategories", async (IAadhakiloRepository repository, CategoryRequest categories) =>
        {
            await repository.AddCategory(categories.Categories,categories.AgentName);
            return Results.Created();
        });

        //Update categories
        group.MapPost("/UpdateCategories", async (IAadhakiloRepository repository, CategoryRequest categories) =>
        {
            await repository.UpdateCategory(categories.Categories, categories.AgentName);
            return Results.Created();
        });
        
        //get sub categories
        group.MapGet("/GetSubCategories", async (IAadhakiloRepository repository) =>
        {
            var subCategories = await repository.GetSubCategories();
            return Results.Ok(subCategories);
        });

            // Get Blog Urls
            group.MapGet("/GetBlogUrls", async (IAadhakiloRepository repository) =>
            {
                var blogUrls = await repository.GetBlogUrls();

                return Results.Ok(blogUrls);
            });

            group.MapPost("/AddBlogUrl", async (IAadhakiloRepository repository, BlogUrlDto request) =>
    {
        // Convert DTO → Entity
        var entity = new BlogUrls
        {
            SubCategoryID = request.SubCategoryID,
            BlogName = request.BlogName,
            BlogUrl = request.BlogUrl
        };

        await repository.AddBlogUrl(entity, request.AgentName);

        return Results.Ok(request);
    });
            // Update Blog Url
            group.MapPost("/UpdateBlogUrl", async (IAadhakiloRepository repository, BlogUrlDto request) =>
    {
        var entity = new BlogUrls
        {
            Id = request.Id, 
            SubCategoryID = request.SubCategoryID,
            BlogName = request.BlogName,
            BlogUrl = request.BlogUrl
        };

        await repository.UpdateBlogUrl(entity, request.AgentName);

        return Results.Ok(request);
    });
        //add Sub categories
        group.MapPost("/AddSubCategories", async (IAadhakiloRepository repository, SubCategoriesRequest subCategories) =>
        {
            await repository.AddSubCategories(subCategories.subCategories,subCategories.agentName);
            return Results.Ok(subCategories);
        });


        //Update categories
        group.MapPost("/UpdateSubCategories", async (IAadhakiloRepository repository, SubCategoriesRequest subCategories) =>
        {
            await repository.UpdateSubCategories(subCategories.subCategories, subCategories.agentName);
            return Results.Ok(subCategories);
        });


        //get Subcategory details
        group.MapGet("/GetSubCategoryDetails", async (IAadhakiloRepository repository) =>
        {
            var subCategories = await repository.GetSubCategoryDetails();
            return Results.Ok(subCategories);
        });

        //add Sub categories
        group.MapPost("/AddSubCategoryDetails", async (IAadhakiloRepository repository, SubCategoriesDetailsRequest req) =>
        {
            await repository.AddSubCategoryDetails(req.subCategoriesDetails, req.agentName);
            return Results.Ok(req);
        });

        //Update categories
        group.MapPost("/UpdateSubCategoryDetails", async (IAadhakiloRepository repository, SubCategoriesDetailsRequest req) =>
        {
            await repository.UpdateSubCategoriesDetails(req.subCategoriesDetails,req.agentName);
            return Results.Ok(req);
        });

        //get users
        group.MapGet("/GetUsers", async (IAadhakiloRepository repository) =>
        {
            var users = await repository.GetUsers();
            return Results.Ok(users);
        });

        //get PinCodes
        group.MapGet("/GetPinCodes", async (IAadhakiloRepository repository) =>
        {
            var pincodes = await repository.GetPincodes();
            return Results.Ok(pincodes);
        });

        //Add PinCodes
        group.MapPost("/AddPinCodes", async (IAadhakiloRepository repository, OperatedPinCodes operatedPinCodes) =>
        {
            await repository.AddPincodes(operatedPinCodes);
            return Results.Ok(operatedPinCodes);
        });

        //Update Pincodes
        group.MapPost("/UpdatePinCodes", async (IAadhakiloRepository repository, OperatedPinCodes operatedPinCodes) =>
        {
            await repository.UpdatePincodes(operatedPinCodes);
            return Results.Ok(operatedPinCodes);
        });      

        // POST endpoint to send order details via Email, WhatsApp, and SMS
        group.MapPost("/SendOrderDetails", async (IAadhakiloRepository repository, SendCommunicationRequest sendCommunicationRequest, IConfiguration configuration) =>
        {
            // Get app settings
            AadhakiloSettings aadhakiloSettings = repository.GetAadhakiloSettings();

            // Fetch order and product details
            var orderdetails = repository.GetOrderDetailsByIdAsync(sendCommunicationRequest.OrderID);
            var orderproducts = await repository.GetOrderProductsByOrderIdAsync(sendCommunicationRequest.OrderID);

            bool isverifyEmail = false;

            if (!string.IsNullOrWhiteSpace(orderdetails.Email))
            {
                 isverifyEmail = repository.GetEmailVerifyStatus(orderdetails.PhoneNumber, orderdetails.Email);
            }

            // Prepare response
            GetOrdersDetailsResponse response = new GetOrdersDetailsResponse();
            response.OrdersDetails = orderdetails;
            response.OrderProducts = orderproducts;

            if (orderdetails != null)
            {
                CommunicationLog communicationLog = new CommunicationLog();
                // Send email if enabled and requested
                if (sendCommunicationRequest.isEmailSent && aadhakiloSettings.SendViaMail && isverifyEmail)
                {
                    string emailBody = EmailService.PrepareEmailBody(response);
                    string emailSubject = "Order Confirmation - " + orderdetails.ReferenceID;
                    communicationLog.isEmailSent = await EmailService.SendEmail(orderdetails.Email, emailBody, emailSubject, configuration);
                    communicationLog.EmailContent = emailBody;
                }
                else
                {
                    communicationLog.isEmailSent = false;
                }

                // Send WhatsApp message if enabled and requested
                if (sendCommunicationRequest.isWhatsAppSent && aadhakiloSettings.SendViaWhatsApp)
                {
                    communicationLog.WhatsAppContent = "order_confirmation";

                    communicationLog.isWhatsAppSent = await WhatsAppService.SendWhatsAppTemplate(orderdetails, configuration);
                }
                else
                {
                    communicationLog.isWhatsAppSent = false;
                }

                // Send SMS if enabled and requested
                if (sendCommunicationRequest.isSMSSent && aadhakiloSettings.SendViaSMS)
                {
                    string SMSContent = $"Your order #{orderdetails.ReferenceID} has been successfully placed. " +
                                        $"Thank you for shopping with us. We’ll notify you once your order is out for delivery. " +
                                        $"Happy shopping with Aadhakilo.";

                    communicationLog.SMSContent = SMSContent;
                    communicationLog.isSMSSent = await SMSService.SendSMSAsync(orderdetails.PhoneNumber, SMSContent, configuration);
                }
                else
                {
                    communicationLog.isSMSSent = false;
                }

                communicationLog.OrderID = sendCommunicationRequest.OrderID;

                await repository.StoreCommunicationLog(communicationLog);
            }

            // Return order details response
            return Results.Ok(sendCommunicationRequest);
        });


        // POST endpoint Send Whatsapp Message
        group.MapPost("/SendWhatsappMessage", async (IAadhakiloRepository repository, SendWhatsappMessageRequest sendWhatsappMessageRequest, IConfiguration configuration) =>
        {
            // Get app settings
            AadhakiloSettings aadhakiloSettings = repository.GetAadhakiloSettings();

            // Fetch order and product details
            var orderdetails = repository.GetOrderDetailsByIdAsync(sendWhatsappMessageRequest.OrderID);
            var orderproducts = await repository.GetOrderProductsByOrderIdAsync(sendWhatsappMessageRequest.OrderID);

            bool isverifyEmail = false;

            if (!string.IsNullOrWhiteSpace(orderdetails.Email))
            {
                isverifyEmail = repository.GetEmailVerifyStatus(orderdetails.PhoneNumber, orderdetails.Email);
            }

            // Prepare response
            GetOrdersDetailsResponse response = new GetOrdersDetailsResponse();
            response.OrdersDetails = orderdetails;
            response.OrderProducts = orderproducts;

            if (orderdetails != null)
            {
                // Send WhatsApp message if enabled and requested
                if (aadhakiloSettings.SendViaWhatsApp)
                {
                    await WhatsAppService.SendWhatsAppTemplatev1(orderdetails, configuration, sendWhatsappMessageRequest.WhatsappTemplate);
                }                        
            }

            // Return order details response
            return Results.Ok(sendWhatsappMessageRequest);
        });


        //get Coupons
        group.MapGet("/GetCoupons", async (IAadhakiloRepository repository) =>
        {
            var Coupons = await repository.GetCoupons();
            return Results.Ok(Coupons);
        });

        //Add Coupons
        group.MapPost("/AddCoupons", async (IAadhakiloRepository repository, Coupons coupons) =>
        {
            await repository.AddCoupons(coupons);
            return Results.Ok(coupons);
        });

        //Update Coupons
        group.MapPost("/UpdateCoupons", async (IAadhakiloRepository repository, Coupons coupons) =>
        {
            await repository.UpdateCoupons(coupons);
            return Results.Ok(coupons);
        });

        //Check Payment Status
        group.MapGet("/RazorPayPaymentStatus/{OrderID}", async (string OrderID, IAadhakiloRepository repository) =>
        {
            var credentils = await repository.GetCredentials();
            var order = await RazorPayService.GetRazorPayOrderAPI(OrderID, credentils.razorPayAPIKey, credentils.razorPayAPISecrete);

            return Results.Ok(order);
        });

        //Update Coupons
        group.MapPost("/InsertNotes", async (IAadhakiloRepository repository, Note note) =>
        {
            await repository.InsertNotes(note);
            return Results.Ok(note);
        });

        //Check Payment Status
        group.MapGet("/GetNotes/{OrderID}", async (long OrderID, IAadhakiloRepository repository) =>
        {
            var notes = await repository.GetNotes(OrderID);

            return Results.Ok(notes);
        });

        //Check Payment Status
        group.MapGet("/GetWhatsappInboxMessage", async (IAadhakiloRepository repository) =>
        {
            var messages = await repository.GetWhatsappInboxMessage();

            return Results.Ok(messages);
        });

        //Insert Procurement
        group.MapPost("/InsertProcurement", async (IAadhakiloRepository repository, Expenses procure) =>
        {
            await repository.InsertProcurement(procure);
            return Results.Ok(procure);
        });

        //Get Procurement
        group.MapGet("/GetProcurement", async (IAadhakiloRepository repository) =>
        {
            var procurement = await repository.GetProcurement();

            return Results.Ok(procurement);
        });

        //Update Procurement
        group.MapPost("/UpdateProcurement", async (IAadhakiloRepository repository, Expenses procure) =>
        {
             await repository.UpdateProcurement(procure);

            return Results.Ok(procure);
        });

        //Get GetDistinctItems
        group.MapGet("/GetDistinctItems", async (IAadhakiloRepository repository) =>
        {
            var DistinctItems = await repository.GetDistinctItems();
             
            return Results.Ok(DistinctItems);
        });

        // Add Booking Endpoint
        group.MapPost("/AddBooking", async (IAadhakiloRepository repository, AddBookingRequest request) =>
        {
            request.Booking.ReferenceID = "ADKBKG" + DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day;
            
            // Step 1: Insert booking
            long bookingID = await repository.AddBooking(request.Booking);

            request.Booking.id = bookingID;

            if (bookingID == 0)
            {
                return Results.BadRequest(new { Message = "Failed to create booking." });
            }

            // Now, update the ReferenceID with the correct booking.id
            request.Booking.ReferenceID = "ADKBKG" + DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + bookingID;

            // Update the booking with the correct ReferenceID
            repository.UpdateBooking(request.Booking);

            // Step 2: Assign booking ID to products
            request.BookingProducts.ForEach(p => p.BookingID = bookingID);
            request.BookingProducts.ForEach(p => p.ImageURL = "https://aadhakilo.blob.core.windows.net/images/" + p.SubCategory.ToLower().Replace(" ", "_") + ".png");

            // Step 3: Save products
            await repository.AddBookingProducts(request.BookingProducts);

            return Results.Ok(new { BookingID = bookingID, Message = "Booking and products added successfully." });
        });

        // Add Booking Endpoint
        group.MapPost("/AddBookingProduct", async (IAadhakiloRepository repository, List<BookingProduct> request) =>
        {      
            request.ForEach(p => p.ImageURL = "https://aadhakilo.blob.core.windows.net/images/" + p.SubCategory.ToLower().Replace(" ", "_") + ".png");

            // Step 3: Save products
            await repository.AddBookingProducts(request);

            return Results.Ok(new { BookingID = request[0].BookingID, Message = "Booking and products added successfully." });
        });

        // Update Net Price
        group.MapGet("/GetBookingProducts", async (IAadhakiloRepository repository) =>
        {
            var GetBookingProducts = await repository.GetBookingProducts();       

            return Results.Ok(GetBookingProducts);
        });

        // Update Net Price
        group.MapPost("/UpdateNetPrice", async (IAadhakiloRepository repository, BookingProductNetPrice request) =>
        {
            await repository.UpdateNetPrice(request);

            return Results.Ok();
        });

        // Get Partner Delivery Summary
        group.MapPost("/GetPartnerDeliverySummary", async (IAadhakiloRepository repository, PartnerDeliverySummaryRequest request) =>
        {
            var partnerPerformace = await repository.GetPartnerDeliverySummary(request);

            return Results.Ok(partnerPerformace);
        });

        // Insert Error Log
        group.MapPost("/InsertErrorLog", async (IAadhakiloRepository repository, ErrorLog request) =>
        {
            await repository.InsertErrorLog(request);

            return Results.Created("/InsertErrorLog", request);
        });

        // Update Order Amounts
        group.MapPost("/UpdateOrderAmounts", async (IAadhakiloRepository repository, UpdateOrderAmountsRequest request) =>
        {
            await repository.UpdateOrderAmounts(request);

            return Results.Ok(request);
        });

         // Update Order Amounts
        group.MapPost("/UpdateBookingProduct", async (IAadhakiloRepository repository, UpdateBookingProductRequest request) =>
        {
            await repository.UpdateBookingProduct(request);

            return Results.Ok(request);
        });

        // CallIntiate
        /*
        group.MapPost("/CallIntiate", async (IAadhakiloRepository repository, ConnectCallRequest request) =>
        {
            await repository.ConnectCall(request);

            return Results.Ok(request);
        });
        */
        

        return group;
    }
}

