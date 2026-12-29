namespace CVSite.Web.Models;

// Web: HomeController gives the error view an HTTP status and tracking ID. The user gets a clear
// message and the developer can find the request in the log.
// Web: felvyn får HTTP-status och ett spårnings-ID från HomeController. Det gör att användaren kan få ett begripligt meddelande och utvecklaren kan söka efter begäran i loggen.
public class ErrorViewModel
{
    public int StatusCode { get; set; } = StatusCodes.Status500InternalServerError;
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
