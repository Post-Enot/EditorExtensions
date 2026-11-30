namespace PostEnot.EditorExtensions.Editor
{
    /// <summary>
    /// Открывает проводник и возвращает выбранный путь. Реализация по умолчанию — <see cref="EditorPathPicker"/>.
    /// </summary>
    public interface IPathPicker
    {
        /// <summary>
        /// Открывает диалог выбора пути. Возвращает пустую строку, если выбор отменён.
        /// </summary>
        string Pick(PathPickerRequest request);
    }
}
