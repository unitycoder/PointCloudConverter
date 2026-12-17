using PointCloudConverter.Structs;
using SharpNeatLib.Maths;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Reflection;

namespace PointCloudConverter
{
    public static class Tools
    {
        public static Random rnd = new Random(seed);
        public static FastRandom frnd = new FastRandom(seed);

        static int seed = Guid.NewGuid().GetHashCode();

        public static void ResetRandom()
        {
            rnd = new Random(seed);
            frnd = new FastRandom(seed);
            //Log.WriteLine("new random seed: "+seed);
        }

        public static void SetRandomSeed(int newSeed)
        {
            seed = newSeed;
            rnd = new Random(newSeed);
        }

        // force comma as decimal separator
        public static void ForceDotCultureSeparator()
        {
            string CultureName = Thread.CurrentThread.CurrentCulture.Name;
            CultureInfo ci = new CultureInfo(CultureName);
            if (ci.NumberFormat.NumberDecimalSeparator != ".")
            {
                ci.NumberFormat.NumberDecimalSeparator = ".";
                Thread.CurrentThread.CurrentCulture = ci;
            }
        }

        // this fixes dll reading from lib folder (so they dont clutter root folder) and no need exe.config file https://stackoverflow.com/a/10600034/5452781
        public static void FixDLLFoldersAndConfig(string rootFolder)
        {
            AppDomain.CurrentDomain.AssemblyResolve += (sender, bArgs) =>
            {
                string assemblyName = new AssemblyName(bArgs.Name).Name;
                if (assemblyName.EndsWith(".resources")) return null;
                string dllName = assemblyName + ".dll";
                return Assembly.LoadFrom(Path.Combine(rootFolder, "lib" + Path.DirectorySeparatorChar + dllName));
            };
        }


