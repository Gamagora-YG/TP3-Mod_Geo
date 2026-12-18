Third part of a College course exercices about Geometric Modeling.

→ Repository can be imported to Unity.

→ Logic behind code is generously commentated in each script.

→ Octree & Voxels generated on Start. Parameters and Objects positions can only be tweaked in the Editor before Runtime.

→ Every Parameters are located in the Inspector of the OctreeGenerator GameObject.

**How to Use :**

- To add a sphere to the representation : create it in the hierarchy, drag and drop it there. Then you just have to make sure the sphere is located inside the bounding box in the editor.
  
  <img width="279" height="119" alt="image" src="https://github.com/user-attachments/assets/79a2cadd-d3e3-4809-ac75-7f1c6970392a" />

  (You can put as many sphere as you want there, just beware of performances)

- You can define resolution of the representation by changing those parameters. Octree Radius stands for the bounding box size. Min. Node Size stands for the minimal size a Node can have. Nb. Division defines the amount of times the Octree will be divided. The more, the higher the resolution.

  <img width="254" height="66" alt="image" src="https://github.com/user-attachments/assets/1af45b3c-2053-4301-837f-80d098806038" />

  (Those parameters limits have been optimized, but if you want to push them even further, you can modify them here, in OctreeGenerator.cs. Once again, be wary of performances)

  <img width="311" height="179" alt="image" src="https://github.com/user-attachments/assets/8255eaa8-b858-43ef-a8e1-ade8985916f9" />

- By default, the Union operator is applied on Cube Generation. If you check this first parameter, it will be the Intersection operator instead. Also, you can check this second parameter to display every leaves of the Octree.
  
  <img width="163" height="47" alt="image" src="https://github.com/user-attachments/assets/36b9f2fb-c557-465a-9c66-52db406b22d8" />
