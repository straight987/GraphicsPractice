namespace GraphicsPractice
{
    public partial class Form1 : Form
    {
        private Bitmap drawingBitmap;
        private Point lastPoint;
        private bool hasLastPoint = false;
        private int personX = 60;
        private int direction = 1;
        private int animationFrame = 0;
        private Bitmap brushBitmap;
        private Random random = new Random();
        public Form1()
        {
            InitializeComponent();

            brushBitmap = new Bitmap(pictureBox7.Width, pictureBox7.Height);

            using (Graphics graphics = Graphics.FromImage(brushBitmap))
            {
                graphics.Clear(Color.White);
            }

            pictureBox7.Image = brushBitmap;
            drawingBitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            pictureBox1.Image = drawingBitmap;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int a = 100;
            int centerX = pictureBox1.Width / 2;
            int centerY = pictureBox1.Height / 2;

            for (int i = 0; i <= 360; i++)
            {
                double t = i * Math.PI / 180;

                int x = (int)(a * Math.Pow(Math.Cos(t), 3));
                int y = (int)(a * Math.Pow(Math.Sin(t), 3));

                drawingBitmap.SetPixel(centerX + x, centerY + y, Color.Blue);
            }

            pictureBox1.Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int a = 100;
            int centerX = pictureBox1.Width / 2;
            int centerY = pictureBox1.Height / 2;

            Point[] points = new Point[361];

            for (int i = 0; i <= 360; i++)
            {
                double t = i * Math.PI / 180;

                int x = (int)(a * Math.Pow(Math.Cos(t), 3));
                int y = (int)(a * Math.Pow(Math.Sin(t), 3));

                points[i] = new Point(centerX + x, centerY + y);
            }

            using (Graphics graphics = Graphics.FromImage(drawingBitmap))
            {
                using (Pen pen = new Pen(Color.Red, 2))
                {
                    graphics.DrawLines(pen, points);
                }
            }

            pictureBox1.Invalidate();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(drawingBitmap))
            {
                graphics.Clear(Color.White);
            }

            hasLastPoint = false;
            pictureBox1.Invalidate();
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(drawingBitmap))
            {
                if (radioButton1.Checked)
                {
                    using (Brush brush = new SolidBrush(Color.Blue))
                    {
                        graphics.FillEllipse(brush, e.X - 2, e.Y - 2, 4, 4);
                    }
                }
                else if (radioButton2.Checked)
                {
                    if (hasLastPoint)
                    {
                        using (Pen pen = new Pen(Color.Red, 2))
                        {
                            graphics.DrawLine(pen, lastPoint, e.Location);
                        }
                    }

                    lastPoint = e.Location;
                    hasLastPoint = true;
                }
            }

            pictureBox1.Invalidate();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Bitmap bitmap = new Bitmap(pictureBox2.Width, pictureBox2.Height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Pen pen = new Pen(Color.Black, 2))
            using (Font font = new Font("Arial", 11, FontStyle.Bold))
            {
                graphics.Clear(Color.White);
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                graphics.DrawArc(pen, 20, 20, 90, 80, 30, 240);
                graphics.DrawString("Arc", font, Brushes.Black, 45, 110);

                using (System.Drawing.Drawing2D.GraphicsPath chord = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    chord.AddArc(160, 20, 90, 80, 30, 240);
                    chord.CloseFigure();
                    graphics.DrawPath(pen, chord);
                }

                graphics.DrawString("Chord", font, Brushes.Black, 180, 110);

                graphics.DrawEllipse(pen, 310, 20, 90, 80);
                graphics.DrawString("Ellipse", font, Brushes.Black, 325, 110);

                graphics.DrawPie(pen, 460, 20, 90, 80, 30, 120);
                graphics.DrawString("Pie", font, Brushes.Black, 490, 110);

                Point[] polygon =
                {
                    new Point(30, 200),
                    new Point(55, 170),
                    new Point(80, 190),
                    new Point(105, 170),
                    new Point(130, 200)
                };

                graphics.DrawPolygon(pen, polygon);
                graphics.DrawString("Polygon", font, Brushes.Black, 40, 250);

                Point[] polyline =
                {
                    new Point(180, 200),
                    new Point(205, 170),
                    new Point(230, 190),
                    new Point(255, 170),
                    new Point(280, 200)
                };

                graphics.DrawLines(pen, polyline);
                graphics.DrawString("Polyline", font, Brushes.Black, 185, 250);

                graphics.DrawRectangle(pen, 330, 170, 90, 60);
                graphics.DrawString("Rectangle", font, Brushes.Black, 325, 250);

                using (System.Drawing.Drawing2D.GraphicsPath rounded = new System.Drawing.Drawing2D.GraphicsPath())
                {
                    rounded.AddArc(470, 170, 20, 20, 180, 90);
                    rounded.AddArc(550, 170, 20, 20, 270, 90);
                    rounded.AddArc(550, 210, 20, 20, 0, 90);
                    rounded.AddArc(470, 210, 20, 20, 90, 90);
                    rounded.CloseFigure();

                    graphics.DrawPath(pen, rounded);
                }

                graphics.DrawString("RoundRect", font, Brushes.Black, 470, 250);
            }

            pictureBox2.Image?.Dispose();
            pictureBox2.Image = bitmap; bitmap = new Bitmap(pictureBox2.Width, pictureBox2.Height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Pen pen = new Pen(Color.Black, 2))
            using (Font font = new Font("Arial", 11, FontStyle.Bold))
            {
                graphics.Clear(Color.White);

                graphics.DrawArc(pen, 20, 20, 80, 80, 30, 230);
                graphics.DrawString("Arc", font, Brushes.Black, 45, 105);

                graphics.DrawEllipse(pen, 130, 20, 80, 60);
                graphics.DrawString("Ellipse", font, Brushes.Black, 140, 105);

                graphics.DrawPie(pen, 240, 20, 80, 80, 30, 120);
                graphics.DrawString("Pie", font, Brushes.Black, 265, 105);

                graphics.DrawRectangle(pen, 350, 20, 80, 60);
                graphics.DrawString("Rectangle", font, Brushes.Black, 345, 105);

                graphics.DrawRoundedRectangle(pen, new Rectangle(460, 20, 100, 60), new Size(20, 20));
                graphics.DrawString("RoundRect", font, Brushes.Black, 465, 105);

                Point[] points =
                {
                    new Point(30, 180),
                    new Point(70, 160),
                    new Point(110, 190),
                    new Point(80, 230),
                    new Point(40, 220)
                };

                graphics.DrawPolygon(pen, points);
                graphics.DrawString("Polygon", font, Brushes.Black, 40, 250);

                Point[] linePoints =
                {
                    new Point(180, 220),
                    new Point(210, 170),
                    new Point(240, 220),
                    new Point(270, 180)
                };

                graphics.DrawLines(pen, linePoints);
                graphics.DrawString("Polyline", font, Brushes.Black, 195, 250);
            }

            pictureBox2.Image?.Dispose();
            pictureBox2.Image = bitmap;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Bitmap bitmap = new Bitmap(pictureBox3.Width, pictureBox3.Height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Font font = new Font("Arial", 11))
            {
                graphics.Clear(Color.White);

                System.Drawing.Drawing2D.DashStyle[] styles =
                {
                    System.Drawing.Drawing2D.DashStyle.Solid,
                    System.Drawing.Drawing2D.DashStyle.Dash,
                    System.Drawing.Drawing2D.DashStyle.Dot,
                    System.Drawing.Drawing2D.DashStyle.DashDot,
                    System.Drawing.Drawing2D.DashStyle.DashDotDot,
                    System.Drawing.Drawing2D.DashStyle.Custom,
                    System.Drawing.Drawing2D.DashStyle.Solid
                };

                string[] names =
                {
                    "Solid",
                    "Dash",
                    "Dot",
                    "DashDot",
                    "DashDotDot",
                    "Custom",
                    "Solid (Thick)"
                };

                for (int i = 0; i < styles.Length; i++)
                {
                    int y = 40 + i * 48;

                    using (Pen pen = new Pen(Color.Black, i == 6 ? 4 : 2))
                    {
                        if (styles[i] == System.Drawing.Drawing2D.DashStyle.Custom)
                        {
                            pen.DashPattern = new float[] { 5, 2, 1, 2 };
                        }
                        else
                        {
                            pen.DashStyle = styles[i];
                        }

                        graphics.DrawLine(pen, 30, y, 380, y);
                    }

                    graphics.DrawString(names[i], font, Brushes.Black, 410, y - 10);
                }
            }

            pictureBox3.Image?.Dispose();
            pictureBox3.Image = bitmap;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Bitmap pixelBitmap = new Bitmap(pictureBox4.Width, pictureBox4.Height);
            Bitmap lineBitmap = new Bitmap(pictureBox5.Width, pictureBox5.Height);

            using (Graphics graphics = Graphics.FromImage(lineBitmap))
            using (Pen pen = new Pen(Color.Blue, 2))
            {
                graphics.Clear(Color.White);

                Point[] points = new Point[pictureBox5.Width];

                for (int x = 0; x < pictureBox5.Width; x++)
                {
                    double angle = x * 4 * Math.PI / (pictureBox5.Width - 1);
                    int y = (int)((1 - Math.Sin(angle)) * (pictureBox5.Height - 1) / 2);

                    points[x] = new Point(x, y);
                }

                graphics.DrawLines(pen, points);
            }

            for (int x = 0; x < pictureBox4.Width; x++)
            {
                double angle = x * 4 * Math.PI / (pictureBox4.Width - 1);
                int y = (int)((1 - Math.Sin(angle)) * (pictureBox4.Height - 1) / 2);

                pixelBitmap.SetPixel(x, y, Color.Black);
            }

            pictureBox4.Image?.Dispose();
            pictureBox5.Image?.Dispose();

            pictureBox4.Image = pixelBitmap;
            pictureBox5.Image = lineBitmap;
        }

        private void DrawPerson()
        {
            Bitmap bitmap = new Bitmap(pictureBox6.Width, pictureBox6.Height);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Pen pen = new Pen(Color.Black, 3))
            {
                graphics.Clear(Color.White);

                int groundY = pictureBox6.Height - 40;
                int headY = groundY - 85;

                graphics.DrawLine(pen, 0, groundY, pictureBox6.Width, groundY);

                graphics.DrawEllipse(pen, personX - 10, headY - 10, 20, 20);
                graphics.DrawRectangle(pen, personX - 12, headY - 15, 24, 5);

                graphics.DrawLine(pen, personX, headY + 10, personX, groundY - 35);

                if (animationFrame == 0)
                {
                    graphics.DrawLine(pen, personX, groundY - 35, personX - 20 * direction, groundY);
                    graphics.DrawLine(pen, personX, groundY - 35, personX + 20 * direction, groundY);

                    graphics.DrawLine(pen, personX, headY + 20, personX + 25 * direction, headY + 40);
                    graphics.DrawLine(pen, personX, headY + 20, personX - 20 * direction, headY + 45);
                }
                else
                {
                    graphics.DrawLine(pen, personX, groundY - 35, personX, groundY);
                    graphics.DrawLine(pen, personX, groundY - 35, personX + 25 * direction, groundY - 10);

                    graphics.DrawLine(pen, personX, headY + 20, personX - 25 * direction, headY + 40);
                    graphics.DrawLine(pen, personX, headY + 20, personX + 20 * direction, headY + 45);
                }
            }

            pictureBox6.Image?.Dispose();
            pictureBox6.Image = bitmap;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            personX += 25 * direction;

            if (personX >= pictureBox6.Width - 35 || personX <= 35)
            {
                direction *= -1;
            }

            animationFrame = 1 - animationFrame;

            DrawPerson();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            timer1.Enabled = !timer1.Enabled;

            if (timer1.Enabled)
            {
                button7.Text = "Stop";
            }
            else
            {
                button7.Text = "Start";
            }

            DrawPerson();
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox7_MouseDown(object sender, MouseEventArgs e)
        {
            int width = random.Next(30, 100);
            int height = random.Next(30, 100);

            Color color = Color.FromArgb(
                random.Next(50, 256),
                random.Next(50, 256),
                random.Next(50, 256));

            System.Drawing.Drawing2D.HatchStyle hatchStyle = System.Drawing.Drawing2D.HatchStyle.Cross;

            if (radioButton9.Checked)
            {
                hatchStyle = System.Drawing.Drawing2D.HatchStyle.DiagonalCross;
            }
            else if (radioButton10.Checked)
            {
                hatchStyle = System.Drawing.Drawing2D.HatchStyle.Vertical;
            }

            using (Graphics graphics = Graphics.FromImage(brushBitmap))
            using (Pen pen = new Pen(Color.Black, 2))
            {
                System.Drawing.Drawing2D.CompositingMode mode = System.Drawing.Drawing2D.CompositingMode.SourceOver;

                graphics.CompositingMode = mode;

                Brush brush;

                if (radioButton7.Checked)
                {
                    brush = new SolidBrush(color);
                }
                else
                {
                    brush = new System.Drawing.Drawing2D.HatchBrush(hatchStyle, color, Color.White);
                }

                using (brush)
                {
                    Rectangle rectangle = new Rectangle(e.X, e.Y, width, height);

                    if (radioButton11.Checked)
                    {
                        pen.Color = Color.Black;
                    }
                    else if (radioButton12.Checked)
                    {
                        pen.Color = Color.Blue;
                    }
                    else if (radioButton13.Checked)
                    {
                        pen.Color = Color.Red;
                    }

                    if (radioButton3.Checked)
                    {
                        graphics.FillRectangle(brush, rectangle);
                        graphics.DrawRectangle(pen, rectangle);
                    }
                    else if (radioButton4.Checked)
                    {
                        graphics.FillEllipse(brush, rectangle);
                        graphics.DrawEllipse(pen, rectangle);
                    }
                    else if (radioButton5.Checked)
                    {
                        using (Font font = new Font("Arial", 14))
                        {
                            graphics.DrawString("Graphics Practice", font, brush, e.Location);
                        }
                    }
                    else if (radioButton6.Checked)
                    {
                        graphics.Clear(color);
                    }
                }
            }

            pictureBox7.Invalidate();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            using (Graphics graphics = Graphics.FromImage(brushBitmap))
            {
                graphics.Clear(Color.White);
            }

            pictureBox7.Invalidate();
        }
    }
}