        // https://stackoverflow.com/a/48000498/5452781
        public static string HumanReadableCount(long num)
        {
            if (num > 999999999 || num < -999999999)
            {
                return num.ToString("0,,,.###B", CultureInfo.InvariantCulture);
            }
            else
                if (num > 999999 || num < -999999)
                {
                    return num.ToString("0,,.##M", CultureInfo.InvariantCulture);
                }
                else
                    if (num > 999 || num < -999)
                    {
                        return num.ToString("0,.#K", CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        return num.ToString(CultureInfo.InvariantCulture);
                    }
        }

        // https://stackoverflow.com/a/4975942/5452781
        public static String HumanReadableFileSize(long byteCount)
        {
            string[] suf = { "B", "KB", "MB", "GB", "TB", "PB", "EB" }; //Longs run out around EB
            if (byteCount == 0)
                return "0" + suf[0];
            long bytes = Math.Abs(byteCount);
            int place = Convert.ToInt32(Math.Floor(Math.Log(bytes, 1024)));
            double num = Math.Round(bytes / Math.Pow(1024, place), 1);
            return (Math.Sign(byteCount) * num).ToString() + suf[place];
        }

        public static float SuperPacker(float color, float coord, float range)
        {
            float truncated = (float)Math.Truncate(coord * range);
            return truncated + color;
        }

        public static Vector2 SuperUnpacker(float f, float GridSizeAndPackMagic)
        {
            return new Vector2((float)(f - Math.Floor(f)), (float)(Math.Floor(f) / GridSizeAndPackMagic));
        }

        //public static int PackInt2Int(int a, int b)
        //{
        //    int a2 = a << 8;
        //    int b2 = b & 0x000000FF;
        //    return a2 | b2;
        //}

        //public static void Unpack2Ints(int packed, out int a, out int b)
        //{
        //    a = packed >> 8;
        //    b = packed & 0x000000FF;
        //}

        //public static Vector3 SuperUnpacker2(float f, float GridSizeAndPackMagic)
        //{
        //    //float i = f / 16581375f;
        //    float i = f / 64000f;
        //    return new Vector3((float)(i - Math.Floor(i)), (float)(Math.Floor(i) / GridSizeAndPackMagic), i);
        //}

        //// https://aras-p.info/blog/2009/07/30/encoding-floats-to-rgba-the-final/
        //public static float SuperPacker4(float a, float b, float c, float d)
        //{
        //    return Dot(a, b, c, d, 1.0f, 1 / 255.0f, 1 / 65025.0f, 1 / 16581375.0f);
        //}

        //public static float SuperPacker3(float a, float b, float c)
        //{
        //    return Dot(a, b, c, 1.0f, 1 / 255.0f, 1 / 65025.0f);
        //}

        //static float Dot(float ax, float ay, float az, float aw, float bx, float by, float bz, float bw)
        //{
        //    return (ax * bx + ay * by + az * bz + aw * bw);
        //}

        //static float Dot(float ax, float ay, float az, float bx, float by, float bz)
        //{
        //    return (ax * bx + ay * by + az * bz);
        //}

        //public static void ShuffleInPlace(params IList[] arrays)
        //{
        //    //ResetRandom();

        //    // Assume all lists are the same length
        //    if (arrays.Length == 0 || arrays[0] == null)
        //        return;

        //    int count = arrays[0].Count;

        //    for (int i = count - 1; i > 0; i--)
        //    {
        //        int rand = frnd.Next(0, i + 1);

        //        foreach (var list in arrays)
        //        {
        //            if (list == null || list.Count <= i || list.Count <= rand)
        //                continue;

        //            object temp = list[i];
        //            list[i] = list[rand];
        //            list[rand] = temp;
        //        }
        //    }
        //}

        private static readonly ThreadLocal<Random> threadRand = new(() => new Random());

        public static void ShufflePointAttributes(int count,
            List<float> x, List<float> y, List<float> z,
            List<float>? r = null, List<float>? g = null, List<float>? b = null,
            List<ushort>? intensity = null,
            List<byte>? classification = null,
            List<double>? time = null)
        {
            var rand = threadRand.Value!;
            for (int i = count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);

                // Swap X/Y/Z
                (x[i], x[j]) = (x[j], x[i]);
                (y[i], y[j]) = (y[j], y[i]);
                (z[i], z[j]) = (z[j], z[i]);

                // RGB
                if (r != null) (r[i], r[j]) = (r[j], r[i]);
                if (g != null) (g[i], g[j]) = (g[j], g[i]);
                if (b != null) (b[i], b[j]) = (b[j], b[i]);

                // Intensity
                if (intensity != null) (intensity[i], intensity[j]) = (intensity[j], intensity[i]);

                // Classification
                if (classification != null) (classification[i], classification[j]) = (classification[j], classification[i]);

                // Time
                if (time != null) (time[i], time[j]) = (time[j], time[i]);
            }
        }

        public static void OpenExplorer(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            var outputFolder = Path.GetDirectoryName(path);

            string folderToOpen = outputFolder;
            while (!string.IsNullOrWhiteSpace(folderToOpen) && !Directory.Exists(folderToOpen))
            {
                folderToOpen = Path.GetDirectoryName(folderToOpen);
            }

            if (string.IsNullOrWhiteSpace(folderToOpen))
            {
                folderToOpen = Environment.CurrentDirectory;
            }

            if (!Directory.Exists(folderToOpen))
            {
                return;
            }

            Process.Start(new ProcessStartInfo("explorer.exe", folderToOpen));
        }

        //public static void Shuffle(ref List<float> array)
        //{
        //    ResetRandom();
        //    int index = array.Count;
        //    while (index > 1)
        //    {
        //        int rand = frnd.Next(0, index--);
        //        (array[index], array[rand]) = (array[rand], array[index]);
        //    }
        //}

        //public static void Shuffle(ref List<byte> array)
        //{
        //    ResetRandom();
        //    int index = array.Count;
        //    while (index > 1)
        //    {
        //        int rand = frnd.Next(0, index--);
        //        (array[index], array[rand]) = (array[rand], array[index]);
        //    }
        //}

