using Xunit;

namespace DucksAP.Tests;

public class TimeTrialLocationIdsTests
{
    [Theory]
    [InlineData("Duck Circuit Offline",   0)]
    [InlineData("Lake Loop Offline",      1)]
    [InlineData("Quack Crossing Offline", 2)]
    [InlineData("Wing Circuit Offline",   3)]
    [InlineData("Blackbill Ship Offline", 4)]
    [InlineData("Bill Beach Offline",     5)]
    [InlineData("Banana Offline",         6)]
    public void IndexOfScene_locates_every_track(string scene, int expected)
    {
        Assert.Equal(expected, TimeTrialLocationIds.IndexOfScene(scene));
    }

    [Fact]
    public void IndexOfScene_returns_minus_one_for_unknown_scene()
    {
        Assert.Equal(-1, TimeTrialLocationIds.IndexOfScene("City"));
        Assert.Equal(-1, TimeTrialLocationIds.IndexOfScene(""));
    }

    // Must match worlds/duckscandrive/locations.py: base + 0x300 + i (finish) / +0x400 + i (par)
    [Theory]
    [InlineData(0, 0xDCD300)]
    [InlineData(3, 0xDCD303)]
    [InlineData(6, 0xDCD306)]
    public void FinishIdFor_matches_apworld(int index, long expected)
    {
        Assert.Equal(expected, TimeTrialLocationIds.FinishIdFor(index));
    }

    [Theory]
    [InlineData(0, 0xDCD400)]
    [InlineData(5, 0xDCD405)]
    public void ParIdFor_matches_apworld(int index, long expected)
    {
        Assert.Equal(expected, TimeTrialLocationIds.ParIdFor(index));
    }

    [Fact]
    public void Banana_is_the_only_track_without_a_par()
    {
        var missing = 0;
        foreach (var track in TimeTrialLocationIds.Tracks)
            if (track.ParSeconds is null) missing++;
        Assert.Equal(1, missing);
        Assert.Null(TimeTrialLocationIds.Tracks[6].ParSeconds);
        Assert.Equal("Banana", TimeTrialLocationIds.Tracks[6].Display);
    }

    [Theory]
    [InlineData(34.999f, 35f, true)]
    [InlineData(35f,     35f, false)]  // strict less-than, matching the stock game
    [InlineData(36f,     35f, false)]
    public void BeatsPar_is_strict(float totalSeconds, float parSeconds, bool expected)
    {
        Assert.Equal(expected, TimeTrialLocationIds.BeatsPar(totalSeconds, parSeconds));
    }

    [Fact]
    public void All_finish_and_par_ids_are_unique_and_disjoint_from_other_ranges()
    {
        var seen = new System.Collections.Generic.HashSet<long>();
        for (var i = 0; i < TimeTrialLocationIds.Tracks.Count; i++)
        {
            Assert.True(seen.Add(TimeTrialLocationIds.FinishIdFor(i)));
            if (TimeTrialLocationIds.Tracks[i].ParSeconds is not null)
                Assert.True(seen.Add(TimeTrialLocationIds.ParIdFor(i)));
        }
        Assert.Equal(13, seen.Count);

        foreach (var id in seen)
        {
            Assert.DoesNotContain(id, new[] { UpgradeLocationIds.For("Speed", 1), BookLocationIds.For(1) });
        }
    }
}
