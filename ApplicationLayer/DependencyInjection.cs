using System;
using System.Collections.Generic;
using System.Text;
using ApplicationLayer.Interfaces;
using ApplicationLayer.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IPublisherService, PublisherService>();
            services.AddScoped<IWilayaService, WilayaService>();
            services.AddScoped<ICommuneService, CommuneService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IDeliveryFeeService, DeliveryFeeService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<ICustomerAddressService, CustomerAddressService>();
            return services;
        }
    }
}
