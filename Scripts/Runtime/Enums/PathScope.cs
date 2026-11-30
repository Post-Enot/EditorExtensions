namespace PostEnot.Toolkits
{
    /// <summary>
    /// Область допустимых путей для <see cref="PathFieldAttribute"/>.
    /// </summary>
    public enum PathScope
    {
        /// <summary>Путь должен находиться внутри проекта (начинаться с <c>Assets/</c>).</summary>
        InsideProject,
        /// <summary>Путь должен быть абсолютным и находиться вне проекта.</summary>
        OutsideProject
    }
}
