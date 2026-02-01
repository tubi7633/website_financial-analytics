using MudBlazor;
using FinancialAnalytic.Client.Services;
using FinancialAnalytic.Shared.Services;
using FinancialAnalytic.Shared.Models;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Blazored.SessionStorage;

namespace FinancialAnalytic.Web.Pages.RegistrationPages
{
    public partial class Login
    {
        [Inject]
        public required IUserService UserService { get; set; }

        [Inject]
        public ISessionStorageService  SessionStorageService { get; set; }
        private MudForm? form;
        private string email = string.Empty;
        private string password = string.Empty;
        private string? errorMessage;
        private EditContext? editContext;


        protected override async Task OnInitializedAsync()
        {
            editContext = new EditContext(new { Email = email, Password = password });
        }
      

        private async Task HandleValidSubmit()
        {
            var user = await UserService.GetUserByEmailAsync(email);

            //&& BCrypt.Net.BCrypt.Verify(password, user.Password)
            
            if (user != null && email == user.Email && password == user.Password)
            {
                await SessionStorageService.SetItemAsync("userId", user.UserId);
                NavigationManager.NavigateTo("/home");
            }
            else
            {
                errorMessage = "Invalid email or password.";
            }
            
        }
        
    }
}
