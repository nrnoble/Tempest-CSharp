using Tempest.Game.Debug;
using Xunit;

namespace Tempest.Game.Tests;

[Collection("Level 2 tests")]
public sealed class CampaignProfileTests
{
	[Theory]
	[InlineData("{")]
	[InlineData("""{"profileVersion":99,"recordingIdentity":"x","recordingExpectedFrameCount":1,"baselineFinalState":{},"checkpoints":[]}""")]
	public void ProfileRejectsMalformedOrUnsupportedJson(string json)
	{
		string directory = Path.Combine(Path.GetTempPath(), $"tempest-profile-test-{Guid.NewGuid():N}");
		Directory.CreateDirectory(directory);
		string path = Path.Combine(directory, "profile.json");
		try
		{
			File.WriteAllText(path, json);
			Assert.ThrowsAny<Exception>(() => CampaignProfileFile.Load(path));
		}
		finally
		{
			Directory.Delete(directory, recursive: true);
		}
	}
}
