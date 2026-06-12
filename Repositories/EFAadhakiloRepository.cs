using System.Data;
using AadhakiloBackOfficeAPI.Data;
using AadhakiloBackOfficeAPI.Entities;
using AadhakiloBackOfficeAPI.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AadhakiloBackOfficeAPI.Repositories
{
    public class EFAadhakiloRepository : IAadhakiloRepository
    {
        private readonly AadhakiloStoreContext dbContext;

        public EFAadhakiloRepository(AadhakiloStoreContext dbContext)
        {
            this.dbContext = dbContext;
        }

        //Get Credentials
        public async Task<Credentials> GetCredentials()
        {
            var creds = await dbContext.credentials.Where(c => c.IsActive).FirstOrDefaultAsync();
            if (creds != null)
            {
                return creds;
            }

            return null;
        }


        // Get Orders by Date Range
        public async Task<List<GetOrders>> GetOrdersAsync(GetOrdersDateRangeReq request)
        {
            return await dbContext.getOrders
                .FromSqlRaw("EXEC GetOrdersByDateRange_bo @FromDate, @ToDate, @DeliveryStatus",
                    new SqlParameter("@FromDate", request.FromDate),
                    new SqlParameter("@ToDate", request.ToDate),
                    new SqlParameter("@DeliveryStatus", request.DeliveryStatus))
                .ToListAsync();
        }

        // Get Partner Delivery Summary
        public async Task<List<PartnerDeliverySummary>> GetPartnerDeliverySummary(PartnerDeliverySummaryRequest request)
        {
            return await dbContext.partnerDeliverySummaries
                .FromSqlRaw("EXEC GetPartnerDeliverySummary @FromDate, @ToDate",
                    new SqlParameter("@FromDate", request.FromDate),
                    new SqlParameter("@ToDate", request.ToDate))
                .ToListAsync();
        }

        // Aadhakilo partnerGet Orders by Date Range
        public async Task<List<BookingDTO>> GetOrdersPlaced()
        {
            return await dbContext.bookingDTO
                .FromSqlRaw("EXEC GetOrdersPlaced_ap")                 
                .ToListAsync();
        }

        public GetOrdersDetails GetOrderDetailsByIdAsync(long orderId)
        {
            var result = dbContext.ordersDetails
                .FromSqlRaw("EXEC GetOrderDetailsById_bo @OrderID", new SqlParameter("@OrderID", orderId)).AsEnumerable()
                .FirstOrDefault();

            return result;
        }

        public CommunicationLog GetCommunicationLog(long orderId)
        {
            var result = dbContext.communicationLog
                .FromSqlRaw("EXEC GetCommunicationLogByOrderID_bo @OrderID", new SqlParameter("@OrderID", orderId)).AsEnumerable()
                .FirstOrDefault();

            return result;
        }


        public async Task<List<OrderProducts>> GetOrderProductsByOrderIdAsync(long orderId)
        {
            return await dbContext.orderProducts
                .FromSqlRaw("EXEC GetOrderProductsByOrderId_bo @OrderID", new SqlParameter("@OrderID", orderId))
                .ToListAsync();
        }


        //Get Demand
        public async Task<List<DailyDemand>> GetDemandAsync()
        {
            return await dbContext.dailyDemand
                .FromSqlRaw("EXEC CalculateDailyDemand_bo")
                .ToListAsync();
        } 
        
        //Get whatsapp inbox
        public async Task<List<WhatsappInboxMessage>> GetWhatsappInboxMessage()
        {
            return await dbContext.whatsappInboxMessage
                .FromSqlRaw("EXEC GetTopWhatsappInboxMessages")
                .ToListAsync();
        }



        public async Task UpdateDeliveryStatus(UpdateDeliveryStatusReq request)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateDeliveryStatus_bo @p0, @p1",
                request.OrderID,
                request.DeliveryStatus
            );
        } 
        
        public async Task UpdateDeliveryStatusPartner(UpdateDeliveryStatusPartnerReq request)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateDeliveryStatus_ap @p0, @p1,@p2,@p3",
                request.OrderID,
                request.PartnerID,
                request.DeliveryStatus,
                DateTime.Now.IST()
            );
        }

        //Get categories
        public async Task<List<Categories>> GetCategories()
        {
            return await dbContext.categories.FromSqlRaw("EXEC GetAllCategories_bo").ToListAsync();
        }
        
        //Get categories Bulk
        public async Task<List<Categories>> GetCategoriesBulk()
        {
            return await dbContext.categories.FromSqlRaw("EXEC GetAllCategoriesBulk_bo").ToListAsync();
        }

        // Add categories
        public async Task AddCategory(Categories categories, string agentName)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                @"
        EXEC sp_set_session_context @key = N'AgentName', @value = {0};

        EXEC InsertCategory_bo 
            @Category     = {1},
            @ImageURL     = {2},
            @Priority     = {3},
            @UpdatedBy    = {4},
            @isAvailable  = {5}
        ",
                agentName,
                categories.Category,
                categories.ImageURL,
                categories.Priority,
                agentName,
                categories.isAvailable
            );
        }

        //Add categories bulk
        public async Task AddCategoryBulk(Categories categories)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertCategoryBulk_bo @p0, @p1, @p2, @p3",
                categories.Category,
                categories.ImageURL,
                categories.Priority,
                categories.isAvailable
            );
        }
        public async Task UpdateCategory(Categories categories, string agentName)
        {
            var idParam = new SqlParameter("@Id", categories.id);
            var categoryParam = new SqlParameter("@Category", categories.Category ?? (object)DBNull.Value);
            var imageUrlParam = new SqlParameter("@ImageURL", categories.ImageURL ?? (object)DBNull.Value);
            var priorityParam = new SqlParameter("@Priority", categories.Priority);
            var updatedByParam = new SqlParameter("@UpdatedBy", agentName);
            var isAvailableParam = new SqlParameter("@IsAvailable", categories.isAvailable);

            await dbContext.Database.ExecuteSqlRawAsync(
                @"
        EXEC sp_set_session_context @key=N'AgentName', @value=@UpdatedBy;

        EXEC UpdateCategory_bo
            @Id,
            @Category,
            @ImageURL,
            @Priority,
            @UpdatedBy,
            @IsAvailable
        ",
                updatedByParam,
                idParam,
                categoryParam,
                imageUrlParam,
                priorityParam,
                isAvailableParam
            );
        }
        //update category bulk
        public async Task UpdateCategoryBulk(Categories categories)
        {
            var idParam = new SqlParameter("@Id", categories.id);
            var categoryParam = new SqlParameter("@Category", categories.Category ?? (object)DBNull.Value);
            var imageUrlParam = new SqlParameter("@ImageURL", categories.ImageURL ?? (object)DBNull.Value);
            var priorityParam = new SqlParameter("@Priority", categories.Priority);
            var isAvailableParam = new SqlParameter("@IsAvailable", categories.isAvailable);

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateCategoryBulk_bo @Id, @Category, @ImageURL, @Priority, @IsAvailable",
                idParam, categoryParam, imageUrlParam, priorityParam, isAvailableParam
            );
        }

        //Get sub categories
        public async Task<List<SubCategories>> GetSubCategories()
        {
            return await dbContext.subCategories.FromSqlRaw("EXEC GetAllSubCategories_bo").ToListAsync();
        }

        // Get all Blog URLs (latest first)
