using System;
using System.Drawing;
using System.Windows.Forms;
using System.Reflection;

namespace SnakeGame
{
    internal static class BoyArt
    {
        public static Image Load(string name)
        {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SnakeGame.Art." + name + ".jpg"))
            using (var image = Image.FromStream(stream))
                return new Bitmap(image);
        }
        public static Panel Gallery()
        {
            var panel = new Panel { Location = new Point(536, 18), Size = new Size(416, 638), BackColor = Color.LavenderBlush };
            var title = new Label { Text = "♡  BOYKISSER CLUB  ♡", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.MediumVioletRed, Location = new Point(8, 8), Size = new Size(400, 40), TextAlign = ContentAlignment.MiddleCenter };
            panel.Controls.Add(title);
            string[] names = { "happy", "shark", "music", "cool" };
            for (int i = 0; i < names.Length; i++)
            {
                var picture = new PictureBox { Image = Load(names[i]), SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(8 + i % 2 * 202, 55 + i / 2 * 170), Size = new Size(198, 164), BackColor = Color.MistyRose };
                picture.Disposed += (sender, args) => picture.Image.Dispose();
                panel.Controls.Add(picture);
            }
            var collage = new PictureBox { Image = Load("collage"), SizeMode = PictureBoxSizeMode.Zoom, Location = new Point(8, 399), Size = new Size(400, 225) };
            collage.Disposed += (sender, args) => collage.Image.Dispose();
            panel.Controls.Add(collage);
            return panel;
        }
        public static void DrawFace(Graphics g, Rectangle r)
        {
            Point[] ears = { new Point(r.X, r.Y+7), new Point(r.X+1,r.Y), new Point(r.X+7,r.Y+4), new Point(r.Right-7,r.Y+4), new Point(r.Right-1,r.Y), new Point(r.Right,r.Y+7) };
            g.FillPolygon(Brushes.White, ears);
            g.FillEllipse(Brushes.White, r.X, r.Y+3, r.Width, r.Height-3);
            g.FillEllipse(Brushes.DarkSlateBlue,r.X+4,r.Y+7,3,5);
            g.FillEllipse(Brushes.DarkSlateBlue,r.Right-7,r.Y+7,3,5);
            g.FillEllipse(Brushes.HotPink,r.X+2,r.Y+12,4,2);
            g.FillEllipse(Brushes.HotPink,r.Right-6,r.Y+12,4,2);
            g.DrawArc(Pens.DarkSlateBlue,r.X+7,r.Y+11,4,3,0,180);
        }
    }
}
