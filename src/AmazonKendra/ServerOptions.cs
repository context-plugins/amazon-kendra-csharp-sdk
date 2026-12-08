using AmazonKendra.Servers;

namespace AmazonKendra;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
}
