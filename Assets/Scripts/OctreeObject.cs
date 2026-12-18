using UnityEngine;
using static UnityEditor.PlayerSettings;

public class OctreeObject
{

    private Bounds bounds;


    public OctreeObject(GameObject obj) //We create an OctreeObject from a Sphere in the Scene.
    {

        this.bounds = obj.GetComponent<Collider>().bounds;

    }


    public bool Intersects(OctreeNode nodeToCheck) // We check if this Sphere intersect with any Node.
    {

        Bounds boundsToCheck = nodeToCheck.bounds;

        // We calculate the pos of the Sphere Surface that is the closest to the Node.
        Vector3 heading = boundsToCheck.center - this.bounds.center;
        float distance = heading.magnitude;
        Vector3 sphereBoundClosestPos = this.bounds.center + (heading / distance) * this.bounds.extents.x;

        // We check if that pos is in any Node Bound. That would become a voxel around our sphere surface.
        bool isAroundSphere = sphereBoundClosestPos.x >= boundsToCheck.min.x && sphereBoundClosestPos.x <= boundsToCheck.max.x && sphereBoundClosestPos.y >= boundsToCheck.min.y && sphereBoundClosestPos.y <= boundsToCheck.max.y && sphereBoundClosestPos.z >= boundsToCheck.min.z && sphereBoundClosestPos.z <= boundsToCheck.max.z;
        bool isInsideSphere = distance <= this.bounds.extents.x; // We check if any Node is located inside our Sphere. That would become an inside voxel of our Sphere.

        if (isAroundSphere || isInsideSphere) // If any intersection...
        {

            if (!nodeToCheck.intersectedObjects.Contains(this)) // And that object wasn't already intersecting with this node.
            {

                nodeToCheck.AddIntersectedObject(this); // We considerer this object as intersecting with the node.
                
            }

        }
        else // Otherwise...
        {

            nodeToCheck.RemoveIntersectedObject(this); // We make sure this object is not considered as intersected in any way possible.
            
        }

        if (OctreeGenerator.intersectionModeStatic) // If we want to only display Cube from the intersection between multiple spheres...
        {

            return nodeToCheck.CountIntersectedObjects() >= 2; // We just have to check if this particular node is intersection with more than one sphere.

        }

        return isAroundSphere || isInsideSphere;

    }

}