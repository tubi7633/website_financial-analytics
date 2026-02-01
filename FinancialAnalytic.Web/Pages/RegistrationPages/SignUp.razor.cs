using Blazored.SessionStorage;
using FinancialAnalytic.Client.Services;
using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinancialAnalytic.Web.Pages.RegistrationPages
{
    public partial class SignUp : ComponentBase
    {
        [Inject]
        public required IUserService UserService { get; set; }
        
        [Inject] public ISessionStorageService SessionStorageService { get; set; }

        private MudForm? form;
        private string? errorMessage;
        private User newUser = new()
        {
            UserId = 0,
            Name = "",
            Email = "",
            Password = ""
        };
        //private string password = string.Empty;

        private async Task HandleValidSubmit()
        {
            //newUser.Password = BCrypt.Net.BCrypt.HashPassword(password);

            try
            {
                List<User> users = await UserService.GetAllUsersAsync();
                for(int i=0; i<users.Count; i++)
                {
                    if(users[i].Email == newUser.Email)
                    {
                        errorMessage = "Email is already used";
                        return;
                    }
                }
                var createdUser = await UserService.AddUserAsync(newUser);
                if (createdUser != null && createdUser.UserId > 0)
                {
                    await SessionStorageService.SetItemAsync("userId", createdUser.UserId);
                    //NavigationManager.NavigateTo($"/kyc/identity/{createdUser.UserId}");
                    NavigationManager.NavigateTo($"/kyc/cardinfo/{createdUser.UserId}");
                }
                else
                {
                    errorMessage = "Signup failed. Please try again.";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            
        }
    }
}
