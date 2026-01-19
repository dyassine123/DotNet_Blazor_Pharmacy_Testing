using System.Text.Json;
using System.Text.RegularExpressions;

namespace FrontEnd.Helpers
{
    public static class ErrorParserHelper
    {
        public static void ParseError(string responseBody, List<string> validationErrors, Dictionary<string, List<string>> fieldErrors, Action<string> setApiError)
        {
            if (string.IsNullOrWhiteSpace(responseBody))
            {
                setApiError("An unknown error occurred (empty response).");
                return;
            }

            try
            {
                using var doc = JsonDocument.Parse(responseBody);
                var root = doc.RootElement;

                if (root.TryGetProperty("errors", out var errors))
                {
                    ParseErrorsProperty(errors, validationErrors, fieldErrors);
                }
                else if (TryGetSimpleMessage(root, "message", out var msg) || TryGetSimpleMessage(root, "error", out msg))
                {
                    setApiError(msg);
                }
                else
                {
                    setApiError(CleanErrorMessage(responseBody));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[PARSE ERROR] Failed to parse error response: {ex.Message}");
                setApiError(CleanErrorMessage(responseBody));
            }
        }

        private static void ParseErrorsProperty(JsonElement errors, List<string> validationErrors, Dictionary<string, List<string>> fieldErrors)
        {
            switch (errors.ValueKind)
            {
                case JsonValueKind.Object:
                    ParseObjectErrors(errors, validationErrors, fieldErrors);
                    break;

                case JsonValueKind.Array:
                    ParseArrayErrors(errors, validationErrors);
                    break;
            }
        }

        private static void ParseObjectErrors(JsonElement errors, List<string> validationErrors, Dictionary<string, List<string>> fieldErrors)
        {
            foreach (var prop in errors.EnumerateObject())
            {
                var fieldName = prop.Name;
                var errorList = new List<string>();

                if (prop.Value.ValueKind == JsonValueKind.Array)
                {
                    AddArrayErrors(prop.Value, errorList, validationErrors, fieldName);
                }
                else
                {
                    AddError(prop.Value.GetString(), errorList, validationErrors, fieldName);
                }

                if (errorList.Any())
                {
                    fieldErrors[fieldName] = errorList;
                }
            }
        }

        private static void AddArrayErrors(JsonElement arrayElement, List<string> errorList, List<string> validationErrors, string fieldName)
        {
            foreach (var item in arrayElement.EnumerateArray())
            {
                AddError(item.GetString(), errorList, validationErrors, fieldName);
            }
        }

        private static void ParseArrayErrors(JsonElement errors, List<string> validationErrors)
        {
            foreach (var error in errors.EnumerateArray())
            {
                var errorText = error.GetString();
                if (!string.IsNullOrEmpty(errorText))
                {
                    validationErrors.Add(errorText);
                }
            }
        }

        private static void AddError(string? errorText, List<string> errorList, List<string> validationErrors, string fieldName)
        {
            if (!string.IsNullOrEmpty(errorText))
            {
                errorList.Add(errorText);
                validationErrors.Add($"{fieldName}: {errorText}");
            }
        }

        private static bool TryGetSimpleMessage(JsonElement root, string propertyName, out string message)
        {
            message = string.Empty;
            if (root.TryGetProperty(propertyName, out var prop))
            {
                var val = prop.GetString();
                if (!string.IsNullOrEmpty(val))
                {
                    message = val;
                    return true;
                }
            }
            return false;
        }

        public static string CleanErrorMessage(string error)
        {
            if (string.IsNullOrWhiteSpace(error)) return "Unknown error";

            if (error.Contains("<") && error.Contains(">"))
            {
                error = Regex.Replace(error, "<.*?>", string.Empty);
            }

            error = error.Trim();
            return error.Length > 500 ? error.Substring(0, 500) + "..." : error;
        }
    }
}