        //public static void Shuffle(ref List<double> array)
        //{
        //    ResetRandom();
        //    int index = array.Count;
        //    while (index > 1)
        //    {
        //        int rand = frnd.Next(0, index--);
        //        (array[index], array[rand]) = (array[rand], array[index]);
        //    }
        //}



        //// x,y,z,r,g,b
        //public static void Shuffle(ref List<float> x, ref List<float> y, ref List<float> z, ref List<float> r, ref List<float> g, ref List<float> b)
        //{
        //    int index = x.Count;
        //    while (index > 1)
        //    {
        //        //int rand = rnd.Next(index--);
        //        int rand = frnd.Next(0, index--);

        //        // Swap using tuple assignment
        //        (x[index], x[rand]) = (x[rand], x[index]);
        //        (y[index], y[rand]) = (y[rand], y[index]);
        //        (z[index], z[rand]) = (z[rand], z[index]);
        //        (r[index], r[rand]) = (r[rand], r[index]);
        //        (g[index], g[rand]) = (g[rand], g[index]);
        //        (b[index], b[rand]) = (b[rand], b[index]);
        //    }
        //}

        //// x,y,z,r,g,b,i,t,c
        //public static void Shuffle(ref List<float> x, ref List<float> y, ref List<float> z, ref List<float> r, ref List<float> g, ref List<float> b, ref List<float> i, ref List<double> t, ref List<float> c)
        //{
        //    int index = x.Count;
        //    while (index > 1)
        //    {
        //        //int rand = rnd.Next(index--);
        //        int rand = frnd.Next(0, index--);

        //        (x[index], x[rand]) = (x[rand], x[index]);
        //        (y[index], y[rand]) = (y[rand], y[index]);
        //        (z[index], z[rand]) = (z[rand], z[index]);
        //        (r[index], r[rand]) = (r[rand], r[index]);
        //        (g[index], g[rand]) = (g[rand], g[index]);
        //        (b[index], b[rand]) = (b[rand], b[index]);
        //        (i[index], i[rand]) = (i[rand], i[index]);
        //        (c[index], c[rand]) = (c[rand], c[index]);
        //    }
        //}

        //// x,y,z,r,g,b,i,c
        //public static void Shuffle(ref List<float> x, ref List<float> y, ref List<float> z, ref List<float> r, ref List<float> g, ref List<float> b, ref List<float> i, ref List<float> c)
        //{
        //    int index = x.Count;
        //    while (index > 1)
        //    {
        //        //int rand = rnd.Next(index--);
        //        int rand = frnd.Next(0, index--);
        //        (x[index], x[rand]) = (x[rand], x[index]);
        //        (y[index], y[rand]) = (y[rand], y[index]);
        //        (z[index], z[rand]) = (z[rand], z[index]);
        //        (r[index], r[rand]) = (r[rand], r[index]);
        //        (g[index], g[rand]) = (g[rand], g[index]);
        //        (b[index], b[rand]) = (b[rand], b[index]);
        //        (i[index], i[rand]) = (i[rand], i[index]);
        //        (c[index], c[rand]) = (c[rand], c[index]);
        //    }
        //}

        //// x,y,z,r,g,b,i
        //public static void Shuffle(ref List<float> x, ref List<float> y, ref List<float> z, ref List<float> r, ref List<float> g, ref List<float> b, ref List<float> i)
        //{
        //    int index = x.Count;
        //    while (index > 1)
        //    {
        //        //int rand = rnd.Next(index--);
        //        int rand = frnd.Next(0, index--);


        //        // Swap using tuple assignment
        //        (x[index], x[rand]) = (x[rand], x[index]);
        //        (y[index], y[rand]) = (y[rand], y[index]);
        //        (z[index], z[rand]) = (z[rand], z[index]);
        //        (r[index], r[rand]) = (r[rand], r[index]);
        //        (g[index], g[rand]) = (g[rand], g[index]);
        //        (b[index], b[rand]) = (b[rand], b[index]);
        //        (i[index], i[rand]) = (i[rand], i[index]);
        //    }
        //}

