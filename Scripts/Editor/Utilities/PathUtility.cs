using System;
using System.IO;
using PostEnot.Toolkits;
using UnityEngine;

namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Нормализация и проверка путей для <see cref="PathField"/>.
    /// </summary>
    public static class PathUtility
    {
        private const string AssetsFolder = "Assets";

        /// <summary>
        /// Корень проекта (папка, содержащая <c>Assets</c>).
        /// </summary>
        public static string ProjectRoot
        {
            get
            {
                string root = Path.GetDirectoryName(Application.dataPath);
                return string.IsNullOrEmpty(root) ? string.Empty : root;
            }
        }

        /// <summary>
        /// Приводит путь к виду, который хранится в поле: <c>Assets/...</c> для пути внутри проекта
        /// и абсолютный путь с прямыми слэшами — для внешнего.
        /// </summary>
        public static string Normalize(string path, PathScope scope, PathKind kind)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            string normalized = path.Trim().Replace('\\', '/');
            if (scope == PathScope.InsideProject && Path.IsPathRooted(normalized))
            {
                string relative = ToProjectRelative(normalized);
                if (!string.IsNullOrEmpty(relative))
                {
                    normalized = relative;
                }
            }

            if (Path.IsPathRooted(normalized))
            {
                try
                {
                    normalized = Path.GetFullPath(normalized).Replace('\\', '/');
                }
                catch (Exception)
                {
                    return path.Trim().Replace('\\', '/');
                }
            }

            normalized = normalized.TrimEnd('/');
            return normalized;
        }

        /// <summary>
        /// Находится ли путь внутри проекта.
        /// </summary>
        public static bool IsInsideProject(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            string root = ProjectRoot;
            if (string.IsNullOrEmpty(root))
            {
                return false;
            }

            try
            {
                string fullPath = Path.IsPathRooted(path)
                    ? Path.GetFullPath(path)
                    : Path.GetFullPath(Path.Combine(root, path));
                string relative = Path.GetRelativePath(root, fullPath).Replace('\\', '/');
                return relative == "."
                    || ((relative != "..") && !relative.StartsWith("../", StringComparison.Ordinal) && !Path.IsPathRooted(relative));
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Преобразует путь внутри проекта в путь относительно корня проекта (<c>Assets/...</c>).
        /// Для пути вне проекта возвращает пустую строку.
        /// </summary>
        public static string ToProjectRelative(string path)
        {
            if (!IsInsideProject(path))
            {
                return string.Empty;
            }

            try
            {
                string root = ProjectRoot;
                string fullPath = Path.IsPathRooted(path)
                    ? Path.GetFullPath(path)
                    : Path.GetFullPath(Path.Combine(root, path));
                string relative = Path.GetRelativePath(root, fullPath).Replace('\\', '/');
                return relative == "." ? string.Empty : relative;
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Преобразует путь в абсолютный.
        /// </summary>
        public static string ToAbsolute(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return string.Empty;
            }

            try
            {
                string fullPath = Path.IsPathRooted(path)
                    ? Path.GetFullPath(path)
                    : Path.GetFullPath(Path.Combine(ProjectRoot, path));
                return fullPath.Replace('\\', '/');
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Проверяет путь на соответствие области, типу и расширению.
        /// </summary>
        public static bool Validate(string path, PathScope scope, PathKind kind, string extension, out string message)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                message = "Path is empty.";
                return false;
            }

            string normalized = Normalize(path, scope, kind);
            if (scope == PathScope.InsideProject)
            {
                if (!IsInsideProject(normalized))
                {
                    message = "Path must be inside the project.";
                    return false;
                }

                string relative = ToProjectRelative(normalized);
                if (string.IsNullOrEmpty(relative))
                {
                    message = "Path must be inside the project.";
                    return false;
                }

                if ((relative != AssetsFolder) && !relative.StartsWith(AssetsFolder + "/", StringComparison.Ordinal))
                {
                    message = "Path must be inside Assets/.";
                    return false;
                }

                if ((kind == PathKind.File) && !HasExpectedExtension(normalized, extension))
                {
                    message = $"File must have the .{extension.TrimStart('.')} extension.";
                    return false;
                }

                message = string.Empty;
                return true;
            }

            if (!Path.IsPathRooted(normalized))
            {
                message = "Path must be absolute.";
                return false;
            }

            if (IsInsideProject(normalized))
            {
                message = "Path must be outside the project.";
                return false;
            }

            if ((kind == PathKind.File) && !HasExpectedExtension(normalized, extension))
            {
                message = $"File must have the .{extension.TrimStart('.')} extension.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        /// <summary>
        /// Имя файла/папки по умолчанию для диалога.
        /// </summary>
        public static string GetDefaultFileName(string currentPath, string fallback, PathKind kind, string extension)
        {
            if (!string.IsNullOrWhiteSpace(currentPath))
            {
                string name = Path.GetFileName(currentPath.TrimEnd('/', '\\'));
                if (!string.IsNullOrEmpty(name))
                {
                    return name;
                }
            }

            if (!string.IsNullOrWhiteSpace(fallback))
            {
                return fallback;
            }

            if (kind == PathKind.Folder)
            {
                return "NewFolder";
            }

            string suffix = string.IsNullOrWhiteSpace(extension) ? string.Empty : "." + extension.TrimStart('.');
            return "NewFile" + suffix;
        }

        /// <summary>
        /// Начальная папка для диалога.
        /// </summary>
        public static string GetInitialDirectory(string currentPath, PathScope scope, PathKind kind)
        {
            if (!string.IsNullOrWhiteSpace(currentPath))
            {
                string normalized = Normalize(currentPath, scope, kind);
                string absolute = Path.IsPathRooted(normalized) ? normalized : ToAbsolute(normalized);
                if (!string.IsNullOrEmpty(absolute))
                {
                    string directory = kind == PathKind.Folder ? absolute : Path.GetDirectoryName(absolute);
                    if (!string.IsNullOrEmpty(directory))
                    {
                        return directory.Replace('\\', '/');
                    }
                }
            }

            if (scope == PathScope.InsideProject)
            {
                return Path.Combine(ProjectRoot, AssetsFolder).Replace('\\', '/');
            }

            return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        /// <summary>
        /// Папка относительно корня проекта для <c>SaveFilePanelInProject</c>.
        /// </summary>
        public static string GetProjectRelativeDirectory(string absoluteDirectory)
        {
            string relative = ToProjectRelative(absoluteDirectory);
            if (string.IsNullOrEmpty(relative) || (relative == AssetsFolder))
            {
                return AssetsFolder;
            }
            return relative.StartsWith(AssetsFolder + "/", StringComparison.Ordinal) ? relative : AssetsFolder;
        }

        private static bool HasExpectedExtension(string path, string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
            {
                return true;
            }
            string expected = extension.TrimStart('.');
            string actual = Path.GetExtension(path).TrimStart('.');
            return string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);
        }
    }
}
