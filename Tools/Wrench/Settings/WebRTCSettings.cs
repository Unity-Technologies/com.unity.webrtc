using RecipeEngine.Api.Settings;
using RecipeEngine.Modules.Wrench.Helpers;
using RecipeEngine.Modules.Wrench.Models;
using RecipeEngine.Modules.Wrench.Platforms;
using RecipeEngine.Modules.Wrench.Settings;

namespace WebRTC.Cookbook.Settings;

public class WebRTCSettings : AnnotatedSettingsBase
{
    // Path from the root of the repository where packages are located.
    readonly string[] PackagesRootPaths = {"."};

    // update this to list all packages in this repo that you want to release.
    Dictionary<string, PackageOptions> PackageOptions = new()
    {
        { "com.unity.webrtc", new PackageOptions { ReleaseOptions = new ReleaseOptions() { IsReleasing = true }, MaximumEditorVersion = "6000.3", AdditionalEditorVersions = [new UnityEditor(new EditorVersion("6000.2", ""))] } }
    };

    public WebRTCSettings()
    {
        Wrench = new WrenchSettings(
            PackagesRootPaths,
            PackageOptions
        );      
    }

    public WrenchSettings Wrench { get; private set; }
}
