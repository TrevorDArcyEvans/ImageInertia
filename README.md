# **ImageInertia**

Misusing solid mechanics for unsuccessful image similarity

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

<details>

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

* [Area Moments of Inertia (AMOI)](https://www.ae.msstate.edu/vlsm/shape/area_moments_of_inertia/amoi.htm)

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

## Obvious limitation

<details>

Since this is treating an image as a solid, **any** image with the same AMOI will be considered
identical. This is analagous to solid mechanics where a square and a circle may have the same AMOI
but are obviously different shapes. For example, consider the following two, very different images:

<a href="images/set3/DSCF0641.JPG">
  <img src="images/set3/DSCF0641.JPG" width="200">
</a>

<a href="images/set4/DSCF0682.JPG">
  <img src="images/set4/DSCF0682.JPG" width="200"/>
</a>

```bash
./ImageInertia.CLI './images/set3/DSCF0641.JPG' './images/set4/DSCF0682.JPG'
File:  /home/trevorde/dev/ImageInertia/images/set3/DSCF0641.JPG
Centroid:  [262, 276]
Ix      :  2380776051
Iy      :  2932527506
Ixy     :  -95782508
Ix+y    :  5313303557
File:  /home/trevorde/dev/ImageInertia/images/set4/DSCF0682.JPG
Centroid:  [248, 295]
Ix      :  2878536216
Iy      :  3399598466
Ixy     :  -124951858" alt="drawing" width="200"/>
Ix+y    :  6278134682
Similarity = 84.6%
```

AMOI is a single number which has removed all information about spatial distribution of colours.

This result is a *false positive*, so more sophisticated image similarity algorithms must be used to determine
similarity.

Ad hoc testing of obviously, visually different images has shown high levels (>75%) of similarity.

</details>

</details>

# Results & Analysis

<details>

## Test 1

  <details>

A simple black rectangle for initial testing and development.

| Base                                                                                    | Image                                                                                     | Result (%) |
|-----------------------------------------------------------------------------------------|-------------------------------------------------------------------------------------------|-----------:|
| <img src="images/test1/test-01-block-00.png" width="200" title="test-01-block-00.png"/> | <img src="images/test1/test-01-block-45.png" title="test-01-block-45.png" width="200"/>   |       81.4 |
| <img src="images/test1/test-01-block-00.png" width="200" title="test-01-block-00.png"/> | <img src="images/test1/test-01-block-45a.png" title="test-01-block-45a.png" width="200"/> |       82.4 |
| <img src="images/test1/test-01-block-00.png" width="200" title="test-01-block-00.png"/> | <img src="images/test1/test-01-block-90.png" title="test-01-block-90.png" width="200"/>   |      100.0 |
| <img src="images/test1/test-01-block-00.png" width="200" title="test-01-block-00.png"/> | <img src="images/test1/test-01-block-fh.png" title="test-01-block-fh.png" width="200"/>   |      100.0 |
| <img src="images/test1/test-01-block-00.png" width="200" title="test-01-block-00.png"/> | <img src="images/test1/test-01-block-fv.png" title="test-01-block-fv.png" width="200"/>   |      100.0 |
| <img src="images/test1/test-01-block-00.png" width="200" title="test-01-block-00.png"/> | <img src="images/test1/test-01-block-xlt.png" title="test-01-block-xlt.png" width="200"/> |      100.0 |

The first comparison is the base image compared to a copy rotated through 45 degrees.  This shows lower similarity
due to anti-aliasing when rotating in the *Pinta*.

The second comparison is again the base image comparted to a copy rotated through 45 degrees.  However, the rotated
image has had the anti-aliasing manually removed.  There is a slight improvement in image similarity which indicates
that anti-aliasing is a second order effect.

</details>

## Test 2

  <details>

Similar to *Test 1* set but with multiple black rectangles for initial testing and development.

| Base                                                                                                | Image                                                                                               | Result (%) |
|-----------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------|-----------:|
| <img src="images/test2/test-02-multi-block-00.png" width="200" title="test-02-multi-block-00.png"/> | <img src="images/test2/test-02-multi-block-45.png" title="test-02-multi-block-45.png" width="200"/> |       90.3 |
| <img src="images/test2/test-02-multi-block-00.png" width="200" title="test-02-multi-block-00.png"/> | <img src="images/test2/test-02-multi-block-90.png" title="test-02-multi-block-90.png" width="200"/> |      100.0 |
| <img src="images/test2/test-02-multi-block-00.png" width="200" title="test-02-multi-block-00.png"/> | <img src="images/test2/test-02-multi-block-fh.png" title="test-02-multi-block-fh.png" width="200"/> |      100.0 |
| <img src="images/test2/test-02-multi-block-00.png" width="200" title="test-02-multi-block-00.png"/> | <img src="images/test2/test-02-multi-block-fv.png" title="test-02-multi-block-fv.png" width="200"/> |      100.0 |

Similar comments apply to anti-aliasing in image rotation affecting image similarity.
</details>

## Set 1

  <details>

This is a scan of a circular beer coaster. The image has been cropped and the canvas resized (oversized) so that
no pixels are lost when the image is rotated.

| Base                                                                                   | Image                                                                                        | Result (%) |
|----------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------|-----------:|
| <img src="images/set1/test-03-photo-00.png" width="200" title="test-03-photo-00.png"/> | <img src="images/set1/test-03-photo-45.png" title="test-03-photo-45.png" width="200"/>       |       99.8 |
| <img src="images/set1/test-03-photo-00.png" width="200" title="test-03-photo-00.png"/> | <img src="images/set1/test-03-photo-90.png" title="test-03-photo-90.png" width="200"/>       |      100.0 |
| <img src="images/set1/test-03-photo-00.png" width="200" title="test-03-photo-00.png"/> | <img src="images/set1/test-03-photo-fh.png" title="test-03-photo-fh.png" width="200"/>       |      100.0 |
| <img src="images/set1/test-03-photo-00.png" width="200" title="test-03-photo-00.png"/> | <img src="images/set1/test-03-photo-fv.png" title="test-03-photo-fv.png" width="200"/>       |      100.0 |
| <img src="images/set1/test-03-photo-00.png" width="200" title="test-03-photo-00.png"/> | <img src="images/set1/test-03-photo-film1.jpg" title="test-03-photo-film1.jpg" width="200"/> |       39.4 |
| <img src="images/set1/test-03-photo-00.png" width="200" title="test-03-photo-00.png"/> | <img src="images/set1/test-03-photo-film2.jpg" title="test-03-photo-film2.jpg" width="200"/> |       94.3 |

Since these are photographic in nature, with smooth colour gradients, anti-aliasing during image rotation is more or
less evened out.  Thus, in contrast to the test black rectangles (*Test 1* & *Test 2*), rotated images show a very
high degree of image similarity.

The second last comparison is very poor (39.4%) because the base image has had a 'film simulation' applied to it.
This results in a 'colur cast' which affects the grayscale levels and hence the AMOI, resulting in a low image
similarity.

The last comparison is with a black and white 'film simulation' applied to the base image.  This is very close to
the internal grayscale conversion and, hence, gives a high degree of image similarity.

</details>

## Set 2

  <details>

Neon figures in a shop display

| Base                                                                   | Image                                                                  | Result (%) |
|------------------------------------------------------------------------|------------------------------------------------------------------------|-----------:|
| <img src="images/set2/DSCF0638.JPG" width="200" title="DSCF0638.JPG"/> | <img src="images/set2/DSCF0639.JPG" title="DSCF0639.JPG" width="200"/> |       99.9 |
| <img src="images/set2/DSCF0638.JPG" width="200" title="DSCF0638.JPG"/> | <img src="images/set2/DSCF0640.JPG" title="DSCF0640.JPG" width="200"/> |       99.2 |

</details>

## Set 3

  <details>

Consecutive frames from a street scene

| Base                                                                   | Image                                                                  | Result (%) |
|------------------------------------------------------------------------|------------------------------------------------------------------------|-----------:|
| <img src="images/set3/DSCF0641.JPG" width="200" title="DSCF0641.JPG"/> | <img src="images/set3/DSCF0642.JPG" title="DSCF0642.JPG" width="200"/> |       93.5 |
| <img src="images/set3/DSCF0641.JPG" width="200" title="DSCF0641.JPG"/> | <img src="images/set3/DSCF0643.JPG" title="DSCF0643.JPG" width="200"/> |       96.6 |
| <img src="images/set3/DSCF0641.JPG" width="200" title="DSCF0641.JPG"/> | <img src="images/set3/DSCF0644.JPG" title="DSCF0644.JPG" width="200"/> |       88.9 |

Most of the 'weight' in the images is probably coming from the building in the background.  People in the foreground 
do not seem to have a great influence on image similarity.

</details>

## Set 4

  <details>

Candid portraits of my wife

| Base                                                                   | Image                                                                  | Result (%) |
|------------------------------------------------------------------------|------------------------------------------------------------------------|-----------:|
| <img src="images/set4/DSCF0682.JPG" width="200" title="DSCF0682.JPG"/> | <img src="images/set4/DSCF0683.JPG" title="DSCF0683.JPG" width="200"/> |       93.5 |
| <img src="images/set4/DSCF0682.JPG" width="200" title="DSCF0682.JPG"/> | <img src="images/set4/DSCF0684.JPG" title="DSCF0684.JPG" width="200"/> |       90.7 |

</details>

## Set 5

  <details>

Consecutive frames in a beer garden

| Base                                                                   | Image                                                                  | Result (%) |
|------------------------------------------------------------------------|------------------------------------------------------------------------|-----------:|
| <img src="images/set5/DSCF0685.JPG" width="200" title="DSCF0685.JPG"/> | <img src="images/set5/DSCF0686.JPG" title="DSCF0686.JPG" width="200"/> |       71.3 |
| <img src="images/set5/DSCF0685.JPG" width="200" title="DSCF0685.JPG"/> | <img src="images/set5/DSCF0687.JPG" title="DSCF0687.JPG" width="200"/> |       90.1 |
| <img src="images/set5/DSCF0685.JPG" width="200" title="DSCF0685.JPG"/> | <img src="images/set5/DSCF0688.JPG" title="DSCF0688.JPG" width="200"/> |       93.4 |
| <img src="images/set5/DSCF0685.JPG" width="200" title="DSCF0685.JPG"/> | <img src="images/set5/DSCF0689.JPG" title="DSCF0689.JPG" width="200"/> |       93.4 |

The first comparison shows low image similarity due to the other image having been lightened

</details>

## Set 6

  <details>

Consecutive frames in a beer garden

| Base                                                                                       | Image                                                                                      | Result (%) |
|--------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------|-----------:|
| <img src="images/set6/DSCF0685-autolevel.JPG" width="200" title="DSCF0685-autolevel.JPG"/> | <img src="images/set6/DSCF0686-autolevel.JPG" title="DSCF0686-autolevel.JPG" width="200"/> |       90.6 |
| <img src="images/set6/DSCF0685-autolevel.JPG" width="200" title="DSCF0685-autolevel.JPG"/> | <img src="images/set6/DSCF0687-autolevel.JPG" title="DSCF0687-autolevel.JPG" width="200"/> |       97.7 |
| <img src="images/set6/DSCF0685-autolevel.JPG" width="200" title="DSCF0685-autolevel.JPG"/> | <img src="images/set6/DSCF0688-autolevel.JPG" title="DSCF0688-autolevel.JPG" width="200"/> |       99.5 |
| <img src="images/set6/DSCF0685-autolevel.JPG" width="200" title="DSCF0685-autolevel.JPG"/> | <img src="images/set6/DSCF0689-autolevel.JPG" title="DSCF0689-autolevel.JPG" width="200"/> |       99.1 |

All images have had their lightness normalised with *AutoLevel* and show better image similarity.  This shows that
changing the exposure of an image will throw off image similarity.  This can be mitigated by normalising the lightness
of each pair of images.

</details>

## Set 7

  <details>

A golf umbrella cropped from separate images

| Base                                                                   | Image                                                                  | Result (%) |
|------------------------------------------------------------------------|------------------------------------------------------------------------|-----------:|
| <img src="images/set7/IMG_4465.JPG" width="200" title="IMG_4465.JPG"/> | <img src="images/set7/IMG_4469.JPG" title="IMG_4469.JPG" width="200"/> |       91.3 |

As expected, the images show a good degree of similarity.

</details>

## Set 8

  <details>

Consecutive frames from a seaside scene.  The images have been straightened and cropped.

| Base                                                                   | Image                                                                  | Result (%) |
|------------------------------------------------------------------------|------------------------------------------------------------------------|-----------:|
| <img src="images/set8/DSCF0671.JPG" width="200" title="DSCF0671.JPG"/> | <img src="images/set8/DSCF0672.JPG" title="DSCF0672.JPG" width="200"/> |       94.5 |
| <img src="images/set8/DSCF0671.JPG" width="200" title="DSCF0671.JPG"/> | <img src="images/set8/DSCF0673.JPG" title="DSCF0673.JPG" width="200"/> |       96.1 |
| <img src="images/set8/DSCF0671.JPG" width="200" title="DSCF0671.JPG"/> | <img src="images/set8/DSCF0674.JPG" title="DSCF0674.JPG" width="200"/> |       94.4 |
| <img src="images/set8/DSCF0671.JPG" width="200" title="DSCF0671.JPG"/> | <img src="images/set8/DSCF0675.JPG" title="DSCF0675.JPG" width="200"/> |       87.5 |
| <img src="images/set8/DSCF0671.JPG" width="200" title="DSCF0671.JPG"/> | <img src="images/set8/DSCF0676.JPG" title="DSCF0676.JPG" width="200"/> |       91.8 |
| <img src="images/set8/DSCF0671.JPG" width="200" title="DSCF0671.JPG"/> | <img src="images/set8/DSCF0677.JPG" title="DSCF0677.JPG" width="200"/> |       85.5 |

There is a reasonable degree of image similarity when each image is compared to the base image.
However, frame to frame similarity is much higher.

</details>

</details>

# Conclusions

<details>

As pointed out above, this method can quite easily give false positive results ie high degree of image similarity
indicated for obviously different images.  In light of this, it cannot be recommended as a robust method for
assessing image similarity.

</details>

# Further Work

<details>

If someone thinks there is merit in continuing with this method, then the following areas may be interesting to explore:

* restrict calculation of AMOI to a central circle
  * to mitigate pixels lost/clipped during rotation
* investigate *ImageSharp* `AutoLevel` settings
    * this is thought to be a second order effect
* test other resizing/rotating algorithms in *XnView*, *Pinta*, *Paint.NET*, et al
    * this is thought to be a second order effect

</details>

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

</details>

# Acknowledgements

<details>

* [Geometric Properties of Shapes](https://www.ae.msstate.edu/vlsm/shape/)
    * great refresher on solid mechanics

</details>
