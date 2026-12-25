using NiflySharp.Blocks;
using System.Linq;
using Xunit;

namespace NiflySharp.Test
{
    public class CloneShapeSameFileTests
    {
        [Fact(DisplayName = "Clone skinned shape in the same file with an unnamed node")]
        public void SameFile_UnnamedNode()
        {
            var nif = new NifFile();
            Assert.Equal(0, nif.Load("Assets/V20.2.0.7/12/100/Skinned.nif"));

            var srcShape = nif.FindBlockByName<INiShape>("cylinder_1");
            var srcBones = nif.GetBlock<INiSkin>(srcShape.SkinInstanceRef).Bones;
            nif.GetBlock<NiNode>(srcBones.Indices.First()).Children.AddBlockRef(nif.AddBlock(new NiNode { Name = new NiStringRef("") }));
            int nodeCount = nif.Blocks.OfType<NiNode>().Count();

            var clone = nif.CloneShape(srcShape, "cloned");

            Assert.Equal(srcBones.Indices, nif.GetBlock<INiSkin>(clone.SkinInstanceRef).Bones.Indices);
            Assert.Equal(nodeCount, nif.Blocks.OfType<NiNode>().Count());
        }
    }
}
