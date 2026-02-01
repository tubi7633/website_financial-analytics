using Blazored.SessionStorage;
using FinancialAnalytic.Client.Services;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddScoped<IUserService,UserService>();
builder.Services.AddScoped<IIncomeService,IncomeService>();
builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<ISavingService, SavingService>();
builder.Services.AddScoped<IInvestmentService, InvestmentService>();
builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddScoped<IGoalService, GoalService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();
builder.Services.AddScoped<IKYCService, KYCService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<CurrencyService>();
builder.Services.AddScoped<IAdviceEngineService, AdviceEngineService>();
builder.Services.AddScoped<IUserProfileService, UserProfileService>();
//builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://api.exchangerate.host/") });
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddHttpClient();



builder.Services.AddMudServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
