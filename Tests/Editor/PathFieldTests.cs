using NUnit.Framework;
using PostEnot.Toolkits;
using UnityEngine.UIElements;

namespace PostEnot.EditorExtensions.Editor.Tests
{
    public sealed class PathFieldTests
    {
        [Test]
        public void Browse_WritesPickerResultToValue()
        {
            var field = new PathField("Test")
            {
                Scope = PathScope.InsideProject,
                Kind = PathKind.File,
                Extension = "cs",
                Picker = new FakePathPicker
                {
                    Result = "Assets/Scratch/Test.cs"
                }
            };

            field.Browse();

            Assert.AreEqual("Assets/Scratch/Test.cs", field.value);
            Assert.IsTrue(field.IsValid);
        }

        [Test]
        public void Browse_DoesNotChangeValue_WhenPickerCancelled()
        {
            var field = new PathField("Test")
            {
                Picker = new FakePathPicker
                {
                    Result = string.Empty
                }
            };
            field.value = "Assets/Scratch/Test.cs";

            field.Browse();

            Assert.AreEqual("Assets/Scratch/Test.cs", field.value);
        }

        [Test]
        public void Validation_RejectsWrongExtension()
        {
            var field = new PathField("Test")
            {
                Scope = PathScope.InsideProject,
                Kind = PathKind.File,
                Extension = "cs",
                value = "Assets/Scratch/Test.txt"
            };

            Assert.IsFalse(field.IsValid);
        }

        [Test]
        public void Value_SynchronizesInnerTextField()
        {
            var field = new PathField("Test");
            field.value = "Assets/Scratch/Test.cs";

            TextField textField = field.Q<TextField>("path-text-field");

            Assert.IsNotNull(textField);
            Assert.AreEqual("Assets/Scratch/Test.cs", textField.value);
        }

        private sealed class FakePathPicker : IPathPicker
        {
            public string Result;

            public string Pick(PathPickerRequest request) => Result;
        }
    }
}
