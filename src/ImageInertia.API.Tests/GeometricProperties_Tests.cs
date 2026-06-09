namespace ImageInertia.API.Tests;

using Shouldly;
using static API.GeometricProperties;

public class GeometricProperties_Tests
{
  [Test]
  public void GetCentroid_returns_expected()
  {
    // 9x9 square
    var data = new byte[,]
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

    var res = GetCentroid(data);

    res.ShouldSatisfyAllConditions(
      () => res.X.ShouldBe(4.5),
      () => res.Y.ShouldBe(4.5));
  }
}
