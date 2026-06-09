namespace ImageInertia.API.Tests;

using Shouldly;
using static API.GeometricProperties;

public sealed class GeometricProperties_Tests
{
  private byte[,] data;

  [SetUp]
  public void SetUp()
  {
    // 9x9 square
    data = new byte[,]
    {
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
      { 0, 0, 0, 0, 0, 0, 0, 0, 0 }
    };
  }

  [Test]
  public void GetCentroid_returns_expected()
  {
    var res = GetCentroid(data);

    res.ShouldSatisfyAllConditions(
      () => res.X.ShouldBe(4.5),
      () => res.Y.ShouldBe(4.5));
  }

  [Test]
  public void GetSecondMoments_returns_expected()
  {
    var cent = GetCentroid(data);

    var res = GetSecondMoments(cent, data);

    res.ShouldSatisfyAllConditions(
      () => res.X.ShouldBe(540),    // Ix
      () => res.Y.ShouldBe(540),    // Ix
      () => res.Z.ShouldBe(0));   // Ixy
  }
}
