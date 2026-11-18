using CinemaGoEF.UI.Connection;
using Microsoft.Extensions.DependencyInjection;

namespace CinemaGoEF.UI;

internal class Program
{
    static async Task Main(string[] args)
    {
        App app = new App();

        await app.Run();
    }
}