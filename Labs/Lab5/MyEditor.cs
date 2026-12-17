using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab5
{
    public sealed class MyEditor
    {
        private static readonly Lazy<MyEditor> _instance = new Lazy<MyEditor>(() => new MyEditor());
        public static MyEditor Instance => _instance.Value;

        private const int MaxShapes = 104;
        private readonly Shape[] shapes = new Shape[MaxShapes];
        private int shapeCount = 0;
        private int selectedIndex = -1;

        private Shape? currentShape = null;
        private Func<Shape>? shapeFactory = null;
        private bool isDrawing = false;

        public event Action<string, int, int, int, int>? ShapeAdded;
        public event Action? ShapesCleared;

        private MyEditor() { }

        public void Start(Func<Shape> factory)
        {
            shapeFactory = factory;
        }

        public void SelectByIndex(int index, Control canvas)
        {
            selectedIndex = index;
            canvas.Invalidate();
        }

        public void DeleteByIndex(int index, Control canvas)
        {
            if (index < 0 || index >= shapeCount) return;

            for (int i = index; i < shapeCount - 1; i++)
            {
                shapes[i] = shapes[i + 1];
            }
            shapes[shapeCount - 1] = null!;
            shapeCount--;

            if (selectedIndex == index) selectedIndex = -1;
            else if (selectedIndex > index) selectedIndex--;

            canvas.Invalidate();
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
                    ShapeAdded?.Invoke(currentShape.Name, currentShape.X1, currentShape.Y1, currentShape.X2, currentShape.Y2);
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
                shapes[i].Show(g, false, i == selectedIndex);
            }

            if (isDrawing && currentShape != null)
            {
                currentShape.Show(g, true, false);
            }
        }

        public void SaveToFile(string path)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                for (int i = 0; i < shapeCount; i++)
                {
                    sw.WriteLine(shapes[i].Serialize());
                }
            }
        }

        public void LoadFromFile(string path, Control canvas)
        {
            if (!File.Exists(path)) return;

            shapeCount = 0;
            selectedIndex = -1;
            ShapesCleared?.Invoke();

            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (shapeCount >= MaxShapes) break;

                Shape? s = Shape.Deserialize(line);
                if (s != null)
                {
                    shapes[shapeCount] = s;
                    shapeCount++;
                    ShapeAdded?.Invoke(s.Name, s.X1, s.Y1, s.X2, s.Y2);
                }
            }

            canvas.Invalidate();
        }

        public void SyncTable(MyTableForm table)
        {
            table.ClearRows();
            for (int i = 0; i < shapeCount; i++)
            {
                Shape s = shapes[i];
                table.AddRow(s.Name, s.X1, s.Y1, s.X2, s.Y2);
            }
        }
    }
}