        //// x,y,z,r,g,b,i,t
        //public static void Shuffle(ref List<float> x, ref List<float> y, ref List<float> z, ref List<float> r, ref List<float> g, ref List<float> b, ref List<float> i, ref List<double> t)
        //{
        //    int index = x.Count;
        //    while (index > 1)
        //    {
        //        //int rand = rnd.Next(index--);
        //        int rand = frnd.Next(0, index--);

        //        // Swap using tuple assignment
        //        (x[index], x[rand]) = (x[rand], x[index]);
        //        (y[index], y[rand]) = (y[rand], y[index]);
        //        (z[index], z[rand]) = (z[rand], z[index]);
        //        (r[index], r[rand]) = (r[rand], r[index]);
        //        (g[index], g[rand]) = (g[rand], g[index]);
        //        (b[index], b[rand]) = (b[rand], b[index]);
        //        (i[index], i[rand]) = (i[rand], i[index]);

        //        // Handle double separately since it's a different type
        //        (t[index], t[rand]) = (t[rand], t[index]);
        //    }
        //}

        //// x,y,z,r,g,b,t
        //public static void Shuffle(ref List<float> x, ref List<float> y, ref List<float> z, ref List<float> r, ref List<float> g, ref List<float> b, ref List<double> t)
        //{
        //    int index = x.Count;

        //    while (index > 1)
        //    {
        //        //int rand = rnd.Next(index--);
        //        int rand = frnd.Next(0, index--);

        //        // Swapping using tuples
        //        (x[index], x[rand]) = (x[rand], x[index]);
        //        (y[index], y[rand]) = (y[rand], y[index]);
        //        (z[index], z[rand]) = (z[rand], z[index]);
        //        (r[index], r[rand]) = (r[rand], r[index]);
        //        (g[index], g[rand]) = (g[rand], g[index]);
        //        (b[index], b[rand]) = (b[rand], b[index]);
        //        (t[index], t[rand]) = (t[rand], t[index]);
        //    }
        //}

        // https://stackoverflow.com/a/110570/5452781
        public static void ShuffleXYZ(ref float[] array1)
        {
            int n = array1.Length;
            int maxVal = array1.Length / 3; // xyz key

            while (n > 3)
            {
                //int k = rnd.Next(maxVal) * 3; // multiples of 3 only
                int k = frnd.Next(0, maxVal) * 3; // multiples of 3 only
                n -= 3;

                // Swap X, Y, Z using tuple assignment
                (array1[n], array1[k]) = (array1[k], array1[n]);
                (array1[n + 1], array1[k + 1]) = (array1[k + 1], array1[n + 1]);
                (array1[n + 2], array1[k + 2]) = (array1[k + 2], array1[n + 2]);
            }
        }


        public static int ParseInt(string s)
        {
            int f = 0;
            s = s.Replace(",", ".");
            int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out f);
            return f;
        }

