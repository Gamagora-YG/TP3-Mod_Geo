using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class OctreeNode
{

    public List<OctreeObject> objects = new();
    public List<OctreeObject> intersectedObjects = new();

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


    public OctreeNode(Bounds bounds, float  minNodeSize)
    {

        this.id = nextId++;

        this.bounds = bounds;
        this.minNodeSize = minNodeSize;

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
    public void Divide(int nbDivision)
    {

        if (nbDivision <= 0 || this.bounds.size.x <= this.minNodeSize)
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
    public void DrawNode()
    {

        //Gizmos.color = Color.green;

        //Gizmos.DrawWireCube(this.bounds.center, this.bounds.size);

        foreach (var obj in this.objects)
        {

            if (obj.Intersects(this) && this.IsLeaf)
            {

                Gizmos.color = Color.red;

                Gizmos.DrawCube(this.bounds.center, this.bounds.size);
                
            }

        }

        if (this.children != null)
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