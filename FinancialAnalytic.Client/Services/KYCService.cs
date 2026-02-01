using FinancialAnalytic.Shared.Models;
using FinancialAnalytic.Shared.Services;
using FinancialAnalytic.Shared.ViewModels;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace FinancialAnalytic.Client.Services
{
    public class KYCService : IKYCService
    {
        private readonly HttpClient _http;

        public KYCService(HttpClient http)
        {
            _http = http;
            _http.BaseAddress = new Uri("https://localhost:7082/");
        }

        public async Task AddCardAsync(Card card)
        {
            var response = await _http.PostAsJsonAsync("KYC/AddCardAsync", card);
        }

        public async Task AddAccountAsync(Account account) =>
            await _http.PostAsJsonAsync("KYC/AddAccountAsync", account);

        /*
        public async Task SubmitIdentityAsync(IdentityVerificationViewModel model)
        {
            var content = new MultipartFormDataContent();

            var idStream = model.UploadedID.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024); // max 10 MB
            content.Add(new StreamContent(idStream), "idFile", model.UploadedID.Name);

            var selfieStream = model.Selfie.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            content.Add(new StreamContent(selfieStream), "selfieFile", model.Selfie.Name);

            var response = await _http.PostAsync($"KYC/SubmitIdentity/{model.UserId}", content);

            response.EnsureSuccessStatusCode();
        }
        */
            //await _http.PostAsync($"KYC/SubmitIdentity/{userId}", idFile, selfieFile);
    }

}
