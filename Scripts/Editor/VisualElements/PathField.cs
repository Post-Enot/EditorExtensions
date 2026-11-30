using System.Reflection;
using PostEnot.Toolkits;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Поле пути в инспекторе: стандартное текстовое поле <see cref="TextField"/> с кнопкой выбора
    /// через проводник. Наследует <see cref="TextField"/>, поэтому использует те же USS-классы,
    /// отступы и выравнивание, что и обычное строковое поле.
    /// </summary>
    public sealed class PathField : TextField
    {
        public PathField() : this(null) { }

        public PathField(string label) : base(label)
        {
            isDelayed = true;

            PropertyInfo visualInputProperty = typeof(BaseField<string>).GetProperty(
                "visualInput",
                BindingFlags.NonPublic | BindingFlags.Instance);
            var originalInput = (VisualElement)visualInputProperty.GetValue(this);
            originalInput.style.marginLeft = 0;
            originalInput.style.marginRight = 0;
            originalInput.style.flexGrow = 1;
            originalInput.style.flexShrink = 1;
            originalInput.AddToClassList("unity-property-field__input");

            Label labelElement = this.Q<Label>(className: "unity-base-field__label");
            if (labelElement != null)
            {
                labelElement.AddToClassList("unity-property-field__label");
            }

            var row = new VisualElement
            {
                name = "path-input"
            };
            row.AddToClassList("unity-base-field__input");
            row.style.flexDirection = FlexDirection.Row;
            row.style.flexGrow = 1;
            row.style.flexShrink = 1;
            row.Add(originalInput);

            _browseButton = new Button(Browse)
            {
                name = "path-browse-button",
                tooltip = "Choose path..."
            };
            _browseButton.style.width = 24;
            _browseButton.style.height = 18;
            _browseButton.style.alignSelf = Align.Center;
            _browseButton.style.marginTop = 0;
            _browseButton.style.marginBottom = 0;
            _browseButton.style.marginLeft = 2;
            _browseButton.style.marginRight = 0;
            _browseButton.style.flexShrink = 0;

            Texture2D icon = UIUtility.LoadIcon("builtin:FolderOpened Icon");
            if (icon != null)
            {
                _browseButton.iconImage = Background.FromTexture2D(icon);
            }
            else
            {
                _browseButton.text = "...";
            }

            row.Add(_browseButton);
            visualInputProperty.SetValue(this, row);
            originalInput.RegisterCallback<GeometryChangedEvent>(OnInputGeometryChanged);
            AddToClassList("pe-path-field");
        }

        private readonly Button _browseButton;

        /// <summary>
        /// Реализация выбора пути. Можно подменить в тестах.
        /// </summary>
        public IPathPicker Picker { get; set; } = new EditorPathPicker();

        /// <summary>
        /// Область пути: внутри проекта или вне его.
        /// </summary>
        public PathScope Scope { get; set; } = PathScope.InsideProject;

        /// <summary>
        /// Тип пути: файл или папка.
        /// </summary>
        public PathKind Kind { get; set; } = PathKind.File;

        /// <summary>
        /// Расширение файла без точки.
        /// </summary>
        public string Extension { get; set; } = string.Empty;

        /// <summary>
        /// Имя файла/папки по умолчанию, если текущий путь пуст.
        /// </summary>
        public string DefaultFileName { get; set; } = string.Empty;

        /// <summary>
        /// Заголовок диалога выбора пути.
        /// </summary>
        public string DialogTitle { get; set; } = string.Empty;

        /// <summary>
        /// Подсказка кнопки выбора пути.
        /// </summary>
        public string ButtonTooltip
        {
            get => _browseButton.tooltip;
            set => _browseButton.tooltip = value;
        }

        /// <summary>
        /// Соответствует ли текущее значение области, типу и расширению.
        /// </summary>
        public bool IsValid => PathUtility.Validate(value, Scope, Kind, Extension, out _);

        /// <summary>
        /// Текст ошибки для текущего значения (пустая строка, если путь корректен).
        /// </summary>
        public string ValidationMessage
        {
            get
            {
                PathUtility.Validate(value, Scope, Kind, Extension, out string message);
                return message;
            }
        }

        /// <summary>
        /// Открывает проводник и записывает выбранный путь в значение поля.
        /// </summary>
        public void Browse()
        {
            IPathPicker picker = Picker;
            if (picker == null)
            {
                return;
            }

            string title = string.IsNullOrWhiteSpace(DialogTitle) ? label : DialogTitle;
            string selected = picker.Pick(new PathPickerRequest(
                Scope,
                Kind,
                value,
                Extension,
                DefaultFileName,
                title));
            if (!string.IsNullOrEmpty(selected))
            {
                value = selected;
            }
        }

        private void OnInputGeometryChanged(GeometryChangedEvent context)
        {
            float inputHeight = context.newRect.height;
            if ((inputHeight > 0.0f) && !Mathf.Approximately(_browseButton.resolvedStyle.height, inputHeight))
            {
                _browseButton.style.height = inputHeight;
            }
        }
    }
}
