using System.Drawing;
using System.Windows.Forms;

namespace Lab4
{
    public class MyEditor
    {
        private const int MaxShapes = 104;
        private readonly Shape[] shapes = new Shape[MaxShapes];
        private int shapeCount = 0;

        private Shape? currentShape = null;
        private Func<Shape>? shapeFactory = null;
        private bool isDrawing = false;

        public void Start(Func<Shape> factory)
        {
            shapeFactory = factory;
        }

        public void OnLBdown(int x, int y)
        {
            if (shapeFactory == null) return;

            if (shapeCount >= MaxShapes)
            {
                MessageBox.Show("Досягнуто ліміт масиву у 104 об'єкти!", "Попередження");
                return;
            }

            isDrawing = true;
            currentShape = shapeFactory();
            currentShape.SetCoords(x, y, x, y);
        }

        public void OnMouseMove(int x, int y, Control canvas)
        {
            if (isDrawing && currentShape != null)
            {
                currentShape.X2 = x;
                currentShape.Y2 = y;
                canvas.Invalidate();
            }
        }

        public void OnLBup(int x, int y, Control canvas)
        {
            if (isDrawing && currentShape != null)
            {
                currentShape.X2 = x;
                currentShape.Y2 = y;

                if (shapeCount < MaxShapes)
                {
                    shapes[shapeCount] = currentShape;
                    shapeCount++;
                }

                currentShape = null;
                isDrawing = false;
                canvas.Invalidate();
            }
        }

        public void OnPaint(Graphics g)
        {
            for (int i = 0; i < shapeCount; i++)
            {
                shapes[i].Show(g, false);
            }

            if (isDrawing && currentShape != null)
            {
                currentShape.Show(g, true);
            }
        }
    }
}