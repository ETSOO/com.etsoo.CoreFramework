namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// Vector2
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public record struct HtmlVector2(float X, float Y)
    {
        public HtmlVector2(float width) : this(width, width)
        {

        }

        public readonly bool Same => X.Equals(Y);

        public readonly bool Equals(HtmlVector2 other)
        {
            return X.Equals(other.X)
                && Y.Equals(other.Y);
        }

        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}
