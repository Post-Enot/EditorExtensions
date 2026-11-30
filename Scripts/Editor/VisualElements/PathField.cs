using System.Reflection;
using PostEnot.Toolkits;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Поле пути в инспекторе: текстовый ввод и кнопка выбора через проводник.
    /// Наследует <see cref="BaseField{T}"/>, поэтому поддерживает <c>BindProperty</c>.
    /// </summary>
    public sealed class PathField : BaseField<string>
    {
        public PathField() : this(null) { }

        public PathField(string label) : base(label, null)
        {
            _textField = new TextField
            {
                name = "path-text-field",
                isDelayed = true
            };
            _textField.style.flexGrow = 1;
            _textField.style.flexShrink = 1;
            _textField.style.height = 18;

            _browseButton = new Button(Browse)
            {
                name = "path-browse-button",
                tooltip = "Choose path..."
            };
            _browseButton.style.width = 24;
            _browseButton.style.height = 18;
            _browseButton.style.marginLeft = 2;
            _browseButton.style.marginRight = 0;

            Texture2D icon = UIUtility.LoadIcon("builtin:Folder Icon");
            if (icon != null)
            {
                _browseButton.iconImage = Background.FromTexture2D(icon);
            }
            else
            {
                _browseButton.text = "...";
            }

            var input = new VisualElement
            {
                name = "path-input"
            };
            input.style.flexDirection = FlexDirection.Row;
            input.style.flexGrow = 1;
            input.style.flexShrink = 1;
            input.style.height = 18;
            input.Add(_textField);
            input.Add(_browseButton);

            PropertyInfo visualInput = typeof(BaseField<string>).GetProperty(
                "visualInput",
                BindingFlags.NonPublic | BindingFlags.Instance);
            visualInput.SetValue(this, input);

            style.flexGrow = 0;
            style.flexShrink = 0;
            style.height = 18;

            _textField.RegisterValueChangedCallback(OnTextChanged);
            AddToClassList("pe-path-field");
        }

        private readonly TextField _textField;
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

        /// <inheritdoc />
        public override string value
        {
            get => base.value;
            set
            {
                base.value = value;
                _textField.SetValueWithoutNotify(value ?? string.Empty);
            }
        }

        /// <inheritdoc />
        public override void SetValueWithoutNotify(string newValue)
        {
            base.SetValueWithoutNotify(newValue);
            _textField?.SetValueWithoutNotify(newValue ?? string.Empty);
        }

        private void OnTextChanged(ChangeEvent<string> context)
        {
            value = context.newValue;
            context.StopPropagation();
        }
    }
}
