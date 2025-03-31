using ITDesk;
namespace ITDeskTest

{
    /// <summary>
    /// A file loader that only loads the json files from the test directory.
    /// </summary>
    public class TestFileLoader : FileLoader
    {
        internal static readonly string UsersLocation = $"{FileLoader.PARENT_FILENAME}/assets/data/testing/users.json";
        internal static readonly string EventLocation = $"{FileLoader.PARENT_FILENAME}/assets/data/testing/events.json";
        internal static readonly string ResourcesLocation = $"{FileLoader.PARENT_FILENAME}/assets/data/testing/resources.json";
    }
}