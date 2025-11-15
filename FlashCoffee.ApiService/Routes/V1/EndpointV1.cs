//namespace FlashCoffee.ApiService.Endpoints.V1
//{
//    public static class EndpointV1
//    {
//        public static void MapEndpointsV1(this WebApplication app)
//        {
//            var apiVersionSet = app.NewApiVersionSet()
//                .HasApiVersion(new ApiVersion(1))
//                .ReportApiVersions()
//                .Build();

//            var group = app
//                .MapGroup("api/v{version:apiVersion}")
//                .WithApiVersionSet(apiVersionSet)
//                .RequireAuthorization();

//            group.Map
//        }
//    }
//}
