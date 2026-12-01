using AutoMapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.OpenApi;
using MockMe.API.Services;
using MockMe.API.Settings;
using MockMe.Repository;
using System;

namespace MockMe.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddMemoryCache();
            services.AddControllers();
            services.AddCors(options =>
            {
                options.AddPolicy("CorsPolicy", builder =>
                {
                    builder.WithOrigins(Configuration["CorsUrl"]?.Split(';') ?? [])
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });

            // Auto Mapper Configurations
            services.AddAutoMapper(cfg => {
                cfg.LicenseKey = Configuration["AutoMapperLicenseKey"];
            }, typeof(AutoMapperProfile).Assembly);
            var config = new MapperConfiguration(cfg => {
                cfg.AddProfile<AutoMapperProfile>();
            }, NullLoggerFactory.Instance);
            IMapper mapper = config.CreateMapper();


            // Configure BupaSettings and register BookOwnerService
            var bupaSettings = Configuration.GetSection("BupaSettings");
            services.Configure<BupaSettings>(bupaSettings);
            services.AddScoped<IBookOwnerService, BookOwnerService>();
            services
                .AddHttpClient("BupaClient", client =>
                {
                    client.BaseAddress = new Uri(bupaSettings["BaseUrl"]!);
                })
                .SetHandlerLifetime(TimeSpan.FromMinutes(5)); // Set lifetime to five minutes

            services.AddScoped<IBookOwnerService, BookOwnerService>();
            services.AddScoped<ITradeService, TradeService>();
            services.AddScoped<ICountryService, TradeService>();
            services.AddScoped<IAssetService, TradeService>();
            services.AddSingleton<ITradeRepository, TradeRepository>();

            services.AddSwaggerGen(c => {
                c.SwaggerDoc("bookowners", new OpenApiInfo { Title = "Book Owners API" });
                c.SwaggerDoc("trade", new OpenApiInfo { Title = "Trade API" });
                c.SwaggerDoc("file", new OpenApiInfo { Title = "File Upload API" });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.DocumentTitle = "MockMe API";
                c.RoutePrefix = string.Empty;
                c.SwaggerEndpoint("/swagger/bookowners/swagger.json", "Book Owners API");
                c.SwaggerEndpoint("/swagger/trade/swagger.json", "Trade API");
                c.SwaggerEndpoint("/swagger/file/swagger.json", "File Upload API");
            });

            app.UseRouting();
            app.UseCors("CorsPolicy");
            app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        }
    }
}
