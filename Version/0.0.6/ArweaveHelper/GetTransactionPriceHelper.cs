using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SimplifiedArweaveSDK.ArweaveHelper
{
    public static class GetTransactionPriceHelper
    {
        public static async Task<string> GetTransactionPrice(
            string bytes,
            string target)
        {
            using var client = new HttpClient();

            client.BaseAddress = new Uri("https://arweave.net/");

            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue(
                    "application/json"
                )
            );

            string endpoint = string.IsNullOrEmpty(target)
                ? $"price/{bytes}"
                : $"price/{bytes}/{Uri.EscapeDataString(target)}";

            using var response = await client.GetAsync(endpoint);

            string responseBody =
                await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Arweave price request failed: " +
                    $"{(int)response.StatusCode} " +
                    $"{response.ReasonPhrase}. " +
                    $"Response: {responseBody}"
                );
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(
                responseBody,
                @"^\d+$"))
            {
                throw new FormatException(
                    $"Invalid Arweave transaction price: {responseBody}"
                );
            }

            return responseBody;
        }
    }
}
