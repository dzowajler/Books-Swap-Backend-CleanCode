

using Books_Swap.Application.CQRS.Handlers.QueryHandlers.BooksQueryHandlers;
using Books_Swap.Application.CQRS.Handlers.QueryHandlers.BooksQueryHandlers.Interfaces;
using Books_Swap.Application.Interfaces;
using Books_Swap.Application.Specification;
using Books_Swap.Application.UseCases.BookServices;
using Books_Swap.Application.UseCases.UserServices;
using Books_Swap.Infrastructure.Persistence.DbContexts;
using Books_Swap.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<BooksSwapDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BooksSwapContext")));

builder.Services.AddTransient<IUserRepository, UsersRepository>();
builder.Services.AddTransient<IAuthService, AuthService>();
builder.Services.AddTransient<IBooksRepository, BooksRepository>();
builder.Services.AddTransient<IBooksSearchService, BooksSearchService>();
builder.Services.AddTransient<IBookQueryExtractor, BookQueryExtractor>();
builder.Services.AddTransient<IBooksSearchCommandHandler, BooksSearchCommandHandler>();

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
