using UnityEngine;
using static UnityEditor.PlayerSettings;

public class OctreeObject
{

    private Bounds bounds;


    public OctreeObject(GameObject obj)
    {

        this.bounds = obj.GetComponent<Collider>().bounds;

    }


    public bool Intersects(OctreeNode nodeToCheck)
    {

        Bounds boundsToCheck = nodeToCheck.bounds;

        Vector3 heading = boundsToCheck.center - this.bounds.center;
        float distance = heading.magnitude;
        Vector3 sphereBoundClosestPos = this.bounds.center + (heading / distance) * this.bounds.extents.x;

        bool isAroundSphere = sphereBoundClosestPos.x >= boundsToCheck.min.x && sphereBoundClosestPos.x <= boundsToCheck.max.x && sphereBoundClosestPos.y >= boundsToCheck.min.y && sphereBoundClosestPos.y <= boundsToCheck.max.y && sphereBoundClosestPos.z >= boundsToCheck.min.z && sphereBoundClosestPos.z <= boundsToCheck.max.z;
        bool isInsideSphere = distance <= this.bounds.extents.x;

        if (isAroundSphere || isInsideSphere)
        {

            if (!nodeToCheck.intersectedObjects.Contains(this))
            {

                nodeToCheck.AddIntersectedObject(this);
                
            }

        }
        else
        {

            nodeToCheck.RemoveIntersectedObject(this);
            
        }

        if (OctreeGenerator.intersectionModeStatic)
        {

            return nodeToCheck.CountIntersectedObjects() >= 2;

        }

        return isAroundSphere || isInsideSphere;

    }

}