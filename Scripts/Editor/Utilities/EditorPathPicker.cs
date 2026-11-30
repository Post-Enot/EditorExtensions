using PostEnot.Toolkits;
using UnityEditor;

namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Реализация <see cref="IPathPicker"/> через диалоги <see cref="EditorUtility"/>.
    /// </summary>
    internal sealed class EditorPathPicker : IPathPicker
    {
        public string Pick(PathPickerRequest request)
        {
            string title = string.IsNullOrWhiteSpace(request.Title) ? "Choose path" : request.Title;
            string extension = (request.Extension ?? string.Empty).TrimStart('.');
            string defaultName = PathUtility.GetDefaultFileName(
                request.CurrentPath,
                request.DefaultFileName,
                request.Kind,
                extension);
            string directory = PathUtility.GetInitialDirectory(request.CurrentPath, request.Scope, request.Kind);

            if (request.Kind == PathKind.Folder)
            {
                string folder = EditorUtility.SaveFolderPanel(title, directory, defaultName);
                if (string.IsNullOrEmpty(folder))
                {
                    return string.Empty;
                }

                string normalized = PathUtility.Normalize(folder, request.Scope, PathKind.Folder);
                if ((request.Scope == PathScope.InsideProject) && !PathUtility.IsInsideProject(normalized))
                {
                    EditorUtility.DisplayDialog(
                        "Folder outside the project",
                        "Select a folder inside the project.",
                        "OK");
                    return string.Empty;
                }

                if ((request.Scope == PathScope.OutsideProject) && PathUtility.IsInsideProject(normalized))
                {
                    EditorUtility.DisplayDialog(
                        "Folder inside the project",
                        "Select a folder outside the project.",
                        "OK");
                    return string.Empty;
                }

                return normalized;
            }

            if (request.Scope == PathScope.InsideProject)
            {
                string projectDirectory = PathUtility.GetProjectRelativeDirectory(directory);
                string selected = EditorUtility.SaveFilePanelInProject(
                    title,
                    defaultName,
                    extension,
                    "Select a path inside the project.",
                    projectDirectory);
                return string.IsNullOrEmpty(selected)
                    ? string.Empty
                    : PathUtility.Normalize(selected, request.Scope, PathKind.File);
            }

            string path = EditorUtility.SaveFilePanel(title, directory, defaultName, extension);
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            string normalizedPath = PathUtility.Normalize(path, request.Scope, PathKind.File);
            if (PathUtility.IsInsideProject(normalizedPath))
            {
                EditorUtility.DisplayDialog(
                    "Path inside the project",
                    "Select a path outside the project.",
                    "OK");
                return string.Empty;
            }

            return normalizedPath;
        }
    }
}
