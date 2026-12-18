using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class OctreeNode
{

    public GameObject cube; // Holds our generated cube, null when no intersection.

    public List<OctreeObject> objects = new(); // Every Objects we want to represent in volume.
    public List<OctreeObject> intersectedObjects = new(); // Holds every Objects actually intersecting with the Node.

    private static int nextId;
    public readonly int id;

    public Bounds bounds;
    private Bounds[] childBounds = new Bounds[8];
    public OctreeNode[] children;
    public bool IsLeaf
    {

        get
        {

            return this.children == null;

        }

    }

    private float minNodeSize;
    public float potential = 0.0f;


    public OctreeNode(Bounds bounds, float  minNodeSize)
    {

        this.id = nextId++;

        this.bounds = bounds;
        this.minNodeSize = minNodeSize;

        // We calculate the coordinates of every eventual child this node will have in case of a division.
        Vector3 newSize = this.bounds.size * 0.5f;
        Vector3 centerOffset = this.bounds.size * 0.25f;
        Vector3 parentCenter = this.bounds.center;

        for (int i = 0; i < 8; i++)
        {

            Vector3 childCenter = parentCenter;

            childCenter.x += centerOffset.x * ((i & 1) == 0 ? -1 : 1);
            childCenter.y += centerOffset.y * ((i & 2) == 0 ? -1 : 1);
            childCenter.z += centerOffset.z * ((i & 4) == 0 ? -1 : 1);

            this.childBounds[i] = new Bounds(childCenter, newSize);

        }

    }


    // Lists Managment Methods
    public void AddObject(OctreeObject octreeObject)
    {

        this.objects.Add(octreeObject);

    }
    public void AddIntersectedObject(OctreeObject octreeObject)
    {

        this.intersectedObjects.Add(octreeObject);

    }
    public void RemoveIntersectedObject(OctreeObject octreeObject)
    {

        this.intersectedObjects.Remove(octreeObject);

    }
    public int CountIntersectedObjects()
    {

        return this.intersectedObjects.Count;
    
    }


    // Recursive Method for the Octree.
    public void Divide(int nbDivision)
    {

        if (nbDivision <= 0 || this.bounds.size.x <= this.minNodeSize) // Only divide if there's still division to make or if the leaf nodes are too small.
        {

            return;

        }

        this.children ??= new OctreeNode[8];

        for (int i = 0; i < 8; i++)
        {

            this.children[i] ??= new OctreeNode(this.childBounds[i], this.minNodeSize);

            foreach (var obj in objects)
            {

                this.children[i].AddObject(obj);
                
            }

            this.children[i].Divide(nbDivision - 1);

        }

    }


    // Cube Generation Method.
    public void DrawNode()
    {

        if (OctreeGenerator.displayGridStatic) // If User checked the boolean in the Inspector. Will display Gizmos for every leaf.
        {

            Gizmos.color = Color.green;

            Gizmos.DrawWireCube(this.bounds.center, this.bounds.size);

        }

        foreach (var obj in this.objects) // For every Object...
        {

            if (obj.Intersects(this) && this.IsLeaf) // We check intersection with this Node, only if the later is a leaf.
            {
                //Uncommentate those two lines and commentate the following if to display the Volume representation with Gizmos. Those can be manipulated in Runtime if you also uncommentated the OctreeGenerator Update().
                //Gizmos.color = Color.red;

                //Gizmos.DrawCube(this.bounds.center, this.bounds.size);

                if (this.cube == null) // If intersection, we generate a cube, place and scale it according to this node. We only do so if there was not a cube on that node already.
                {

                    this.cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

                    this.cube.transform.position = this.bounds.center;
                    this.cube.transform.localScale = this.bounds.size;
                    this.cube.transform.SetParent(OctreeGenerator.cubeStorageStatic.transform);

                    this.potential = 255.0f;

                }
                
            }

        }

        if (this.children != null) // Recursive calls until leaf.
        {

            foreach (var child in this.children)
            {

                if (child != null)
                {

                    child.DrawNode();
                    
                }

            }

        }

    }

}