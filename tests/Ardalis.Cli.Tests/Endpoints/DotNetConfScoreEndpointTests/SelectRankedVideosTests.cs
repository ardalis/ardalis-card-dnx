using Ardalis.Cli.Endpoints;
using Ardalis.Cli.Services;

namespace Ardalis.Cli.Tests.Endpoints.DotNetConfScoreEndpointTests;

/// <summary>
/// Tests for selecting which videos to display: the top N by views, plus any highlighted
/// (Ardalis) video that ranks below the top N, shown with its actual rank.
/// </summary>
public class SelectRankedVideosTests
{
  private static List<VideoDetails> Videos(int count) =>
      Enumerable.Range(1, count)
          .Select(i => new VideoDetails($"id{i}", $"Video {i}", DateTime.UnixEpoch, 1000 - i, $"https://youtu.be/id{i}"))
          .ToList();

  [Test]
  public async Task ReturnsTopTenOnly_WhenHighlightedVideoIsInTopTen()
  {
    var result = DotNetConfScoreEndpoint.Handler.SelectRankedVideos(Videos(20), ["id3"]);

    await Assert.That(result.Count).IsEqualTo(10);
    await Assert.That(result.Select(r => r.Rank)).IsEquivalentTo(Enumerable.Range(1, 10));
  }

  [Test]
  public async Task AppendsHighlightedVideoWithActualRank_WhenOutsideTopTen()
  {
    var result = DotNetConfScoreEndpoint.Handler.SelectRankedVideos(Videos(20), ["id15"]);

    await Assert.That(result.Count).IsEqualTo(11);
    await Assert.That(result[10].Rank).IsEqualTo(15);
    await Assert.That(result[10].Video.Title).IsEqualTo("Video 15");
  }

  [Test]
  public async Task ReturnsTopTenOnly_WhenHighlightedVideoNotInPlaylist()
  {
    var result = DotNetConfScoreEndpoint.Handler.SelectRankedVideos(Videos(20), ["missing"]);

    await Assert.That(result.Count).IsEqualTo(10);
  }

  [Test]
  public async Task ReturnsAllVideos_WhenFewerThanTen()
  {
    var result = DotNetConfScoreEndpoint.Handler.SelectRankedVideos(Videos(4), ["id4"]);

    await Assert.That(result.Count).IsEqualTo(4);
  }
}
