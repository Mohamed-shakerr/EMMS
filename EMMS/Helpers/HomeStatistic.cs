namespace EMMS
{
    /// <summary>
    /// One number shown in the statistics bar of a home screen.
    /// </summary>
    /// <param name="Text">The text, for example "Pending: 4".</param>
    /// <param name="Color">The color of the text.</param>
    public record HomeStatistic(string Text, Color Color);
}
