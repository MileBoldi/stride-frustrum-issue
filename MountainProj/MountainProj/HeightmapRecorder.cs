using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;
using Stride.Physics;
using System.Drawing;
using System.Drawing.Imaging;

namespace MountainProj;

public class HeightmapRecorder : SyncScript
{
    public float X_Length;
    public float Z_Length;
    public float Unit_per_ray;
    Simulation _sim;
    bool done = false;
    public float maxSlope;
    void generateMap()
    {
        Bitmap depth = new Bitmap((int)MathF.Ceiling(X_Length/Unit_per_ray), (int)MathF.Ceiling(Z_Length / Unit_per_ray));
        int i = 0;
        while (i < depth.Width)
        {
            int n = 0;
            while (n < depth.Height)
            {
                Vector3 from = new Vector3((((float)i)*Unit_per_ray)+Entity.Transform.Position.X,1000, (((float)n) * Unit_per_ray) + Entity.Transform.Position.Z);
                Vector3 to = new Vector3((((float)i) * Unit_per_ray) + Entity.Transform.Position.X, -1000, (((float)n) * Unit_per_ray) + Entity.Transform.Position.Z);
                HitResult hit = _sim.Raycast(from,to);
                if (hit.Succeeded)
                {
                    float a = MathF.Sqrt(hit.Normal.X * hit.Normal.X + hit.Normal.Z * hit.Normal.Z);
                    float ang = MathF.Atan(hit.Normal.Y / a) * 57.2957798f;
                    if (90-ang <= maxSlope || a == 0)
                    {
                        int u = (int)MathF.Ceiling(hit.Point.Y * 100);
                        u = u | (1 << 31);
                        depth.SetPixel(i, n, System.Drawing.Color.FromArgb(u));
                    } else
                    {
                        depth.SetPixel(i, n, System.Drawing.Color.Black);
                    }
                }
                else 
                {
                    depth.SetPixel(i, n,System.Drawing.Color.Black);
                }
                n++;
            }
            i++;
        }
        depth.RotateFlip(RotateFlipType.Rotate270FlipNone);
        depth.Save("C:/heightmap.bmp", ImageFormat.Bmp);
        depth.Dispose();
        done = true;
    }

    public override void Start()
    {
        _sim = Entity.Get<RigidbodyComponent>().Simulation;
    }

    public override void Update()
    {
        if (Input.IsKeyDown(Keys.RightShift))
        {
            generateMap();
        }
        DebugText.Print(done.ToString(), new Int2(10, 10));
    }
}
