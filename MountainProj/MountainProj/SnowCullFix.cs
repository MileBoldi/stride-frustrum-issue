using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Stride.Core.Mathematics;
using Stride.Input;
using Stride.Engine;

namespace MountainProj;

public class SnowCullFix : StartupScript
{
    public Vector3 minPoint;
    public Vector3 maxPoint;
    public float radius;

    public override void Start()
    {
        Entity.Get<ModelComponent>().BoundingBox = new BoundingBox(minPoint,maxPoint);
        Entity.Get<ModelComponent>().BoundingSphere = new BoundingSphere(Entity.Transform.Position,radius);
    }
}
