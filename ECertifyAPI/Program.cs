using ECertifyAPI.Application;
using ECertifyAPI.Application.DTOValidations;
using ECertifyAPI.Application.Interfaces.CoursesQuestionsChoices;
using ECertifyAPI.Application.Services;
using ECertifyAPI.Validation;
using ECertifyAPI.Infrastructure;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ECertifyAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Service Confiruration
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<ECertifyContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DbContext"),
                    providerOptions => providerOptions.EnableRetryOnFailure()); // helpful in first time db connection
            });

            // Add FluentValidation
            builder.Services.AddValidatorsFromAssemblyContaining<CreateCourseValidator>();
            builder.Services.AddControllers(options => {
                options.Filters.Add<ValidationFilter>(); // Add the validation filter globally
            }).ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = true; // Disable automatic validation
            });

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddOpenApi();
            builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));
            builder.Services.AddScoped<ValidationHelper>();
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<IQuestionService, QuestionService>();
            builder.Services.AddScoped<IChoiceService, ChoiceService>();
            builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
            builder.Services.AddScoped<IChoiceRepository, ChoiceRepository>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });

            #endregion Service Confiruration End

            #region Configurating Middleware
            var app = builder.Build();

            app.UseCors("AllowAll"); // Apply the CORS policy
            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
                app.MapOpenApi();
                app.UseSwaggerUi(options =>
                {
                    options.DocumentPath = "/openapi/v1.json"; // for https://localhost:7251/swagger purposes since after asp.net core 9 they removed it
                });
            //}

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
            #endregion Configurating Middleware End
        }
    }
}
