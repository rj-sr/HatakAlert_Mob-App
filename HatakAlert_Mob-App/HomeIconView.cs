namespace HatakAlert_Mob_App;

public enum HomeIcon
{
    Logo,
    Search,
    Bell,
    Car,
    Clipboard,
    Clock,
    Location,
    Chevron
}

public sealed class HomeIconView : GraphicsView
{
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon), typeof(HomeIcon), typeof(HomeIconView), HomeIcon.Search,
        propertyChanged: (view, _, _) => ((HomeIconView)view).Invalidate());

    public static readonly BindableProperty TintColorProperty = BindableProperty.Create(
        nameof(TintColor), typeof(Color), typeof(HomeIconView), Colors.Black,
        propertyChanged: (view, _, _) => ((HomeIconView)view).Invalidate());

    public HomeIconView() => Drawable = new IconDrawable(this);

    public HomeIcon Icon
    {
        get => (HomeIcon)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public Color TintColor
    {
        get => (Color)GetValue(TintColorProperty);
        set => SetValue(TintColorProperty, value);
    }

    private sealed class IconDrawable(HomeIconView owner) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var size = Math.Min(dirtyRect.Width, dirtyRect.Height);
            var center = dirtyRect.Center;
            canvas.StrokeColor = owner.TintColor;
            canvas.FillColor = owner.TintColor;
            canvas.StrokeSize = Math.Max(1.4f, size * .085f);
            canvas.StrokeLineCap = LineCap.Round;
            canvas.StrokeLineJoin = LineJoin.Round;

            switch (owner.Icon)
            {
                case HomeIcon.Logo: DrawLogo(canvas, center, size); break;
                case HomeIcon.Search: DrawSearch(canvas, center, size); break;
                case HomeIcon.Bell: DrawBell(canvas, center, size); break;
                case HomeIcon.Car: DrawCar(canvas, center, size); break;
                case HomeIcon.Clipboard: DrawClipboard(canvas, center, size); break;
                case HomeIcon.Clock: DrawClock(canvas, center, size); break;
                case HomeIcon.Location: DrawLocation(canvas, center, size); break;
                case HomeIcon.Chevron: DrawChevron(canvas, center, size); break;
            }
        }

        private static void DrawSearch(ICanvas canvas, PointF c, float s)
        {
            canvas.DrawCircle(c.X - s * .08f, c.Y - s * .08f, s * .25f);
            canvas.DrawLine(c.X + s * .10f, c.Y + s * .10f, c.X + s * .31f, c.Y + s * .31f);
        }

        private static void DrawBell(ICanvas canvas, PointF c, float s)
        {
            var path = new PathF();
            path.MoveTo(c.X - s * .27f, c.Y + s * .18f);
            path.CurveTo(c.X - s * .15f, c.Y + s * .08f, c.X - s * .20f, c.Y - s * .25f, c.X, c.Y - s * .28f);
            path.CurveTo(c.X + s * .20f, c.Y - s * .25f, c.X + s * .15f, c.Y + s * .08f, c.X + s * .27f, c.Y + s * .18f);
            path.Close();
            canvas.DrawPath(path);
            canvas.DrawLine(c.X - s * .08f, c.Y + s * .29f, c.X + s * .08f, c.Y + s * .29f);
        }

        private static void DrawCar(ICanvas canvas, PointF c, float s)
        {
            var body = new PathF();
            body.MoveTo(c.X - s * .34f, c.Y + s * .14f);
            body.LineTo(c.X - s * .27f, c.Y - s * .07f);
            body.LineTo(c.X - s * .14f, c.Y - s * .22f);
            body.LineTo(c.X + s * .19f, c.Y - s * .22f);
            body.LineTo(c.X + s * .32f, c.Y + s * .02f);
            body.LineTo(c.X + s * .34f, c.Y + s * .19f);
            body.LineTo(c.X - s * .34f, c.Y + s * .19f);
            body.Close();
            canvas.DrawPath(body);
            canvas.DrawCircle(c.X - s * .21f, c.Y + s * .24f, s * .07f);
            canvas.DrawCircle(c.X + s * .21f, c.Y + s * .24f, s * .07f);
        }

        private static void DrawClipboard(ICanvas canvas, PointF c, float s)
        {
            canvas.DrawRoundedRectangle(c.X - s * .27f, c.Y - s * .32f, s * .54f, s * .68f, s * .05f);
            canvas.DrawRoundedRectangle(c.X - s * .13f, c.Y - s * .39f, s * .26f, s * .16f, s * .04f);
            canvas.DrawLine(c.X - s * .13f, c.Y, c.X + s * .14f, c.Y);
            canvas.DrawLine(c.X - s * .13f, c.Y + s * .14f, c.X + s * .08f, c.Y + s * .14f);
        }

        private static void DrawClock(ICanvas canvas, PointF c, float s)
        {
            canvas.DrawCircle(c, s * .34f);
            canvas.DrawLine(c.X, c.Y, c.X, c.Y - s * .19f);
            canvas.DrawLine(c.X, c.Y, c.X + s * .15f, c.Y + s * .09f);
        }

        private static void DrawLocation(ICanvas canvas, PointF c, float s)
        {
            var path = new PathF();
            path.MoveTo(c.X, c.Y + s * .38f);
            path.CurveTo(c.X - s * .08f, c.Y + s * .22f, c.X - s * .30f, c.Y + s * .02f, c.X - s * .30f, c.Y - s * .12f);
            path.CurveTo(c.X - s * .30f, c.Y - s * .33f, c.X + s * .30f, c.Y - s * .33f, c.X + s * .30f, c.Y - s * .12f);
            path.CurveTo(c.X + s * .30f, c.Y + s * .02f, c.X + s * .08f, c.Y + s * .22f, c.X, c.Y + s * .38f);
            path.Close();
            canvas.DrawPath(path);
            canvas.DrawCircle(c.X, c.Y - s * .11f, s * .09f);
        }

        private static void DrawChevron(ICanvas canvas, PointF c, float s)
        {
            canvas.DrawLine(c.X - s * .12f, c.Y - s * .28f, c.X + s * .13f, c.Y);
            canvas.DrawLine(c.X + s * .13f, c.Y, c.X - s * .12f, c.Y + s * .28f);
        }

        private static void DrawLogo(ICanvas canvas, PointF c, float s)
        {
            canvas.DrawLine(c.X - s * .35f, c.Y + s * .15f, c.X + s * .12f, c.Y + s * .15f);
            canvas.DrawLine(c.X - s * .27f, c.Y + s * .15f, c.X - s * .27f, c.Y - s * .14f);
            canvas.DrawLine(c.X - s * .27f, c.Y - s * .14f, c.X, c.Y + s * .05f);
            canvas.DrawRoundedRectangle(c.X + s * .05f, c.Y - s * .20f, s * .30f, s * .35f, s * .04f);
            canvas.DrawCircle(c.X - s * .16f, c.Y + s * .27f, s * .07f);
            canvas.DrawCircle(c.X + s * .23f, c.Y + s * .27f, s * .07f);
        }
    }
}
