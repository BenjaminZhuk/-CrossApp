
using Core;
using Core.Abstractions;
using Core.Storage;

namespace Cli;

public static class StoreFactory
{
    public static ILibraryStore Create(string[] args)
    {
        bool useFile = args.Contains("--file");

        string dataPath = Path.Combine(
            AppContext.BaseDirectory,
            "data",
            "catalog.json");

        ILibraryStore store = useFile
            ? new FileLibraryStore(dataPath)
            : new InMemoryLibraryStore(SampleData.Books());

        return store;
    }
}