        public static float ParseFloat(string s)
        {
            float f = 0;
            s = s.Replace(",", ".");
            float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out f);
            return f;
        }

        public static float SRGBToLinear(float c)
        {
            return c <= 0.04045f ? c / 12.92f : MathF.Pow((c + 0.055f) / 1.055f, 2.4f);
        }


        public static void PrintHelpAndExit(char argSeparator, bool waitEnter = false)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("Converts LAS/LAZ, PLY and E57 point clouds for UnityCoder PointCloud Viewer (v2 .ucpc; v3 .pcroot + .pct tiles).");
            Console.WriteLine("More info: https://github.com/unitycoder/UnityPointCloudViewer");
            Console.WriteLine("Usage: LasConverter.exe -input" + argSeparator + "yourfile.laz [options]");
            Console.WriteLine("Boolean arguments accept true or false. Values shown are examples.");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("");
            Console.WriteLine("--- Input and output ---");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-input" + argSeparator + "yourfile.laz\tInput file or folder (relative or absolute path). For folders, specify the import format first. Required.");
            Console.WriteLine("-importformat" + argSeparator + "las\tInput format: LAS/LAZ, PLY or E57. Either las or laz selects the LAS/LAZ reader. Default: LAS/LAZ.");
            Console.WriteLine("-exportformat" + argSeparator + "ucpc\tOutput format: UCPC (v2), PCROOT (v3), or a supported format provided by an installed writer plugin. Default: UCPC (v2).");
            Console.WriteLine("-output" + argSeparator + "yourfile.ucpc\tOutput filename or existing folder, depending on the format. For PCROOT, use an explicit output filename, e.g. cloud.pcroot. Default: Same folder as input for single-file UCPC.");
            Console.WriteLine("-maxfiles" + argSeparator + "10\tProcess at most this many input files. Values of 0 or less mean no limit. Default: All files.");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("");
            Console.WriteLine("--- Position and coordinate settings ---");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-offset" + argSeparator + "true\tAutomatically offset coordinates near the origin. Use false to disable, or specify an explicit origin as X,Y,Z (e.g. 10,-123,0). Default: true.");
            Console.WriteLine("-offsetmode" + argSeparator + "min\tAuto-offset mode: min uses the minimum bounds across all input clouds; legacy uses the first cloud minimum bounds. Default: min.");
            Console.WriteLine("-scale" + argSeparator + "0.1\tScale XYZ coordinates by a positive factor. Default: Off.");
            Console.WriteLine("-swap" + argSeparator + "true\tSwap Y and Z axes (Unity uses Y as up). Default: true.");
            Console.WriteLine("-invertx" + argSeparator + "true\tInvert the X axis.");
            Console.WriteLine("-invertz" + argSeparator + "true\tInvert the Z axis.");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("");
            Console.WriteLine("--- Colors and classification ---");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-rgb" + argSeparator + "true\tImport RGB colors. Default: true.");
            Console.WriteLine("-intensity" + argSeparator + "false\tImport intensity data (can be used as grayscale color). Default: false.");
            Console.WriteLine("-classification" + argSeparator + "false\tImport classification data. Default: false.");
            Console.WriteLine("-customintensityrange" + argSeparator + "false\tUse the 0-65535 intensity range instead of 0-255. Cannot be combined with detectintensityrange=true. Default: false.");
            Console.WriteLine("-detectintensityrange" + argSeparator + "true\tAutomatically detect the intensity range. Cannot be combined with customintensityrange=true.");
            Console.WriteLine("-srgb" + argSeparator + "false\tConvert source sRGB colors to linear RGB. Try enabling if colors look too bright. Default: false.");
            Console.WriteLine("-pack" + argSeparator + "true\tPack color data for the compatible packed viewer shader. May reduce position and color precision. PLY does not support packing. Default: false.");
            Console.WriteLine("-packmagic" + argSeparator + "64\tPacking adjustment value (integer, minimum 1). Adjust if packed data has precision issues. Default: 64.");
            Console.WriteLine("-classstats" + argSeparator + "true\tGather classification statistics per tile. Requires LAS/LAZ input, PCROOT output and classification=true.");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("");
            Console.WriteLine("--- Tiling (v3 PCROOT) ---");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-gridsize" + argSeparator + "5\tTile size in meters; minimum 0.01. Sizes below 1 meter have not been extensively tested. Default: 5.");
            Console.WriteLine("-minpoints" + argSeparator + "1000\tDiscard tiles with fewer points than this integer (minimum 1). Default: 1000.");
            Console.WriteLine("-usegrid" + argSeparator + "true\tSplit into grid tiles. Required for PCROOT; automatically enabled for this format even if set to false. Default: Enabled for PCROOT.");
            Console.WriteLine("-averagetimestamp" + argSeparator + "false\tCalculate the average timestamp for each tile. Default: false.");
            Console.WriteLine("-checkoverlap" + argSeparator + "false\tCalculate overlapping tiles. Default: false.");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("");
            Console.WriteLine("--- Point selection and ordering ---");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("-limit" + argSeparator + "10000\tLimit the number of points read (positive integer). Default: Off.");
            Console.WriteLine("-skip" + argSeparator + "2\tSkip every Nth point (integer N >= 2). Cannot be combined with keep. Default: Off.");
            Console.WriteLine("-keep" + argSeparator + "10\tKeep only every Nth point (integer N >= 2). Cannot be combined with skip. Default: Off.");
            Console.WriteLine("-filter" + argSeparator + "0.1\tKeep the first point in each world-grid cell of the specified positive size (Unity units). Default: Off.");
            Console.WriteLine("-randomize" + argSeparator + "true\tRandomize point order for dynamic resolution in the viewer. Recommended for v3; false is also accepted. Default: true.");
            Console.WriteLine("-seed" + argSeparator + "42\tSet the integer random seed. Default: Random seed.");

            Console.ForegroundColor = ConsoleColor.Green;
        }

        // lookuptable: converts byte 0-255 into float 0-1f
        public static float[] LUT255 = new float[] { 0f, 0.00392156862745098f, 0.00784313725490196f, 0.011764705882352941f, 0.01568627450980392f, 0.0196078431372549f, 0.023529411764705882f, 0.027450980392156862f, 0.03137254901960784f, 0.03529411764705882f, 0.0392156862745098f, 0.043137254901960784f, 0.047058823529411764f, 0.050980392156862744f, 0.054901960784313725f, 0.058823529411764705f, 0.06274509803921569f, 0.06666666666666667f, 0.07058823529411765f, 0.07450980392156863f, 0.0784313725490196f, 0.08235294117647059f, 0.08627450980392157f, 0.09019607843137255f, 0.09411764705882353f, 0.09803921568627451f, 0.10196078431372549f, 0.10588235294117647f, 0.10980392156862745f, 0.11372549019607843f, 0.11764705882352941f, 0.12156862745098039f, 0.12549019607843137f, 0.12941176470588237f, 0.13333333333333333f, 0.13725490196078433f, 0.1411764705882353f, 0.1450980392156863f, 0.14901960784313725f, 0.15294117647058825f, 0.1568627450980392f, 0.1607843137254902f, 0.16470588235294117f, 0.16862745098039217f, 0.17254901960784313f, 0.17647058823529413f, 0.1803921568627451f, 0.1843137254901961f, 0.18823529411764706f, 0.19215686274509805f, 0.19607843137254902f, 0.2f, 0.20392156862745098f, 0.20784313725490197f, 0.21176470588235294f, 0.21568627450980393f, 0.2196078431372549f, 0.2235294117647059f, 0.22745098039215686f, 0.23137254901960785f, 0.23529411764705882f, 0.23921568627450981f, 0.24313725490196078f, 0.24705882352941178f, 0.25098039215686274f, 0.2549019607843137f, 0.25882352941176473f, 0.2627450980392157f, 0.26666666666666666f, 0.27058823529411763f, 0.27450980392156865f, 0.2784313725490196f, 0.2823529411764706f, 0.28627450980392155f, 0.2901960784313726f, 0.29411764705882354f, 0.2980392156862745f, 0.30196078431372547f, 0.3058823529411765f, 0.30980392156862746f, 0.3137254901960784f, 0.3176470588235294f, 0.3215686274509804f, 0.3254901960784314f, 0.32941176470588235f, 0.3333333333333333f, 0.33725490196078434f, 0.3411764705882353f, 0.34509803921568627f, 0.34901960784313724f, 0.35294117647058826f, 0.3568627450980392f, 0.3607843137254902f, 0.36470588235294116f, 0.3686274509803922f, 0.37254901960784315f, 0.3764705882352941f, 0.3803921568627451f, 0.3843137254901961f, 0.38823529411764707f, 0.39215686274509803f, 0.396078431372549f, 0.4f, 0.403921568627451f, 0.40784313725490196f, 0.4117647058823529f, 0.41568627450980394f, 0.4196078431372549f, 0.4235294117647059f, 0.42745098039215684f, 0.43137254901960786f, 0.43529411764705883f, 0.4392156862745098f, 0.44313725490196076f, 0.4470588235294118f, 0.45098039215686275f, 0.4549019607843137f, 0.4588235294117647f, 0.4627450980392157f, 0.4666666666666667f, 0.47058823529411764f, 0.4745098039215686f, 0.47843137254901963f, 0.4823529411764706f, 0.48627450980392156f, 0.49019607843137253f, 0.49411764705882355f, 0.4980392156862745f, 0.5019607843137255f, 0.5058823529411764f, 0.5098039215686274f, 0.5137254901960784f, 0.5176470588235295f, 0.5215686274509804f, 0.5254901960784314f, 0.5294117647058824f, 0.5333333333333333f, 0.5372549019607843f, 0.5411764705882353f, 0.5450980392156862f, 0.5490196078431373f, 0.5529411764705883f, 0.5568627450980392f, 0.5607843137254902f, 0.5647058823529412f, 0.5686274509803921f, 0.5725490196078431f, 0.5764705882352941f, 0.5803921568627451f, 0.5843137254901961f, 0.5882352941176471f, 0.592156862745098f, 0.596078431372549f, 0.6f, 0.6039215686274509f, 0.6078431372549019f, 0.611764705882353f, 0.615686274509804f, 0.6196078431372549f, 0.6235294117647059f, 0.6274509803921569f, 0.6313725490196078f, 0.6352941176470588f, 0.6392156862745098f, 0.6431372549019608f, 0.6470588235294118f, 0.6509803921568628f, 0.6549019607843137f, 0.6588235294117647f, 0.6627450980392157f, 0.6666666666666666f, 0.6705882352941176f, 0.6745098039215687f, 0.6784313725490196f, 0.6823529411764706f, 0.6862745098039216f, 0.6901960784313725f, 0.6941176470588235f, 0.6980392156862745f, 0.7019607843137254f, 0.7058823529411765f, 0.7098039215686275f, 0.7137254901960784f, 0.7176470588235294f, 0.7215686274509804f, 0.7254901960784313f, 0.7294117647058823f, 0.7333333333333333f, 0.7372549019607844f, 0.7411764705882353f, 0.7450980392156863f, 0.7490196078431373f, 0.7529411764705882f, 0.7568627450980392f, 0.7607843137254902f, 0.7647058823529411f, 0.7686274509803922f, 0.7725490196078432f, 0.7764705882352941f, 0.7803921568627451f, 0.7843137254901961f, 0.788235294117647f, 0.792156862745098f, 0.796078431372549f, 0.8f, 0.803921568627451f, 0.807843137254902f, 0.8117647058823529f, 0.8156862745098039f, 0.8196078431372549f, 0.8235294117647058f, 0.8274509803921568f, 0.8313725490196079f, 0.8352941176470589f, 0.8392156862745098f, 0.8431372549019608f, 0.8470588235294118f, 0.8509803921568627f, 0.8549019607843137f, 0.8588235294117647f, 0.8627450980392157f, 0.8666666666666667f, 0.8705882352941177f, 0.8745098039215686f, 0.8784313725490196f, 0.8823529411764706f, 0.8862745098039215f, 0.8901960784313725f, 0.8941176470588236f, 0.8980392156862745f, 0.9019607843137255f, 0.9058823529411765f, 0.9098039215686274f, 0.9137254901960784f, 0.9176470588235294f, 0.9215686274509803f, 0.9254901960784314f, 0.9294117647058824f, 0.9333333333333333f, 0.9372549019607843f, 0.9411764705882353f, 0.9450980392156862f, 0.9490196078431372f, 0.9529411764705882f, 0.9568627450980393f, 0.9607843137254902f, 0.9647058823529412f, 0.9686274509803922f, 0.9725490196078431f, 0.9764705882352941f, 0.9803921568627451f, 0.984313725490196f, 0.9882352941176471f, 0.9921568627450981f, 0.996078431372549f, 1f };
    }
}
