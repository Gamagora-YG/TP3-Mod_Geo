using System;
using UnityEngine;

public class Octree
{

    public OctreeNode root;
    public Bounds bounds;


    public Octree(GameObject[] worldObjects, float minNodeSize, int octreeRadius, int nbDivision)
    {

        Vector3 boundsSize = Vector3.one * octreeRadius;

        this.bounds.center = Vector3.zero;
        this.bounds.SetMinMax(this.bounds.center - boundsSize, this.bounds.center + boundsSize);

        this.CreateTree(worldObjects, minNodeSize, nbDivision);

    }


    private void CreateTree(GameObject[] worldObjects, float minNodeSize, int nbDivision)
    {

        this.root = new OctreeNode(this.bounds, minNodeSize);

        foreach (var obj in worldObjects)
        {

            this.root.AddObject(new OctreeObject(obj));
            
        }

        this.root.Divide(nbDivision); // We will divide our Octree a recursive amount of time according to the input of the user in the inspector.

    }

}