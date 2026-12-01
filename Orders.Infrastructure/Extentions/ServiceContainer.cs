using Microsoft.Extensions.DependencyInjection;
using Orders.Infrastructure.Services.Auth;
using Orders.Infrastructure.Services.Categories;
using Orders.Infrastructure.Services.Restaurants;
using Orders.Infrastructure.Services.Users;
using Orders.Infrastructure.Services.HttpRequests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Orders.Infrastructure.Extentions
{
    public static class ServiceContainer
    {
        public static IServiceCollection RegisterService(this IServiceCollection services)
        {
            services.AddTransient<ICategoryService, CategoryService>();
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<IRestaurantService, RestaurantService>();
            services.AddTransient<IHttpRequestService, HttpRequestService>();
            return services;
        }
    }
}
