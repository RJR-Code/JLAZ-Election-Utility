using System.Drawing.Drawing2D;

namespace JLAZ.ElectionUtility.Forms;

// Preserve Button behavior; customize only the visual presentation.
internal sealed class RoundedButton : Button
{
    private const int CornerRadius = 8;
    private const int BevelWidth = 3;
    private static readonly Color Face = Color.FromArgb(50, 111, 168);
    private static readonly Color HoverFace = Color.FromArgb(58, 123, 183);
    private static readonly Color Highlight = Color.FromArgb(119, 169, 212);
    private static readonly Color Shadow = Color.FromArgb(32, 73, 112);
    private static readonly Color DisabledFace = Color.FromArgb(213, 213, 213);
    private static readonly Color DisabledBorder = Color.FromArgb(184, 184, 184);
    private static readonly Color DisabledText = Color.FromArgb(147, 147, 147);

    private bool mouseOver;
    private bool mousePressed;
    private bool spacePressed;

    protected override void OnPaint(PaintEventArgs e)
    {
        if (SystemInformation.HighContrast)
        {
            base.OnPaint(e);
            return;
        }

        Graphics graphics = e.Graphics;
        graphics.Clear(Parent?.BackColor ?? BackColor);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        float scale = DeviceDpi / 96F;
        RectangleF bounds = new RectangleF(scale / 2, scale / 2,
            ClientSize.Width - scale, ClientSize.Height - scale);
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        float radius = Math.Min(CornerRadius * scale,
            Math.Min(bounds.Width, bounds.Height) / 2);
        float bevel = Math.Min(BevelWidth * scale,
            Math.Min(bounds.Width, bounds.Height) / 4);
        bool pressed = Enabled && (spacePressed || (mousePressed && mouseOver));

        Color face = Enabled ? (mouseOver && !pressed ? HoverFace : Face) : DisabledFace;
        Color border = Enabled ? Shadow : DisabledBorder;
        Color text = Enabled ? Color.White : DisabledText;

        using GraphicsPath outline = CreateRoundedPath(bounds, radius);
        using SolidBrush faceBrush = new SolidBrush(face);
        graphics.FillPath(faceBrush, outline);

        if (Enabled)
        {
            // Highlight top/left, shadow bottom/right; reverse when pressed.
            using SolidBrush topBrush = new SolidBrush(pressed ? Shadow : Highlight);
            using SolidBrush bottomBrush = new SolidBrush(pressed ? Highlight : Shadow);
            graphics.FillPath(topBrush, outline);

            GraphicsState state = graphics.Save();
            graphics.SetClip(outline, CombineMode.Intersect);
            graphics.FillPolygon(bottomBrush, new PointF[]
            {
                new PointF(bounds.Right, bounds.Top),
                new PointF(bounds.Right, bounds.Bottom),
                new PointF(bounds.Left, bounds.Bottom)
            });
            graphics.Restore(state);

            RectangleF inner = bounds;
            inner.Inflate(-bevel, -bevel);
            using GraphicsPath innerPath = CreateRoundedPath(inner, Math.Max(0, radius - bevel));
            graphics.FillPath(faceBrush, innerPath);
        }

        using Pen borderPen = new Pen(border, scale);
        graphics.DrawPath(borderPen, outline);

        Rectangle textBounds = ClientRectangle;
        int inset = Math.Max(3, (int)Math.Ceiling(bevel + scale));
        textBounds.Inflate(-inset, -inset);
        if (textBounds.Width <= 0 || textBounds.Height <= 0)
        {
            return;
        }
        if (pressed)
        {
            textBounds.Offset(0, Math.Max(1, (int)Math.Round(scale)));
        }

        TextFormatFlags flags = TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;
        if (!UseMnemonic)
        {
            flags |= TextFormatFlags.NoPrefix;
        }
        else if (!ShowKeyboardCues)
        {
            flags |= TextFormatFlags.HidePrefix;
        }
        TextRenderer.DrawText(graphics, Text, Font, textBounds, text, flags);

        if (Enabled && Focused && ShowFocusCues)
        {
            ControlPaint.DrawFocusRectangle(graphics, textBounds, Color.White, face);
        }
    }

    private static GraphicsPath CreateRoundedPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new GraphicsPath();
        float diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        mouseOver = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        mouseOver = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && Enabled)
        {
            mousePressed = true;
            mouseOver = ClientRectangle.Contains(e.Location);
            Invalidate();
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        bool inside = ClientRectangle.Contains(e.Location);
        if (mouseOver != inside)
        {
            mouseOver = inside;
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        mousePressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (!Capture)
        {
            mousePressed = false;
            Invalidate();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Space && Enabled)
        {
            spacePressed = true;
            Invalidate();
        }
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            spacePressed = false;
            Invalidate();
        }
        base.OnKeyUp(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        spacePressed = false;
        Invalidate();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            mouseOver = false;
            mousePressed = false;
            spacePressed = false;
        }
        Invalidate();
    }
}
