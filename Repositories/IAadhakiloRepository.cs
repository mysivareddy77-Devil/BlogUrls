using AadhakiloBackOfficeAPI.Entities;

namespace AadhakiloBackOfficeAPI.Repositories
{
    public interface IAadhakiloRepository
    {
        //Get Credentials
        Task<Credentials> GetCredentials();
        //Get Orders with Date range
        Task<List<GetOrders>> GetOrdersAsync(GetOrdersDateRangeReq request);

        //aadhakilo Partner get orders
        Task<List<BookingDTO>> GetOrdersPlaced();

        //Get Orders Details with Order ID
        GetOrdersDetails GetOrderDetailsByIdAsync(long OrderID);

        //GetCommunicationLogs with Order ID
        CommunicationLog GetCommunicationLog(long OrderID);

        //Update order delivery status
        Task UpdateDeliveryStatus(UpdateDeliveryStatusReq request);
        Task UpdateDeliveryStatusPartner(UpdateDeliveryStatusPartnerReq request);

        //get order products with order id
        Task<List<OrderProducts>> GetOrderProductsByOrderIdAsync(long OrderID);

        //Get Demand
        Task<List<DailyDemand>> GetDemandAsync();

        //Get All categories
        Task<List<Categories>> GetCategories();
        
        //Get All categories Bulk
        Task<List<Categories>> GetCategoriesBulk();

        //Add category
        Task AddCategory(Categories category,string agentName); 
        
        //Add category bulk
        Task AddCategoryBulk(Categories category);

        //Update category
        Task UpdateCategory(Categories category,string agentName); 
        
        //Update category bulk
        Task UpdateCategoryBulk(Categories category);

        //get sub categories
        Task<List<SubCategories>> GetSubCategories(); 
        
        //get sub categories bulk
        Task<List<SubCategories>> GetSubCategoriesBulk(); 
        
        //add sub categories
        Task AddSubCategories(SubCategories subCategories,string agentName);
       
        //add sub categories bulk
        Task AddSubCategoriesBulk(SubCategories subCategories);
        
        //Update sub categories
        Task UpdateSubCategories(SubCategories subCategories,string agentName);
        
        //Update sub categories bulk
        Task UpdateSubCategoriesBulk(SubCategories subCategories);

        // Get all Blog URLs
Task<List<BlogUrls>> GetBlogUrls();

// Get Blog URL by Id (for edit page)
Task<BlogUrls?> GetBlogUrlById(long id);

// Get Blogs by SubCategory (for category/product page)
Task<List<BlogUrls>> GetBlogsBySubCategory(int subCategoryId);

// Add Blog URL
Task AddBlogUrl(BlogUrls blogUrls, string agentName);

// Update Blog URL
Task UpdateBlogUrl(BlogUrls blogUrls, string agentName);



        //Get Sub Categories Details
        Task<List<SubCategoriesDetails>> GetSubCategoryDetails();  
        
        //Get Sub Categories Details bulk
        Task<List<SubCategoriesDetails>> GetSubCategoryDetailsBulk();

        //add sub categories
        Task AddSubCategoryDetails(SubCategoriesDetails subCategoriesDetails, string agentName);
         
        //add sub categories bulk
        Task AddSubCategoryDetailsBulk(SubCategoriesDetails subCategoriesDetails);

        //Update sub categories
        Task UpdateSubCategoriesDetails(SubCategoriesDetails subCategoriesDetails, string agentName);
        
        //Update sub categories bulk
        Task UpdateSubCategoriesDetailsBulk(SubCategoriesDetails subCategoriesDetails);

        //Get Users
        Task<List<Users>> GetUsers();

        //Operated Pincodes get
        Task<List<OperatedPinCodes>> GetPincodes();
        
        //Operated Pincodes get bulk
        Task<List<OperatedPinCodes>> GetPincodesBulk();
        
        //Operated Pincodes Add
        Task AddPincodes(OperatedPinCodes operatedPinCodes);  

        //Operated Pincodes Add Bulk
        Task AddPincodesBulk(OperatedPinCodes operatedPinCodes);

        //Update Pincodes
        Task UpdatePincodes(OperatedPinCodes operatedPinCodes);
       
        //Update Pincodes bulk
        Task UpdatePincodesBulk(OperatedPinCodes operatedPinCodes);

        //Get Aadhakilo Settings
        AadhakiloSettings GetAadhakiloSettings();

        //Get Coupons
        Task<List<Coupons>> GetCoupons();

        //Add Coupons
        Task AddCoupons(Coupons coupons);
        
        //Update Coupons
        Task UpdateCoupons(Coupons coupons);

        bool GetEmailVerifyStatus(string PhoneNumber,string Email);

        Task StoreCommunicationLog(CommunicationLog communicationLog);

        Task<List<Note>> GetNotes(long OrderID);

        Task InsertNotes(Note note);

        Task<bool> GetAadhakiloPartners(string PhoneNumber);

        Task UpdateOTP(LoginOTP loginOTP);

        Task<PartnerLogin> ValidateOTP(string phoneNumber);

        Task<List<WhatsappInboxMessage>> GetWhatsappInboxMessage();
        Task InsertErrorLog(ErrorLog errorLog);
        Task InsertProcurement(Expenses procurement);

        Task<List<Expenses>> GetProcurement();
        Task<List<DistinctSubCategories>> GetDistinctItems();
        Task<long> AddBooking(Booking booking);
        Task AddBookingProducts(List<BookingProduct> bookingProducts);
        Task UpdateNetPrice(BookingProductNetPrice netPrices);
        Task<List<GetBookingProducts>> GetBookingProducts();
        Task<List<PartnerDeliverySummary>> GetPartnerDeliverySummary(PartnerDeliverySummaryRequest request);
        //Add booking in the Booking Table
        long UpdateBooking(Booking booking);
        Task InsertInvoices(long OrderID);
        Task<Invoices> GetInvoiceID(long OrderID);

        Task UpdateProcurement(Expenses expenses);
        Task UpdateOrderAmounts(UpdateOrderAmountsRequest request);
        Task UpdateBookingProduct(UpdateBookingProductRequest request);
    }
}