public async Task<List<BlogUrls>> GetBlogUrls()
{
    return await dbContext.blogUrls
        .OrderByDescending(x => x.Id)
        .ToListAsync();
}

// Get Blog by Id (for edit screen)
public async Task<BlogUrls?> GetBlogUrlById(long id)
{
    return await dbContext.blogUrls
        .FirstOrDefaultAsync(x => x.Id == id);
}

// Get Blogs by SubCategory (for category/product pages)
public async Task<List<BlogUrls>> GetBlogsBySubCategory(int subCategoryId)
{
    return await dbContext.blogUrls
        .Where(x => x.SubCategoryID == subCategoryId)
        .OrderByDescending(x => x.Id)
        .ToListAsync();
}

// Add Blog URL (with duplicate validation)
public async Task AddBlogUrl(BlogUrls blogUrl, string agentName)
{
    var exists = await dbContext.blogUrls
        .AnyAsync(x => x.SubCategoryID == blogUrl.SubCategoryID
                    && x.BlogUrl == blogUrl.BlogUrl);

    if (exists)
    {
        throw new Exception("Duplicate Blog URL for this SubCategory");
    }

    await dbContext.blogUrls.AddAsync(blogUrl);
    await dbContext.SaveChangesAsync();
}

// Update Blog URL (safe update)
public async Task UpdateBlogUrl(BlogUrls blogUrl, string agentName)
{
    var existing = await dbContext.blogUrls
        .FirstOrDefaultAsync(x => x.Id == blogUrl.Id);

    if (existing == null)
    {
        throw new Exception("Blog not found");
    }

    var duplicate = await dbContext.blogUrls
        .AnyAsync(x => x.SubCategoryID == blogUrl.SubCategoryID
                    && x.BlogUrl == blogUrl.BlogUrl
                    && x.Id != blogUrl.Id);

    if (duplicate)
    {
        throw new Exception("Duplicate Blog URL exists");
    }

    existing.SubCategoryID = blogUrl.SubCategoryID;
    existing.BlogName = blogUrl.BlogName;
    existing.BlogUrl = blogUrl.BlogUrl;

    await dbContext.SaveChangesAsync();
}

          //Get sub categories bulk
        public async Task<List<SubCategories>> GetSubCategoriesBulk()
        {
            return await dbContext.subCategories.FromSqlRaw("EXEC GetAllSubCategoriesBulk_bo").ToListAsync();
        }

        // Add sub categories
        public async Task AddSubCategories(SubCategories subCategories, string agentName)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                @"
        EXEC sp_set_session_context @key = N'AgentName', @value = {0};

        EXEC InsertSubCategory_bo
            @CategoryID    = {1},
            @SubCategory   = {2},
            @ImageURL      = {3},
            @Price         = {4},
            @Quantity      = {5},
            @Units         = {6},
            @Priority      = {7},
            @Stock         = {8},
            @MaxItem       = {9},
            @HSNCode       = {10},
            @GSTPercentage = {11},
            @UpdatedBy     = {12},
            @isAvailable   = {13}
        ",

                agentName,
                subCategories.CategoryID,
                subCategories.SubCategory,
                subCategories.ImageURL,
                subCategories.Price,
                subCategories.Quantity,
                subCategories.Units,
                subCategories.Priority,
                subCategories.Stock,
                subCategories.MaxItem,
                subCategories.HSNCode,
                subCategories.GSTPercentage,
                agentName,
                subCategories.isAvailable
            );
        }

        //Add sub categories bulk
        public async Task AddSubCategoriesBulk(SubCategories subCategories)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertSubCategoryBulk_bo @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10, @p11",
                subCategories.CategoryID,
                subCategories.SubCategory,
                subCategories.ImageURL,
                subCategories.Price,
                subCategories.Quantity,
                subCategories.Units,
                subCategories.Priority,
                subCategories.Stock,
                subCategories.MaxItem,
                subCategories.HSNCode,
                subCategories.GSTPercentage,
                subCategories.isAvailable
            );
        }

        // Update sub categories
        public async Task UpdateSubCategories(SubCategories subCategories, string agentName)
        {
            var idParam = new SqlParameter("@id", subCategories.id);
            var categoryIdParam = new SqlParameter("@CategoryID", subCategories.CategoryID);
            var subCategoryParam = new SqlParameter("@SubCategory", subCategories.SubCategory ?? (object)DBNull.Value);
            var imageUrlParam = new SqlParameter("@ImageURL", subCategories.ImageURL ?? (object)DBNull.Value);
            var priceParam = new SqlParameter("@Price", subCategories.Price);
            var quantityParam = new SqlParameter("@Quantity", subCategories.Quantity);
            var unitsParam = new SqlParameter("@Units", subCategories.Units ?? (object)DBNull.Value);
            var priorityParam = new SqlParameter("@Priority", subCategories.Priority);
            var stockParam = new SqlParameter("@Stock", subCategories.Stock);
            var maxItemParam = new SqlParameter("@MaxItem", subCategories.MaxItem);
            var hsnCodeParam = new SqlParameter("@HSNCode", subCategories.HSNCode ?? (object)DBNull.Value);
            var gstParam = new SqlParameter("@GSTPercentage", subCategories.GSTPercentage);
            var agentNameParam = new SqlParameter("@UpdatedBy", agentName);
            var isAvailableParam = new SqlParameter("@isAvailable", subCategories.isAvailable);

            await dbContext.Database.ExecuteSqlRawAsync(
                @"EXEC sp_set_session_context @key=N'AgentName', @value={0};
          EXEC UpdateSubCategory_bo 
          @id, @CategoryID, @SubCategory, @ImageURL, @Price, @Quantity, 
          @Units, @Priority, @Stock, @MaxItem, @HSNCode, 
          @GSTPercentage,@UpdatedBy, @isAvailable",

                agentName,
                idParam,
                categoryIdParam,
                subCategoryParam,
                imageUrlParam,
                priceParam,
                quantityParam,
                unitsParam,
                priorityParam,
                stockParam,
                maxItemParam,
                hsnCodeParam,
                gstParam,
                agentNameParam,
                isAvailableParam
            );
        }

        //update sub categories bulk
        public async Task UpdateSubCategoriesBulk(SubCategories subCategories)
        {
            var idParam = new SqlParameter("@id", subCategories.id);
            var categoryIdParam = new SqlParameter("@CategoryID", subCategories.CategoryID);
            var subCategoryParam = new SqlParameter("@SubCategory", subCategories.SubCategory ?? (object)DBNull.Value);
            var imageUrlParam = new SqlParameter("@ImageURL", subCategories.ImageURL ?? (object)DBNull.Value);
            var priceParam = new SqlParameter("@Price", subCategories.Price);
            var quantityParam = new SqlParameter("@Quantity", subCategories.Quantity);
            var unitsParam = new SqlParameter("@Units", subCategories.Units ?? (object)DBNull.Value);
            var priorityParam = new SqlParameter("@Priority", subCategories.Priority);
            var stockParam = new SqlParameter("@Stock", subCategories.Stock);
            var maxItemParam = new SqlParameter("@MaxItem", subCategories.MaxItem);
            var hsnCodeParam = new SqlParameter("@HSNCode", subCategories.HSNCode ?? (object)DBNull.Value);
            var gstParam = new SqlParameter("@GSTPercentage", subCategories.GSTPercentage);
            var isAvailableParam = new SqlParameter("@isAvailable", subCategories.isAvailable);

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateSubCategoryBulk_bo @id, @CategoryID, @SubCategory, @ImageURL, @Price, @Quantity, @Units, @Priority, @Stock, @MaxItem, @HSNCode, @GSTPercentage, @isAvailable",
                idParam, categoryIdParam, subCategoryParam, imageUrlParam, priceParam, quantityParam, unitsParam,
                priorityParam, stockParam, maxItemParam, hsnCodeParam, gstParam, isAvailableParam
            );
        }

        //Get sub categories details
        public async Task<List<SubCategoriesDetails>> GetSubCategoryDetails()
        {
            return await dbContext.subCategoriesDetails.FromSqlRaw("EXEC GetSubCategoriesDetails_bo").ToListAsync();
        }

        //Get sub categories details bulk
        public async Task<List<SubCategoriesDetails>> GetSubCategoryDetailsBulk()
        {
            return await dbContext.subCategoriesDetails.FromSqlRaw("EXEC GetSubCategoriesDetailsBulk_bo").ToListAsync();
        }

        // Add sub category details
        public async Task AddSubCategoryDetails(SubCategoriesDetails subCategoriesDetails, string agentName)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                @"
        EXEC InsertSubCategoriesDetails_bo
            @SubCategoryID = {0},
            @Return        = {1},
            @Exchange      = {2},
            @Imported      = {3},
            @Organic       = {4},
            @Brand         = {5},
            @GoodFor       = {6},
            @ShelfDays     = {7},
            @FSSAI         = {8},
            @TradeLicense  = {9},
            @UpdatedBy     = {10},
            @Description   = {11}
        ",
                subCategoriesDetails.SubCategoryID,
                subCategoriesDetails.Return,
                subCategoriesDetails.Exchange,
                subCategoriesDetails.Imported,
                subCategoriesDetails.Organic,
                subCategoriesDetails.Brand,
                subCategoriesDetails.GoodFor,
                subCategoriesDetails.ShelfDays,
                subCategoriesDetails.FSSAI,
                subCategoriesDetails.TradeLicense,
                agentName,
                subCategoriesDetails.Description
            );
        }

        //Add sub categories details bulk
        public async Task AddSubCategoryDetailsBulk(SubCategoriesDetails subCategoriesDetails)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertSubCategoriesDetailsBulk_bo @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9, @p10",
                subCategoriesDetails.SubCategoryID,
                subCategoriesDetails.Return,
                subCategoriesDetails.Exchange,
                subCategoriesDetails.Imported,
                subCategoriesDetails.Organic,
                subCategoriesDetails.Brand,
                subCategoriesDetails.GoodFor,
                subCategoriesDetails.ShelfDays,
                subCategoriesDetails.FSSAI,
                subCategoriesDetails.TradeLicense,
                subCategoriesDetails.Description
            );
        }

        //Update sub categories details
        public async Task UpdateSubCategoriesDetails(SubCategoriesDetails subCategoriesDetails,string agentName)
        {
            var idParam = new SqlParameter("@Id", subCategoriesDetails.Id);
            var subCategoryIdParam = new SqlParameter("@SubCategoryID", subCategoriesDetails.SubCategoryID);
            var returnParam = new SqlParameter("@Return", (object?)subCategoriesDetails.Return ?? DBNull.Value);
            var exchangeParam = new SqlParameter("@Exchange", (object?)subCategoriesDetails.Exchange ?? DBNull.Value);
            var importedParam = new SqlParameter("@Imported", (object?)subCategoriesDetails.Imported ?? DBNull.Value);
            var organicParam = new SqlParameter("@Organic", (object?)subCategoriesDetails.Organic ?? DBNull.Value);
            var brandParam = new SqlParameter("@Brand", (object?)subCategoriesDetails.Brand ?? DBNull.Value);
            var goodForParam = new SqlParameter("@GoodFor", (object?)subCategoriesDetails.GoodFor ?? DBNull.Value);
            var shelfDaysParam = new SqlParameter("@ShelfDays", (object?)subCategoriesDetails.ShelfDays ?? DBNull.Value);
            var fssaiParam = new SqlParameter("@FSSAI", (object?)subCategoriesDetails.FSSAI ?? DBNull.Value);
            var tradeLicenseParam = new SqlParameter("@TradeLicense", (object?)subCategoriesDetails.TradeLicense ?? DBNull.Value);
            var descriptionParam = new SqlParameter("@Description", (object?)subCategoriesDetails.Description ?? DBNull.Value);
            var agentNameParam = new SqlParameter("@UpdatedBy", (object?)agentName ?? DBNull.Value);


            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateSubCategoriesDetails_bo @Id, @SubCategoryID, @Return, @Exchange, @Imported, @Organic, @Brand, @GoodFor, @ShelfDays, @FSSAI, @TradeLicense, @Description,@UpdatedBy",
                idParam, subCategoryIdParam, returnParam, exchangeParam, importedParam, organicParam,
                brandParam, goodForParam, shelfDaysParam, fssaiParam, tradeLicenseParam, descriptionParam,agentNameParam
            );
        }

         //Update sub categories details bulk
        public async Task UpdateSubCategoriesDetailsBulk(SubCategoriesDetails subCategoriesDetails)
        {
            var idParam = new SqlParameter("@Id", subCategoriesDetails.Id);
            var subCategoryIdParam = new SqlParameter("@SubCategoryID", subCategoriesDetails.SubCategoryID);
            var returnParam = new SqlParameter("@Return", (object?)subCategoriesDetails.Return ?? DBNull.Value);
            var exchangeParam = new SqlParameter("@Exchange", (object?)subCategoriesDetails.Exchange ?? DBNull.Value);
            var importedParam = new SqlParameter("@Imported", (object?)subCategoriesDetails.Imported ?? DBNull.Value);
            var organicParam = new SqlParameter("@Organic", (object?)subCategoriesDetails.Organic ?? DBNull.Value);
            var brandParam = new SqlParameter("@Brand", (object?)subCategoriesDetails.Brand ?? DBNull.Value);
            var goodForParam = new SqlParameter("@GoodFor", (object?)subCategoriesDetails.GoodFor ?? DBNull.Value);
            var shelfDaysParam = new SqlParameter("@ShelfDays", (object?)subCategoriesDetails.ShelfDays ?? DBNull.Value);
            var fssaiParam = new SqlParameter("@FSSAI", (object?)subCategoriesDetails.FSSAI ?? DBNull.Value);
            var tradeLicenseParam = new SqlParameter("@TradeLicense", (object?)subCategoriesDetails.TradeLicense ?? DBNull.Value);
            var descriptionParam = new SqlParameter("@Description", (object?)subCategoriesDetails.Description ?? DBNull.Value);


            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateSubCategoriesDetailsBulk_bo @Id, @SubCategoryID, @Return, @Exchange, @Imported, @Organic, @Brand, @GoodFor, @ShelfDays, @FSSAI, @TradeLicense, @Description",
                idParam, subCategoryIdParam, returnParam, exchangeParam, importedParam, organicParam,
                brandParam, goodForParam, shelfDaysParam, fssaiParam, tradeLicenseParam, descriptionParam
            );
        }


        //get Users
        public async Task<List<Users>> GetUsers()
        {
            return await dbContext.users.FromSqlRaw("EXEC UsersSelect_bo").ToListAsync();
        }
        
        //get Users
        public async Task<List<OperatedPinCodes>> GetPincodes()
        {
            return await dbContext.operatedPinCodes.FromSqlRaw("EXEC GetPincodes_bo").ToListAsync();
        }

          //get Users bulk
        public async Task<List<OperatedPinCodes>> GetPincodesBulk()
        {
            return await dbContext.operatedPinCodes.FromSqlRaw("EXEC GetPincodesBulk_bo").ToListAsync();
        }

        // Add Pincodes
        public async Task AddPincodes(OperatedPinCodes operatedPinCodes)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                @"EXEC InsertPincode_bo 
            @AllowedPinCodes,
            @UpdatedBy,
            @isActive",

                new SqlParameter("@AllowedPinCodes", operatedPinCodes.AllowedPinCodes),
                new SqlParameter("@UpdatedBy", operatedPinCodes.UpdatedBy),
                new SqlParameter("@isActive", operatedPinCodes.isActive)
            );
        }

        //Add Pincodes
        public async Task AddPincodesBulk(OperatedPinCodes operatedPinCodes)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertPincodeBulk_bo @p0, @p1",
                operatedPinCodes.AllowedPinCodes,
                operatedPinCodes.isActive
            );
        }

        public async Task<long> AddBooking(Booking booking)
        {
            try
            {
                var result = await dbContext.Set<BookingResult>()
                    .FromSqlRaw(@"
                EXEC AddBooking_bo 
                    @UserID = {0}, @Email = {1}, @PhoneNumber = {2}, @ItemAmount = {3},
                    @HandlingFee = {4}, @DeliveryFee = {5}, @CGST = {6}, @SGST = {7},
                    @CouponID = {8}, @CouponCode = {9}, @Discount = {10}, @TotalAmount = {11},
                    @PaymentTransID = {12}, @DeliveryTime = {13}, @SelectedAddress = {14},
                    @DeliveryStatus = {15}, @OrderPlacedAt = {16}, @AssignedPartnerId = {17},
                    @AssignedTime = {18}, @DeliveredTime = {19}, @isVisible = {20},@Source={21}",
                        booking.UserID,
                        booking.Email,
                        booking.PhoneNumber,
                        booking.ItemAmount,
                        booking.HandlingFee,
                        booking.DeliveryFee,
                        booking.CGST,
                        booking.SGST,
                        booking.CouponID,
                        booking.CouponCode,
                        booking.Discount,
                        booking.TotalAmount,
                        booking.PaymentTransID,
                        booking.DeliveryTime,
                        booking.SelectedAddress,
                        booking.DeliveryStatus,
                        DateTime.Now.IST(),
                        booking.AssignedPartnerId,
                        booking.AssignedTime,
                        booking.DeliveredTime,
                        booking.IsVisible,
                        booking.Source
                    )
                    .ToListAsync();

                return result.FirstOrDefault()?.NewBookingID ?? 0;
            }
            catch (Exception ex)
            {
                // Log error
                throw new Exception("Error creating booking", ex);
            }
        }
        
        public async Task AddBookingProducts(List<BookingProduct> bookingProducts)
        {
            using var transaction = await dbContext.Database.BeginTransactionAsync();

            try
            {
                foreach (var product in bookingProducts)
                {
                    await dbContext.Database.ExecuteSqlRawAsync(
                        @"EXEC InsertBookingProduct_bo
                    @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8",
                        product.BookingID,
                        product.SubCategory,
                        product.ImageURL,
                        product.Units,
                        product.Quantity,
                        product.SGST,
                        product.CGST,
                        product.Price,
                        product.TotalPrice
                    );
                }

                await transaction.CommitAsync();
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Error inserting booking products", ex);
            }
        }


        // Insert Procurement
        public async Task InsertProcurement(Expenses procurement)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertExpenses @p0, @p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, @p9,@p10,@p11",
                procurement.ItemName,
                procurement.Unit,
                procurement.Quantity,
                procurement.Amount,
                procurement.VendorName ?? "", 
                procurement.PaymentType, 
                procurement.ProcuredBy,
                procurement.UpdatedBy,
                procurement.ProductType,
                procurement.ProcurementDateTime,
                DateTime.Now.IST(),
                procurement.Remarks ?? ""
            );
        }

        // Update Pincodes
        public async Task UpdatePincodes(OperatedPinCodes operatedPinCodes)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                @"EXEC UpdatePincode_bo 
            @AllowedPinCodes,
            @UpdatedBy,
            @isActive",

                new SqlParameter("@AllowedPinCodes", operatedPinCodes.AllowedPinCodes),
                new SqlParameter("@UpdatedBy", operatedPinCodes.UpdatedBy),
                new SqlParameter("@isActive", operatedPinCodes.isActive)
            );
        }

        //update Pincodes bulk
        public async Task UpdatePincodesBulk(OperatedPinCodes operatedPinCodes)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdatePincodeBulk_bo @p0, @p1",
                operatedPinCodes.AllowedPinCodes,
                operatedPinCodes.isActive
            );
        }

          //update Pincodes
        public async Task UpdateNetPrice(BookingProductNetPrice netPrices)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateBookingProductNetPrice @p0, @p1,@p2,@p3",
                netPrices.Id,
                netPrices.Price,
                netPrices.TotalPrice,
                netPrices.NetPrice
            );
        }

        //Get Aadhakilo Settings
        public AadhakiloSettings GetAadhakiloSettings()
        {
            return dbContext.aadhakiloSettings.FirstOrDefault();
        }   
        
        //Get Aadhakilo Coupons
        public async Task<List<Coupons>> GetCoupons()
        {
            return await dbContext.coupons.FromSqlRaw("EXEC GetAllCoupons_bo").ToListAsync();
        }

        //Get Aadhakilo Procurement
        public async Task<List<Expenses>> GetProcurement()
        {
            return await dbContext.procurement.FromSqlRaw("EXEC GetExpenses").ToListAsync();
        }
        
        //Get Distinct SubCategories
        public async Task<List<DistinctSubCategories>> GetDistinctItems()
        {
            return await dbContext.distinctSubCategories.FromSqlRaw("EXEC GetDistinctSubCategories").ToListAsync();
        } 
        
        //Get Distinct SubCategories
        public async Task<List<GetBookingProducts>> GetBookingProducts()
        {
            return await dbContext.getBookingProducts.FromSqlRaw("EXEC GetBookingProducts").ToListAsync();
        }


        // Add Coupons
        public async Task AddCoupons(Coupons coupons)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertCoupon_bo @CouponType,@Code, @DiscountAmount, @DiscountPercentage, @IsPercentage, @ExpiryDate, " +
                "@Email, @PhoneNumber, @ItemMinAmount, @ItemMaxAmount, @TotalMinAmount, @TotalMaxAmount,@UpdatedBy, @IsActive",
                new[]
                {
            new SqlParameter("@CouponType", coupons.CouponType ?? (object)DBNull.Value),
            new SqlParameter("@Code", coupons.Code ?? (object)DBNull.Value),
            new SqlParameter("@DiscountAmount", coupons.DiscountAmount ?? (object)DBNull.Value),
            new SqlParameter("@DiscountPercentage", coupons.DiscountPercentage ?? (object)DBNull.Value),
            new SqlParameter("@IsPercentage", coupons.IsPercentage),
            new SqlParameter("@ExpiryDate", coupons.ExpiryDate ?? (object)DBNull.Value),
            new SqlParameter("@Email", coupons.Email ?? (object)DBNull.Value),
            new SqlParameter("@PhoneNumber", coupons.PhoneNumber ?? (object)DBNull.Value),
            new SqlParameter("@ItemMinAmount", coupons.ItemMinAmount ?? (object)DBNull.Value),
            new SqlParameter("@ItemMaxAmount", coupons.ItemMaxAmount ?? (object)DBNull.Value),
            new SqlParameter("@TotalMinAmount", coupons.TotalMinAmount ?? (object)DBNull.Value),
            new SqlParameter("@TotalMaxAmount", coupons.TotalMaxAmount ?? (object)DBNull.Value),
            new SqlParameter("@UpdatedBy", coupons.UpdatedBy ?? (object)DBNull.Value),
            new SqlParameter("@IsActive", coupons.IsActive),
                });
        }

        // Update Coupons
        public async Task UpdateCoupons(Coupons coupons)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateCoupon_bo @Id, @CouponType, @Code, @DiscountAmount, @DiscountPercentage, @IsPercentage, @ExpiryDate, " +
                "@Email, @PhoneNumber, @ItemMinAmount, @ItemMaxAmount, @TotalMinAmount, @TotalMaxAmount,@UpdatedBy, @IsActive",
                new[]
                {
            new SqlParameter("@Id", coupons.Id),
            new SqlParameter("@CouponType", coupons.CouponType ?? (object)DBNull.Value),
            new SqlParameter("@Code", coupons.Code ?? (object)DBNull.Value),
            new SqlParameter("@DiscountAmount", coupons.DiscountAmount),
            new SqlParameter("@DiscountPercentage", coupons.DiscountPercentage),
            new SqlParameter("@IsPercentage", coupons.IsPercentage),
            new SqlParameter("@ExpiryDate", coupons.ExpiryDate),
            new SqlParameter("@Email", coupons.Email ?? (object)DBNull.Value),
            new SqlParameter("@PhoneNumber", coupons.PhoneNumber ?? (object)DBNull.Value),
            new SqlParameter("@ItemMinAmount", coupons.ItemMinAmount ?? (object)DBNull.Value),
            new SqlParameter("@ItemMaxAmount", coupons.ItemMaxAmount ?? (object)DBNull.Value),
            new SqlParameter("@TotalMinAmount", coupons.TotalMinAmount ?? (object)DBNull.Value),
            new SqlParameter("@TotalMaxAmount", coupons.TotalMaxAmount ?? (object)DBNull.Value),
            new SqlParameter("@UpdatedBy", coupons.UpdatedBy ?? (object)DBNull.Value),
            new SqlParameter("@IsActive", coupons.IsActive),
                });
        }

        public bool GetEmailVerifyStatus(string PhoneNumber, string Email)
        {
            var verifiedEmail = dbContext.verifiedEmail
                .FirstOrDefault(cd => cd.PhoneNumber == PhoneNumber && cd.Email == Email);

            return verifiedEmail?.isVerify ?? false;
        }

        public async Task StoreCommunicationLog(CommunicationLog communicationLog)
        {
            await dbContext.communicationLog.AddAsync(communicationLog);
            await dbContext.SaveChangesAsync(); // THIS is required to persist changes
        }

        // Get Notes by OrderID
        public async Task<List<Note>> GetNotes(long orderId)
        {
            return await dbContext.notes
                .FromSqlRaw("EXEC GetNotes_bo @OrderID = {0}", orderId)
                .ToListAsync();
        }

        // Add Coupons
        public async Task InsertNotes(Note note)
        {
            var parameters = new[]
            {
                new SqlParameter("@OrderID", note.OrderID),
                new SqlParameter("@AgentName", note.AgentName),
                new SqlParameter("@Notes", note.Notes ?? (object)DBNull.Value),
                new SqlParameter("@DateTime", DateTime.Now.IST())
            };

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertNote_bo @OrderID, @AgentName, @Notes, @DateTime", parameters);
        }

        public async Task InsertErrorLog(ErrorLog errorLog)
        {
            var parameters = new[]
           {
                new SqlParameter("@Source", errorLog.Source),
                new SqlParameter("@Message", errorLog.Message),
                new SqlParameter("@StackTrace", errorLog.StackTrace),
                new SqlParameter("@created_on", DateTime.Now.IST())
            };

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertErrorLog @Source, @Message, @StackTrace, @created_on", parameters);
        }


        public async Task<bool> GetAadhakiloPartners(string phoneNumber)
        {
            var phoneParam = new SqlParameter("@PhoneNumber", phoneNumber);

            var result = await dbContext.BoolResults
                .FromSqlRaw("EXEC CheckPartnerMobileExists_ap @PhoneNumber", phoneParam)
                .ToListAsync();

            return result.FirstOrDefault()?.Result == "true";
        }

        // Add Coupons
        public async Task UpdateOTP(LoginOTP loginOTP)
        {
            var parameters = new[]
            {
                new SqlParameter("@PhoneNumber", loginOTP.PhoneNumber),
                new SqlParameter("@OTP",loginOTP.OTP),
                new SqlParameter("@DateTime", DateTime.Now.IST())
            };

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC UpdateOTP_ap @PhoneNumber, @OTP, @DateTime", parameters);
        }

        public async Task<PartnerLogin> ValidateOTP(string PhoneNumber)
        {
            DateTime currentIST = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            DateTime thresholdTime = currentIST.AddMinutes(-5);

            PartnerLogin? partnerLogin = await dbContext.partnerLogin
        .Where(vl => vl.MobileNumber == PhoneNumber && vl.DateTime >= thresholdTime && vl.IsActive)
        .FirstOrDefaultAsync();

            // If no OTP found, return null
            return partnerLogin;
        }

        //Update Booking
        public long UpdateBooking(Booking booking)
        {
            // Find the existing booking by its ID
            var existingBooking = dbContext.booking.FirstOrDefault(b => b.id == booking.id);

            if (existingBooking == null)
            {
                // Handle the case where the booking is not found (could throw an exception or return a specific result)
                return -1; // Or handle the error as per your logic
            }

            // Update only the ReferenceID
            existingBooking.ReferenceID = booking.ReferenceID;

            // Save changes to the database
            dbContext.SaveChanges();

            // Return the updated booking ID
            return existingBooking.id;
        }

        public async Task InsertInvoices(long OrderID)
        {
            var parameters = new[]
            {
                new SqlParameter("@BookingID", OrderID)
            };

            await dbContext.Database.ExecuteSqlRawAsync(
                "EXEC InsertInvoiceIfNotExists @BookingID = @BookingID",
                parameters
            );
        }

        public async Task<Invoices?> GetInvoiceID(long bookingID)
        {
            var param = new SqlParameter("@BookingID", bookingID);

            var result = dbContext.invoices
                .FromSqlRaw("EXEC dbo.GetInvoiceByBookingId @BookingID", param)
                .AsNoTracking().AsEnumerable()
                .FirstOrDefault();

            return result;
        }

        public async Task UpdateProcurement(Expenses expenses)
        {
            await dbContext.Database.ExecuteSqlRawAsync(
                  "EXEC UpdateProcurement @id,@ItemName,@Unit,@Quantity,@Amount,@VendorName,@PaymentType,@ProcuredBy,@UpdatedBy,@ProductType,@ProcurementDateTime,@Remarks",
                    new SqlParameter("@id", expenses.id),
                    new SqlParameter("@ItemName", expenses.ItemName),
                    new SqlParameter("@Unit", expenses.Unit),
                    new SqlParameter("@Quantity", expenses.Quantity),
                    new SqlParameter("@Amount", expenses.Amount),
                    new SqlParameter("@VendorName", expenses.VendorName),
                    new SqlParameter("@PaymentType", expenses.PaymentType),
                    new SqlParameter("@ProcuredBy", expenses.ProcuredBy),
                    new SqlParameter("@UpdatedBy", expenses.UpdatedBy),
                    new SqlParameter("@ProductType", expenses.ProductType),
                    new SqlParameter("@ProcurementDateTime", expenses.ProcurementDateTime),
                    new SqlParameter("@Remarks", expenses.Remarks)
            );
        }

        public async Task UpdateOrderAmounts(UpdateOrderAmountsRequest request)
        {
            var order = await dbContext.booking
                .FirstOrDefaultAsync(x => x.id == request.OrderID);

            if (order != null)
            {
                order.ItemAmount = request.ItemAmount;
                order.HandlingFee = request.HandlingFee;
                order.DeliveryFee = request.DeliveryFee;
                order.CGST = request.CGST;
                order.SGST = request.SGST;
                order.Discount = request.Discount;
                order.PaidAmount = request.PaidAmount;
                order.TotalAmount = request.TotalAmount;

                await dbContext.SaveChangesAsync();
            }
        }

        public async Task UpdateBookingProduct(UpdateBookingProductRequest request)
        {
            var order = await dbContext.bookingProducts
                .FirstOrDefaultAsync(x => x.Id == request.id);

            var subCategory = await dbContext.subCategories
                .FirstOrDefaultAsync(x => x.SubCategory == request.SubCategory);


            if (order != null)
            {
                order.SubCategory = request.SubCategory;
                order.ImageURL = subCategory.ImageURL;
                order.Units = request.Units;
                order.Quantity = request.Quantity;
                order.CGST = request.CGST;
                order.SGST = request.SGST;
                order.Price = request.Price;
                order.TotalPrice = request.TotalPrice;

                await dbContext.SaveChangesAsync();
            }
        }
    }
}
