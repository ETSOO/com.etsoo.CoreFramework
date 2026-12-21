namespace com.etsoo.HtmlUtils
{
    /// <summary>
    /// Double Vector2
    /// </summary>
    /// <param name="X"></param>
    /// <param name="Y"></param>
    public readonly record struct HtmlVector2(double X, double Y)
    {
        public HtmlVector2(double width) : this(width, width)
        {

        }

        public bool Same => X.Equals(Y);

        public bool Equals(HtmlVector2 other)
        {
            return X.Equals(other.X)
                && Y.Equals(other.Y);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}
