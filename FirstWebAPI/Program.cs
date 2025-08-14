
namespace FirstWebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
           //register service using DI(Dependency Injection)
           //step 3
            builder.Services.AddTransient<IGreetingService,GreetingService>(); //registration
            builder.Services.AddScoped<SendEmail>();
            builder.Services.AddScoped<WhatsAppMessage>();
            builder.Services.AddScoped<TelegramMessage>();
            builder.Services.AddScoped<SendSms>();



            //   builder.Services.AddScoped<IMessageService, WhatsAppMessage>();
            builder.Services.AddScoped<IMessageService, SendEmail>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
