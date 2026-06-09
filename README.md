# **ImageInertia**
Misusing solid mechanics for image similarity

# Pre-requisites

<details>

### Required

* git
* .NET 10 or higher

### Optional

* [ImageMagick](https://imagemagick.org)
* [autolevel](https://www.fmwconcepts.com/imagemagick/autolevel/index.php)

</details>

# Getting started

<details>

```bash
# clone repo
git clone https://github.com/TrevorDArcyEvans/ImageInertia.git

# build
cd ImageInertia
dotnet build

# run tests
dotnet test
```

## Command line utility

```bash
# change to CLI utility output directory
cd src/ImageInertia.CLI/bin/Debug/net10.0/

# run CLI utility
./ImageInertia.CLI
ImageInertia.CLI 1.0.0
Copyright (C) 2026 ImageInertia.CLI

ERROR(S):
A required value not bound to option name is missing.

--help          Display this help screen.

--version       Display version information.

value pos. 0    Required. Path to 1st image file

value pos. 0    Required. Path to 2nd image file

Parser Fail

# run on sample files
./ImageInertia.CLI \
> ../../../../../images/set1/test-03-photo-00.png \
> ../../../../../images/set1/test-03-photo-45.png
File:  ../../../../../images/set1/test-03-photo-00.png
  Centroid:  [255, 249]
  Ix      :  236663977
  Iy      :  244001969
  Ixy     :  -1334848
  Ix+y    :  480665946
File:  ../../../../../images/set1/test-03-photo-45.png
  Centroid:  [250, 252]
  Ix      :  242254937
  Iy      :  239610672
  Ixy     :  -3660766
  Ix+y    :  481865610
Similarity = 99.8%
```

</details>

# Background

## Image Similarity

<details>

* [Structural similarity index measure](https://en.wikipedia.org/wiki/Structural_similarity_index_measure)
* [Image Similarity: Understanding and Implementing Methods](https://www.geeksforgeeks.org/computer-vision/image-similarity-understanding-and-implementing-methods/)

</details>

## Solid Mechanics

<details>

* [Geometric Properties of Shapes](https://www.ae.msstate.edu/vlsm/shape/)
* [Centroid of Area](https://www.ae.msstate.edu/vlsm/shape/centroid_of_area/centroid_of_area.htm)

  $ \bar{x} = \frac{\int_A x dA}{\int_A dA}$

  $ \bar{y} = \frac{\int_A y dA}{\int_A dA}$

* [First Moments of Area](https://www.ae.msstate.edu/vlsm/shape/first_moment_of_area/first_moment_of_area.htm)

  Q<sub>x</sub> $ = \int_A y dA$

  Q<sub>y</sub> $ = \int_A x dA$

  First moment of area is not so useful as this is dependent on the axes about which they are calculated.

  The formula is just provided for completeness.

* [Area Moments of Inertia](https://www.ae.msstate.edu/vlsm/shape/area_moments_of_inertia/amoi.htm)

  I<sub>x</sub> $= \int_A y^2 dA$

  I<sub>y</sub> $= \int_A x^2 dA$

* [Product of Inertia](https://www.ae.msstate.edu/vlsm/shape/area_moments_of_inertia/poi.htm)

  I<sub>xy</sub> $= \int_A xy dA$

* [Principal Axes and Principal Moments of Inertia](https://www.ae.msstate.edu/vlsm/shape/area_moments_of_inertia/papmi.htm)

  $ {_\theta}_p = \frac{1}{2} \tan^{-1}[{\frac{2I_{xy}}{I_x - I_y} }]$

  $ I_x + I_y = I{_x{_\theta}} + I{_y{_\theta}} = constant $

  where $ \theta $ is the angle of the x-axis measured positive counter clockwise from the centroidal x-axis

  A key factor to remember is that the sum of moments of inertia about any two perpendicular axes in the 
  plane of the area is constant.

</details>

</details>

# Algorithm

<details>

* resize image to 512x512 pixels
* convert image to 256 level grayscale
* calculate centroid
* calculate area moments of inertia (AMOI)
* use AMOI to assess image similarity

## Obvious restriction

Since this is treating an image as a solid, **any** image with the same AMOI will be considered
identical.  This is analagous to solid mechanics where a square and a circle may have the same AMOI
but are obviously different shapes.

</details>

# Analysis

<details>
<details>

# Conclusions

<details>
<details>

# Further Work

<details>

* investigate *ImageSharp* `AutoLevel` settings
* test other resizing algorithms in *Pinta*, *Paint.NET*, et al
* test real world images to find similar AMOI in very different images

<details>

# Useful links

<details>

* [Xnview](https://www.xnview.com/en/)
  * super useful image management
  * includes a range of film simulations
* [Digikam](https://www.digikam.org/)
  * image management
* [Paint.NET](Paint.NET)
  * painting and image manipulation
* [Pinta](https://pinta-project.com/)
  * painting and image manipulation
* [ImageMagick](https://imagemagick.org/)
  * image manipulation
* [Fred's ImageMagick Scripts](https://www.fmwconcepts.com/imagemagick/index.php)
  * useful ImageMagick scripts
* [ImageSharp](https://github.com/SixLabors/ImageSharp)
  * pure C# code to manipulate raster images

<details>

# Acknowledgements

<details>

* [Geometric Properties of Shapes](https://www.ae.msstate.edu/vlsm/shape/)
  * great refresher on solid mechanics

<details>
