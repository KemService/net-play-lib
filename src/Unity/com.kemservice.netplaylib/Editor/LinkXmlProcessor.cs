using System.IO;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.UnityLinker;

namespace NetPlayLib.UnitySupport.Editor
{
    /// <summary>Hands the package's link.xml to the linker: Unity does not pick one up from a package.</summary>
    internal sealed class LinkXmlProcessor : IUnityLinkerProcessor
    {
        #region Fields

        public int callbackOrder => 0;

        #endregion

        #region Linking

        public string GenerateAdditionalLinkXmlFile(BuildReport report, UnityLinkerBuildPipelineData data) =>
            Path.GetFullPath("Packages/com.kemservice.netplaylib/link.xml");

        #endregion
    }
}
