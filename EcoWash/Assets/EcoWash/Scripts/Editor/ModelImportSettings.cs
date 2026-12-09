using UnityEditor;

namespace EcoWash.EditorTools
{
    /// <summary>
    /// Import rules for machine and hangar FBX files:
    ///  * machines stay CPU-readable (GrimeSurface rasterises their UVs at runtime)
    ///  * normals are recalculated with a hard-edge angle so bevels read crisply
    ///  * imported mechs keep their material slots and normals for textured prefabs
    /// </summary>
    public class ModelImportSettings : AssetPostprocessor
    {
        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith("Assets/EcoWash/Models/")) return;
            var mi = (ModelImporter)assetImporter;
            bool machine = assetPath.Contains("/Machines/");
            bool textured = assetPath.Contains("/Machines/Imported/");
            mi.isReadable = machine;
            mi.importNormals = textured ? ModelImporterNormals.Import : ModelImporterNormals.Calculate;
            mi.normalSmoothingAngle = 40f;
            mi.importTangents = textured ? ModelImporterTangents.CalculateMikk : ModelImporterTangents.None;
            mi.materialImportMode = textured ? ModelImporterMaterialImportMode.ImportStandard : ModelImporterMaterialImportMode.None;
            mi.importAnimation = false;
            mi.animationType = ModelImporterAnimationType.None;
            mi.importCameras = false;
            mi.importLights = false;
            mi.importBlendShapes = false;
            mi.meshCompression = ModelImporterMeshCompression.Off;
            mi.indexFormat = ModelImporterIndexFormat.Auto;
            mi.generateSecondaryUV = false;
            mi.useFileScale = true;
            mi.bakeAxisConversion = true;
        }
    }
}
