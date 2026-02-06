
using To_Do_List.Application;
using To_Do_List.Application.UseCases.Task.Delete;
using To_Do_List.Application.UseCases.Task.GetAll;
using To_Do_List.Application.UseCases.Task.GetById;
using To_Do_List.Application.UseCases.Task.Register;
using To_Do_List.Application.UseCases.Task.Update;

namespace To_Do_List.API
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

            builder.Services.AddSingleton<TaskMemoryStore>();
            builder.Services.AddSingleton<RegisterTaskUseCase>();
            builder.Services.AddSingleton<UpdateTaskUseCase>();
            builder.Services.AddSingleton<GetAllTasksUseCase>();
            builder.Services.AddSingleton<GetTaskByIdUseCase>();
            builder.Services.AddSingleton<DeleteTaskByIdUseCase>();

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
