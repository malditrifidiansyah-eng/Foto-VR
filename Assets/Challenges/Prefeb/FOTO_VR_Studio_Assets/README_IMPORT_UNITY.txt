FOTO-VR — 3D PHOTOGRAPHY STUDIO ASSET KIT
===========================================
Created for the user's educational FOTO-VR project.
Format: Wavefront OBJ + MTL (real editable meshes, not rendered pictures).
Scale: approximate meters (1 OBJ unit = 1 Unity unit).

CONTENTS
--------
17 individual 3D assets (each .obj with matching .mtl):
Camera_Mirrorless, Tripod_Camera, Softbox_Light, LED_Panel,
Reflector_Disc, BackDrop_Frame, BackDrop_Green, BackDrop_Black,
Photo_Product_Table, Product_Pedestal, Perfume_Bottle, Tumbler,
Watch_Product, Monitor_Preview, Camera_Equipment_Shelf,
Studio_Stool, Light_Meter.

IMPORT INTO UNITY 6
-------------------
1. Unzip this archive.
2. In Unity, drag the Models folder (including .obj and .mtl files)
   into your project's Assets/FOTOVR/ folder.
3. Drag an OBJ from Project into the Hierarchy to use it.
4. OPTIONAL: copy the Editor folder into Assets/FOTOVR/Editor/.
   Unity menu: Tools > FOTO-VR > Create Three Studio Demo Scene.
   Save your existing scene BEFORE using this menu (it opens a new scene).
5. Save the generated scene with Ctrl+S.

Materials: OBJ includes basic MTL color definitions. If Unity's pipeline
shows incorrect colors, create URP/Lit materials in Unity and assign them
manually. The demo editor scene script applies runtime-created simple
room materials; these aren't saved as standalone material assets.

VERY IMPORTANT
--------------
These are low-poly VISUAL 3D MODELS. The package does not implement
XR Grab Interactable, working camera shutter, photo capture, exposure
triangle, scoring or custom VR input. Those require Unity components,
XR Interaction Toolkit and C# scripts, which can be added later.
Unity spotlight objects in the demo are sample lighting, not physically
connected to the visual softbox meshes.
The camera and tripod are separate objects. All assets are editable
and repositionable independently in Unity's Hierarchy.
The models were generated specifically for this task.
