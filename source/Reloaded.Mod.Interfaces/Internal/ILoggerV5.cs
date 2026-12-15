using System.Text;

namespace Reloaded.Mod.Interfaces.Internal;

public interface ILoggerV5 : ILoggerV4
{
    /// <summary>
    /// The encoding used for the loader's console output. Defaults to UTF-8.
    /// </summary>
    /// <remarks>
    ///     Safe to set at any time, even if the console is disabled or not yet created.
    ///     The value is applied once the console is ready.
    ///     This sets the code page of the whole process' console.
    /// </remarks>
    Encoding OutputEncoding
    {
        get => throw new NotImplementedException();
        set => throw new NotImplementedException();
    }
}
