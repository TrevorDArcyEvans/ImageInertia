namespace ImageInertia.API;

using System.DoubleNumerics;

public static class GeometricProperties
{
  public static Vector2 GetCentroid(byte[,] data)
  {
    var xa = 0d;
    var ya = 0d;
    var area = 0d;

    for (var i = 0; i < data.GetLength(0); i++)
    {
      for (var j = 0; j < data.GetLength(1); j++)
      {
        // skip white pixels
        if (data[i, j] == 255)
        {
          continue;
        }

        // black is 0, so invert colour value
        var col = (255d - data[i, j]) / 255d;

        // arrays are 0-based,
        // so must add 0.5 or first row+col will be ignored
        xa += col * (i + 0.5);
        ya += col * (j + 0.5);

        area += col;
      }
    }

    var x = xa / area;
    var y = ya / area;

    return new Vector2(x, y);
  }

  public static Vector3 GetSecondMoments(Vector2 centroid, byte[,] data)
  {
    var ix = 0d;
    var iy = 0d;
    var ixy = 0d;

    for (var i = 0; i < data.GetLength(0); i++)
    {
      for (var j = 0; j < data.GetLength(1); j++)
      {
        // skip white pixels
        if (data[i, j] == 255)
        {
          continue;
        }

        // black is 0, invert colour value
        var col = (255d - data[i, j]) / 255d;

        // arrays are 0-based,
        // so must add 0.5 or first row+col will be ignored
        var dx = centroid.X - (i + 0.5);
        var dy = centroid.Y - (j + 0.5);
        ix += col * dy * dy;
        iy += col * dx * dx;
        ixy += col * dx * dy;
      }
    }

    return new Vector3(ix, iy, ixy);
  }
}
