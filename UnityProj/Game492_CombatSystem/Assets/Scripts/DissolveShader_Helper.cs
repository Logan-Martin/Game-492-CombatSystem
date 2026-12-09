using DissolveExample;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class DissolveShader_Helper : MonoBehaviour
{
    [SerializeField] private Material dissolveMat;
    //private float globalDissolve = -1; // -1 = none, 1 = full
    private List<Material> listOfClonedMats = new List<Material>();

    private void AnimateDissolveMatOnObj(GameObject parentObj, Material mat)
    {
        if (mat == null) { print("mat is null!");  return; }

        DissolveChilds dissolveChilds_Script_CLONED = new DissolveChilds();
        foreach (Transform child in parentObj.transform.GetComponentsInChildren<Transform>())
        {
            GameObject gameObject = child.gameObject;
            gameObject.AddComponent<DissolveChilds>();
        }


        // at end destroy()
        if (!listOfClonedMats.Remove(mat))
        {
            print("couldn't remove from list?!");
        }
        Destroy(mat);
    }

    public void Apply_And_Animate_DissolveMatToChildren(GameObject parentObj)
    {
        Material clonedMat = new Material(dissolveMat); // Destroy(clonedMat)
        listOfClonedMats.Add(clonedMat);

        foreach (Transform child in parentObj.transform.GetComponentsInChildren<Transform>())
        {
            GameObject childGameObj = child.gameObject;
            if (childGameObj.CompareTag("Untagged") || childGameObj.CompareTag("PlayerEyes")) // not a hitbox or hurtbox, etc.
            {
                //print("test! - got pased tag check for Dissolve logic");
                SkinnedMeshRenderer renderer = childGameObj.GetComponent<SkinnedMeshRenderer>();
                if (renderer == null) { continue; }
                // note: uses SkinMeshRenderer
                renderer.sharedMaterial = clonedMat;

            }
        }

        AnimateDissolveMatOnObj(parentObj, clonedMat);
    }
}
