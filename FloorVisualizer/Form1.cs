using Newtonsoft.Json;

namespace FloorVisualizer
{
    public partial class Form1 : Form
    {
        List<LootLocation> dataPotD = new List<LootLocation>();
        List<LootLocation> dataHoH = new List<LootLocation>();
        Graphics g;
        Pen pen = new Pen(Color.Black);
        Pen pen2 = new Pen(Color.Red);

        string FileNamePotD = "dataPotD.json";
        string FileNameHoH = "dataHoH.json";

        bool show561 = true;
        bool show562 = true;

        private static ushort[] PotDAreas = new ushort[]
        {
            561,562,563,564,565,593,594,595,596,597,598,599,600,601,602,603,604,605,606,607 //PotD
        };
        private static ushort[] HoHAreas = new ushort[]
        {
            770, 771, 772, 773, 774, 775, 782, 783, 784, 785
        };

        public Form1()
        {
            InitializeComponent();
            g = panel1.CreateGraphics();
            GetData();
        }

        private async void GetData()
        {
            dataPotD = await LoadData(FileNamePotD, PotDAreas);
            dataHoH = await LoadData(FileNameHoH, HoHAreas);

            panel1.Refresh();
        }

        private async Task<List<LootLocation>> LoadData(string FileName, ushort[] zones)
        {
            List<LootLocation> output = new List<LootLocation>();
            if (File.Exists(FileName))
            {
                output = JsonConvert.DeserializeObject<List<LootLocation>>(File.ReadAllText(FileName))!;
            }
            else
            {
                foreach (var area in zones)
                {
                    output.AddRange(await Database.GetDataForZone(area));
                }
                File.WriteAllText(FileName, JsonConvert.SerializeObject(output));
            }
            return output;
        }

        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            label1.Text = $"Mouse location: X{FixPointForMouse(e.X)}, Z{FixPointForMouse(e.Y)}";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            g.DrawRectangle(pen, 0, 500, panel1.Width, 1);
            g.DrawRectangle(pen, 500, 0, 1, panel1.Height);

            if(show561)
            foreach (var point in dataPotD)
            {
                g.DrawRectangle(pen, FixPointForDisplay(point.X), FixPointForDisplay(point.Z), 1, 1);
            }

            if(show562)
            foreach (var point in dataHoH)
            {
                g.DrawRectangle(pen2, FixPointForDisplay(point.X), FixPointForDisplay(point.Z), 1, 1);
            }
        }

        private float FixPointForDisplay(float coord) => (coord < 0) ? coord + 600F : coord + 400F;
        private float FixPointForMouse(float coord) => coord - 500 + (coord < 0 ? -100 : 100);

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            show561 = checkBox1.Checked;
            panel1.Refresh();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            show562 = checkBox2.Checked;
            panel1.Refresh();
        }
    }
}