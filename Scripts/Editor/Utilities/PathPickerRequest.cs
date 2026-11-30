using PostEnot.Toolkits;

namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Параметры выбора пути для <see cref="IPathPicker"/>.
    /// </summary>
    public readonly struct PathPickerRequest
    {
        public PathPickerRequest(
            PathScope scope,
            PathKind kind,
            string currentPath,
            string extension,
            string defaultFileName,
            string title)
        {
            Scope = scope;
            Kind = kind;
            CurrentPath = currentPath;
            Extension = extension;
            DefaultFileName = defaultFileName;
            Title = title;
        }

        public PathScope Scope { get; }
        public PathKind Kind { get; }
        public string CurrentPath { get; }
        public string Extension { get; }
        public string DefaultFileName { get; }
        public string Title { get; }
    }
}
