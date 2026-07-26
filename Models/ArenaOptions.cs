namespace Arena.Models;

public sealed class ArenaOptions
{
    public ArenaOptions(string host, int port, string username, string password)
    {
        Host = host;
        Port = port;
        Username = username;
        Password = password;
    }

    /// <summary>
    /// 
    /// </summary>
    public string Host { get; init; } = null!;

    /// <summary>
    /// 
    /// </summary>
    public int Port { get; init; }

    /// <summary>
    /// 
    /// </summary>
    public string Username { get; init; } = null!;

    /// <summary>
    /// 
    /// </summary>
    public string Password { get; init; } = null!;
}