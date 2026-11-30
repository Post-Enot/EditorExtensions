using NUnit.Framework;
using PostEnot.Toolkits;
using UnityEngine;

namespace PostEnot.EditorExtensions.Editor.Tests
{
    public sealed class PathUtilityTests
    {
        [Test]
        public void IsInsideProject_AssetsPath_ReturnsTrue()
        {
            Assert.IsTrue(PathUtility.IsInsideProject("Assets/Scratch/File.cs"));
        }

        [Test]
        public void IsInsideProject_TempPath_ReturnsFalse()
        {
            string outside = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "editor_extensions_outside.txt");
            Assert.IsFalse(PathUtility.IsInsideProject(outside));
        }

        [Test]
        public void Normalize_ProjectAbsolutePath_ReturnsProjectRelative()
        {
            string absolute = PathUtility.ToAbsolute("Assets/Scratch/File.cs");

            string normalized = PathUtility.Normalize(absolute, PathScope.InsideProject, PathKind.File);

            Assert.AreEqual("Assets/Scratch/File.cs", normalized);
        }

        [Test]
        public void Validate_InsideFileWithExpectedExtension_ReturnsTrue()
        {
            bool isValid = PathUtility.Validate(
                "Assets/Scratch/File.cs",
                PathScope.InsideProject,
                PathKind.File,
                "cs",
                out string message);

            Assert.IsTrue(isValid);
            Assert.IsEmpty(message);
        }

        [Test]
        public void Validate_InsideFileWithWrongExtension_ReturnsFalse()
        {
            bool isValid = PathUtility.Validate(
                "Assets/Scratch/File.txt",
                PathScope.InsideProject,
                PathKind.File,
                "cs",
                out string message);

            Assert.IsFalse(isValid);
            StringAssert.Contains("extension", message);
        }

        [Test]
        public void Validate_OutsideFile_ReturnsTrue()
        {
            string outside = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "editor_extensions_path_test.txt");

            bool isValid = PathUtility.Validate(
                outside,
                PathScope.OutsideProject,
                PathKind.File,
                "txt",
                out string message);

            Assert.IsTrue(isValid);
            Assert.IsEmpty(message);
        }

        [Test]
        public void Validate_OutsideFileInsideProject_ReturnsFalse()
        {
            string inside = PathUtility.ToAbsolute("Assets/Scratch/File.txt");

            bool isValid = PathUtility.Validate(
                inside,
                PathScope.OutsideProject,
                PathKind.File,
                "txt",
                out string message);

            Assert.IsFalse(isValid);
            StringAssert.Contains("outside", message);
        }

        [Test]
        public void Validate_AssetsFolder_ReturnsTrue()
        {
            bool isValid = PathUtility.Validate(
                "Assets",
                PathScope.InsideProject,
                PathKind.Folder,
                string.Empty,
                out string message);

            Assert.IsTrue(isValid);
            Assert.IsEmpty(message);
        }

        [Test]
        public void Validate_OutsideFolderInsideProject_ReturnsFalse()
        {
            string inside = PathUtility.ToAbsolute("Assets/Scratch");

            bool isValid = PathUtility.Validate(
                inside,
                PathScope.OutsideProject,
                PathKind.Folder,
                string.Empty,
                out string message);

            Assert.IsFalse(isValid);
            StringAssert.Contains("outside", message);
        }

        [Test]
        public void ToProjectRelative_OutsidePath_ReturnsEmpty()
        {
            Assert.IsEmpty(PathUtility.ToProjectRelative(System.IO.Path.GetTempPath()));
        }
    }
}
