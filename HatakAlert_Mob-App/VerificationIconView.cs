namespace HatakAlert_Mob_App;

public enum VerificationIcon
{
    Identity,
    Success,
    Pending,
    Failed
}

public sealed class VerificationIconView : GraphicsView
{
    public static readonly BindableProperty IconProperty = BindableProperty.Create(
        nameof(Icon),
        typeof(VerificationIcon),
        typeof(VerificationIconView),
        VerificationIcon.Identity,
        propertyChanged: (bindable, _, _) => ((VerificationIconView)bindable).Invalidate());

    public VerificationIconView()
    {
        Drawable = new VerificationIconDrawable(this);
    }

    public VerificationIcon Icon
    {
        get => (VerificationIcon)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    private sealed class VerificationIconDrawable(VerificationIconView owner) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var center = dirtyRect.Center;
            var diameter = Math.Min(dirtyRect.Width, dirtyRect.Height);
            var radius = diameter / 2;

            canvas.FillColor = owner.Icon switch
            {
                VerificationIcon.Success => Color.FromArgb("#D9F5DF"),
                VerificationIcon.Pending => Color.FromArgb("#FFF1BD"),
                VerificationIcon.Failed => Color.FromArgb("#FFDADA"),
                _ => Color.FromArgb("#E1E9FF")
            };
            canvas.FillCircle(center, radius);

            switch (owner.Icon)
            {
                case VerificationIcon.Identity:
                    DrawIdentity(canvas, center, diameter);
                    break;
                case VerificationIcon.Success:
                    DrawSuccess(canvas, center, diameter);
                    break;
                case VerificationIcon.Pending:
                    DrawPending(canvas, center, diameter);
                    break;
                case VerificationIcon.Failed:
                    DrawFailed(canvas, center, diameter);
                    break;
            }
        }

        private static void DrawIdentity(ICanvas canvas, PointF center, float size)
        {
            canvas.StrokeColor = Color.FromArgb("#0B45ED");
            canvas.StrokeSize = size * .06f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawCircle(center.X, center.Y - size * .13f, size * .10f);

            var body = new PathF();
            body.MoveTo(center.X - size * .21f, center.Y + size * .20f);
            body.LineTo(center.X - size * .21f, center.Y + size * .12f);
            body.CurveTo(center.X - size * .21f, center.Y + size * .01f,
                center.X + size * .21f, center.Y + size * .01f,
                center.X + size * .21f, center.Y + size * .12f);
            body.LineTo(center.X + size * .21f, center.Y + size * .20f);
            body.Close();
            canvas.DrawPath(body);
        }

        private static void DrawSuccess(ICanvas canvas, PointF center, float size)
        {
            canvas.StrokeColor = Color.FromArgb("#16B53A");
            canvas.StrokeSize = size * .055f;
            canvas.StrokeLineJoin = LineJoin.Round;
            canvas.StrokeLineCap = LineCap.Round;

            var seal = new PathF();
            const int points = 16;
            for (var i = 0; i < points; i++)
            {
                var angle = (float)(-Math.PI / 2 + i * Math.PI * 2 / points);
                var r = size * (i % 2 == 0 ? .23f : .18f);
                var point = new PointF(center.X + MathF.Cos(angle) * r, center.Y + MathF.Sin(angle) * r);
                if (i == 0) seal.MoveTo(point.X, point.Y); else seal.LineTo(point.X, point.Y);
            }
            seal.Close();
            canvas.DrawPath(seal);

            var check = new PathF();
            check.MoveTo(center.X - size * .11f, center.Y);
            check.LineTo(center.X - size * .025f, center.Y + size * .09f);
            check.LineTo(center.X + size * .13f, center.Y - size * .10f);
            canvas.DrawPath(check);
        }

        private static void DrawPending(ICanvas canvas, PointF center, float size)
        {
            canvas.StrokeColor = Color.FromArgb("#F4B900");
            canvas.StrokeSize = size * .055f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawCircle(center, size * .20f);
            canvas.DrawLine(center.X, center.Y, center.X, center.Y - size * .12f);
            canvas.DrawLine(center.X, center.Y, center.X - size * .09f, center.Y);
        }

        private static void DrawFailed(ICanvas canvas, PointF center, float size)
        {
            canvas.FillColor = Color.FromArgb("#FF1717");
            canvas.FillCircle(center, size * .22f);
            canvas.StrokeColor = Colors.White;
            canvas.StrokeSize = size * .06f;
            canvas.StrokeLineCap = LineCap.Round;
            canvas.DrawLine(center.X - size * .09f, center.Y - size * .09f,
                center.X + size * .09f, center.Y + size * .09f);
            canvas.DrawLine(center.X + size * .09f, center.Y - size * .09f,
                center.X - size * .09f, center.Y + size * .09f);
        }
    }
}
