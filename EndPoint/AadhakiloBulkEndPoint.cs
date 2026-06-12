using AadhakiloBackOfficeAPI.Entities;
using AadhakiloBackOfficeAPI.Repositories;

namespace AadhakiloBackOfficeAPI.EndPoint
{
    public static class AadhakiloBulkEndPoint
    {
        public static RouteGroupBuilder MapAadhakiloBulkEndPoint(this IEndpointRouteBuilder routes)
        {
            var group = routes.MapGroup("/Bulk").WithParameterValidation();

            //get bulk categories
            group.MapGet("/GetCategoriesBulk", async (IAadhakiloRepository repository) =>
            {
                var categories = await repository.GetCategoriesBulk();
                return Results.Ok(categories);
            });

            //Add categories Bulk
            group.MapPost("/AddCategoriesBulk", async (IAadhakiloRepository repository, Categories categories) =>
            {
                await repository.AddCategoryBulk(categories);
                return Results.Created();
            });

            //Update categories Bulk
            group.MapPost("/UpdateCategoriesBulk", async (IAadhakiloRepository repository, Categories categories) =>
            {
                await repository.UpdateCategoryBulk(categories);
                return Results.Created();
            });


            //get sub categories bulk
            group.MapGet("/GetSubCategoriesBulk", async (IAadhakiloRepository repository) =>
            {
                var subCategories = await repository.GetSubCategoriesBulk();
                return Results.Ok(subCategories);
            });

            //add Sub categories bulk
            group.MapPost("/AddSubCategoriesBulk", async (IAadhakiloRepository repository, SubCategories subCategories) =>
            {
                await repository.AddSubCategoriesBulk(subCategories);
                return Results.Ok(subCategories);
            });

            //Update categories Bulk
            group.MapPost("/UpdateSubCategoriesBulk", async (IAadhakiloRepository repository, SubCategories subCategories) =>
            {
                await repository.UpdateSubCategoriesBulk(subCategories);
                return Results.Ok(subCategories);
            });

            //get Subcategory details Bulk
            group.MapGet("/GetSubCategoryDetailsBulk", async (IAadhakiloRepository repository) =>
            {
                var subCategoriesdetails = await repository.GetSubCategoryDetailsBulk();
                return Results.Ok(subCategoriesdetails);
            });

            //add Sub categories details Bulk
            group.MapPost("/AddSubCategoryDetailsBulk", async (IAadhakiloRepository repository, SubCategoriesDetails subCategoriesDetails) =>
            {
                await repository.AddSubCategoryDetailsBulk(subCategoriesDetails);
                return Results.Ok(subCategoriesDetails);
            });

            //Update categories bulk
            group.MapPost("/UpdateSubCategoryDetailsBulk", async (IAadhakiloRepository repository, SubCategoriesDetails subCategoriesDetails) =>
            {
                await repository.UpdateSubCategoriesDetailsBulk(subCategoriesDetails);
                return Results.Ok(subCategoriesDetails);
            });

            //get PinCodes Bulk
            group.MapGet("/GetPinCodesBulk", async (IAadhakiloRepository repository) =>
            {
                var pincodes = await repository.GetPincodesBulk();
                return Results.Ok(pincodes);
            });

            //Add PinCodes Bulk
            group.MapPost("/AddPinCodesBulk", async (IAadhakiloRepository repository, OperatedPinCodes operatedPinCodes) =>
            {
                await repository.AddPincodesBulk(operatedPinCodes);
                return Results.Ok(operatedPinCodes);
            });

            //Update Pincodes Bulk
            group.MapPost("/UpdatePinCodesBulk", async (IAadhakiloRepository repository, OperatedPinCodes operatedPinCodes) =>
            {
                await repository.UpdatePincodesBulk(operatedPinCodes);
                return Results.Ok(operatedPinCodes);
            });

            return group;
        }
    }
}