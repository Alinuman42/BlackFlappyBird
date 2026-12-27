ENGEL / GOTHIC OBSTACLES — UNITY 2D IMPORT
===========================================
The master PSD contains all eleven obstacles arranged in one transparent canvas.
Individual files are supplied as both editable PSD and layered PSB. Import the PSB
versions into Unity if you want each obstacle to become a separate rig/prefab.
Do not import both versions of every asset into your game unless you need both.

ASSET CONTENT
5 pillars, 6 hanging obstacles; 46 named pixel layers in total.
Each obstacle has 4 or 6 independent layers. Layer order and alignment are retained.
The pillar stone body artwork includes some static painted foliage/detail;
the separately named vine and crystal layers are the movable elements.
No prebuilt skeleton or animations are included.

UNITY: import settings from your reference
1. Install/enable 2D PSD Importer and 2D Animation via Package Manager.
2. Copy the individual PSB files to Assets/Art/Engel/.
3. Select an asset in the Project window. In the PSD Importer Inspector:
   Sprite Mode: Multiple
   Pixels Per Unit: 100
   Mesh Type: Tight
   Extrude Edges: 1
   Generate Physics Shape: Off
   Automatic Reslice: Off
   Include Hidden Layers: Off
   Keep Duplicate Names: On
   Use Layer Group: Off
   Import Mode: Individual Sprites (Mosaic)
   Mosaic Padding: 4
   Sprite Padding: 0
   Use as Rig: On
   Main Skeleton: None
   Pivot: Bottom
   Generate Tile Palette Assets: Off
   Wrap Mode: Repeat
   Filter Mode: Bilinear
   Aniso Level: 1
   Max Size: 4096
   Resize Algorithm: Mitchell
   Format: Automatic
   Compression: Normal Quality
   Use Crunch Compression: Off
4. Apply. Open Sprite Editor > Skinning Editor if you intend to use skeletal animation.
   Create bones, generate mesh geometry and assign weights as necessary.
   You can also animate the separate SpriteRenderer transforms directly.
5. For hanging obstacles, leave the asset root pivot as Bottom to match your
   reference, but add an animation parent at the ceiling attachment point
   when you want the vines to sway from the top.

These settings are an import checklist, not embedded Unity metadata.
No Unity project or Editor version was supplied, so imported rig behavior has not
been tested in your project; exact Inspector labels can differ by package version.
