using MidnightAPI;
using Serilog;
using System.ServiceModel;

namespace Midnight.SOAP.SDK.Utilities;

/// <summary>
/// Provides a factory method to configure and create an instance of the <see cref="Service1Soap"/> client.
/// </summary>
/// <remarks>This class simplifies the creation of a <see cref="Service1Soap"/> client by pre-configuring a
/// transport-secured endpoint targeting either the Sandbox or Production Midnight environment.</remarks>
public class SoapClient
{
    private const string ProductionAddress = "https://api.vsmidnight.com/service1.asmx";
    private const string SandboxAddress = "https://apisandbox.vsmidnight.com/service1.asmx";

    /// <summary>
    /// Configures and returns an instance of the <see cref="Service1Soap"/> client targeting the specified environment.
    /// </summary>
    /// <param name="clientType">The Midnight environment to connect to. Defaults to <see cref="SoapClientType.Production"/>.</param>
    /// <remarks>This method initializes a new <see cref="Service1SoapClient"/> using a transport-secured
    /// <see cref="BasicHttpBinding"/>, with the remote address matching the specified environment. The returned
    /// client is intended to be configured once at application startup and reused for the lifetime of the app.</remarks>
    /// <returns>An instance of <see cref="Service1Soap"/> configured for the specified environment.</returns>
    public static Service1Soap Configure(SoapClientType clientType = SoapClientType.Production)
    {
        var remoteAddress = GetAddressForClientType(clientType);

        Log.Information("Configuring Midnight SOAP client for {ClientType} environment at {Address}",
            clientType, remoteAddress);

        return CreateSoapClient(remoteAddress);
    }

    /// <summary>
    /// Maps a <see cref="SoapClientType"/> to its corresponding SOAP endpoint address.
    /// </summary>
    private static string GetAddressForClientType(SoapClientType clientType) => clientType switch
    {
        SoapClientType.Production => ProductionAddress,
        SoapClientType.Sandbox => SandboxAddress,
        _ => throw new ArgumentOutOfRangeException(nameof(clientType), clientType, "Unsupported Midnight client type.")
    };

    /// <summary>
    /// Creates a <see cref="Service1SoapClient"/> using a transport-secured <see cref="BasicHttpBinding"/>
    /// bound to the specified remote address.
    /// </summary>
    /// <param name="remoteAddress">The HTTPS address of the SOAP endpoint.</param>
    /// <returns>A configured <see cref="Service1SoapClient"/> instance.</returns>
    private static Service1SoapClient CreateSoapClient(string remoteAddress)
    {
        var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport)
        {
            MaxReceivedMessageSize = int.MaxValue,
            MaxBufferSize = int.MaxValue,
            ReaderQuotas =
            {
                MaxArrayLength = int.MaxValue,
                MaxStringContentLength = int.MaxValue,
                MaxBytesPerRead = int.MaxValue,
                MaxDepth = 64,
                MaxNameTableCharCount = int.MaxValue
            }
        };

        var endpointAddress = new EndpointAddress(remoteAddress);
        Service1SoapClient client = new Service1SoapClient(binding, endpointAddress);
        return client;
    }

    public enum SoapClientType
    {
        Sandbox,
        Production
    }
}
