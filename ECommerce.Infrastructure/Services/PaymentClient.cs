using System.Net.Http.Json;
using ECommerce.Application.Common.DTOs;
using ECommerce.Application.Common.Interfaces;

namespace ECommerce.Infrastructure.Services;

public class PaymentClient : IPaymentClient
{
    private readonly HttpClient _httpClient;

    public PaymentClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ProcessPaymentResponse> ProcessPaymentAsync(
        ProcessPaymentRequest request, 
        CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "/api/payments/process", 
            request, 
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<ProcessPaymentResponse>(
            cancellationToken: cancellationToken);

        if (result is null)
            throw new HttpRequestException("PaymentService devolvió una respuesta vacía.");

        return result;
    }
}