using System;
using UnityEngine;

namespace PostEnot.Toolkits
{
    /// <summary>
    /// Превращает строковое поле в поле пути с текстовым вводом и кнопкой выбора через проводник.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class PathFieldAttribute : PropertyAttribute
    {
        public PathFieldAttribute(PathScope scope = PathScope.InsideProject)
        {
            Scope = scope;
        }

        /// <summary>
        /// Область пути: внутри проекта или вне его.
        /// </summary>
        public PathScope Scope { get; }

        /// <summary>
        /// Тип пути: файл или папка.
        /// </summary>
        public PathKind Kind { get; set; } = PathKind.File;

        /// <summary>
        /// Расширение файла без точки (например, <c>cs</c>). Для папок не используется.
        /// </summary>
        public string Extension { get; set; }

        /// <summary>
        /// Имя файла/папки по умолчанию, если текущий путь пуст.
        /// </summary>
        public string DefaultFileName { get; set; }

        /// <summary>
        /// Заголовок диалога. Если не задан, используется подпись поля.
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Подсказка кнопки выбора пути.
        /// </summary>
        public string ButtonTooltip { get; set; } = "Choose path...";

        /// <summary>
        /// Показывать ли ошибку под полем, если путь не соответствует области/расширению.
        /// </summary>
        public bool Validate { get; set; } = true;
    }
}
