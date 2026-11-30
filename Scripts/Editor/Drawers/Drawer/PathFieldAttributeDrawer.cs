using System.Reflection;
using PostEnot.Toolkits;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Drawer для <see cref="PathFieldAttribute"/>: создаёт <see cref="PathField"/> и биндит его
    /// к строковому <see cref="SerializedProperty"/>.
    /// </summary>
    [CustomPropertyDrawer(typeof(PathFieldAttribute))]
    internal sealed class PathFieldAttributeDrawer : BasePropertyDrawer<PathFieldAttribute>
    {
        private protected override VisualElement CreateProperty(
            SerializedProperty property,
            FieldInfo fieldInfo,
            PathFieldAttribute attribute)
        {
            if (property.propertyType is not SerializedPropertyType.String)
            {
                return new Label("Use PathField with string.");
            }

            var pathField = new PathField(preferredLabel)
            {
                Scope = attribute.Scope,
                Kind = attribute.Kind,
                Extension = attribute.Extension,
                DefaultFileName = attribute.DefaultFileName,
                DialogTitle = attribute.Title,
                ButtonTooltip = attribute.ButtonTooltip
            };
            pathField.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            pathField.BindProperty(property);

            if (!attribute.Validate)
            {
                return pathField;
            }

            return new ValidatorContainer<PathField, string>(pathField, UpdateValidation);
        }

        private static bool UpdateValidation(PathField pathField, HelpBox helpBox)
        {
            if (pathField.IsValid)
            {
                return false;
            }
            helpBox.messageType = HelpBoxMessageType.Error;
            helpBox.text = pathField.ValidationMessage;
            return true;
        }
    }
}
