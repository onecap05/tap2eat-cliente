using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Tap2Eat.RazorClient.Models.Auth;

namespace Tap2Eat.RazorClient.Services;

public class AuthApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;

    public AuthApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        NormalizeRegisterRequest(request);
        return PostAsync<RegisterRequest, RegisterResponse>("register", request, cancellationToken);
    }

    public Task<VerifyEmailResponse> VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default)
    {
        request.Code = request.Code.Trim();
        return PostAsync<VerifyEmailRequest, VerifyEmailResponse>("verify-email", request, cancellationToken);
    }

    public Task<ResendVerificationCodeResponse> ResendVerificationCodeAsync(
        ResendVerificationCodeRequest request,
        CancellationToken cancellationToken = default)
    {
        request.Email = request.Email.Trim();
        return PostAsync<ResendVerificationCodeRequest, ResendVerificationCodeResponse>(
            "resend-verification-code",
            request,
            cancellationToken);
    }

    public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        request.Email = request.Email.Trim();
        return PostAsync<LoginRequest, LoginResponse>("login", request, cancellationToken);
    }

    public Task<ForgotPasswordResponse> ForgotPasswordAsync(
        ForgotPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        request.Email = request.Email.Trim();
        return PostAsync<ForgotPasswordRequest, ForgotPasswordResponse>("forgot-password", request, cancellationToken);
    }

    public Task<ResetPasswordResponse> ResetPasswordAsync(
        ResetPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        request.Email = request.Email.Trim();
        request.Code = request.Code.Trim();
        return PostAsync<ResetPasswordRequest, ResetPasswordResponse>("reset-password", request, cancellationToken);
    }

    public async Task<MeResponse> GetCurrentAccountAsync(
        string accessToken,
        string tokenType = "Bearer",
        CancellationToken cancellationToken = default)
    {
        using var request = CreateAuthorizedRequest(HttpMethod.Get, "me", accessToken, tokenType);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        return await ReadResponseAsync<MeResponse>(response, cancellationToken);
    }

    public async Task<MeResponse> UpdateCurrentProfileAsync(
        UpdateProfileRequest profile,
        string accessToken,
        string tokenType = "Bearer",
        CancellationToken cancellationToken = default)
    {
        NormalizeProfileRequest(profile);

        using var request = CreateAuthorizedRequest(HttpMethod.Patch, "me", accessToken, tokenType);
        request.Content = JsonContent.Create(profile, options: JsonOptions);

        using var response = await _httpClient.SendAsync(request, cancellationToken);

        return await ReadResponseAsync<MeResponse>(response, cancellationToken);
    }

    private async Task<TResponse> PostAsync<TRequest, TResponse>(
        string path,
        TRequest payload,
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(path, payload, JsonOptions, cancellationToken);

        return await ReadResponseAsync<TResponse>(response, cancellationToken);
    }

    private static HttpRequestMessage CreateAuthorizedRequest(
        HttpMethod method,
        string path,
        string accessToken,
        string tokenType)
    {
        var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue(
            string.IsNullOrWhiteSpace(tokenType) ? "Bearer" : tokenType,
            accessToken);

        return request;
    }

    private static async Task<TResponse> ReadResponseAsync<TResponse>(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);

            if (result is null)
            {
                throw new AuthApiException(response.StatusCode, "El backend no devolvio una respuesta valida.");
            }

            return result;
        }

        var message = await ReadErrorMessageAsync(response, cancellationToken);
        throw new AuthApiException(response.StatusCode, message);
    }

    private static async Task<string> ReadErrorMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var fallback = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => "La solicitud no es valida.",
            HttpStatusCode.Unauthorized => "No tienes una sesion valida.",
            HttpStatusCode.Forbidden => "No tienes permisos para realizar esta accion.",
            HttpStatusCode.NotFound => "No se encontro el recurso solicitado.",
            HttpStatusCode.Conflict => "La solicitud entra en conflicto con el estado actual.",
            _ => "No se pudo completar la solicitud."
        };

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (string.IsNullOrWhiteSpace(content))
        {
            return fallback;
        }

        try
        {
            using var document = JsonDocument.Parse(content);
            var root = document.RootElement;

            foreach (var propertyName in new[] { "message", "error", "detail", "title" })
            {
                if (root.TryGetProperty(propertyName, out var property)
                    && property.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(property.GetString()))
                {
                    return property.GetString()!;
                }
            }
        }
        catch (JsonException)
        {
            return content;
        }

        return fallback;
    }

    private static void NormalizeRegisterRequest(RegisterRequest request)
    {
        request.Email = request.Email.Trim();
        request.FirstName = request.FirstName.Trim();
        request.LastName = request.LastName.Trim();
        request.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
    }

    private static void NormalizeProfileRequest(UpdateProfileRequest request)
    {
        request.FirstName = request.FirstName.Trim();
        request.LastName = request.LastName.Trim();
        request.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
    }
}

public class AuthApiException : Exception
{
    public AuthApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }
}
