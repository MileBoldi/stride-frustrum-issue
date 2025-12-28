using Stride.Core;
using Stride.Engine;
using Stride.Graphics;
using Stride.Rendering;
using Stride.Rendering.Images;

namespace MountainProj
{

    [DataContract("ColorLookup")]
    public class LUTScript : ColorTransform
    {   
        public LUTScript() : base("ColorLookup")
        {
        }
        public Texture tex;
        public override void UpdateParameters(ColorTransformContext context)
        {
            
            Parameters.Set(ColorLookupKeys.lutTexture, tex);
            base.UpdateParameters(context);
        }
    }
}
