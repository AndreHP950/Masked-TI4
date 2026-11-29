
using UnityEngine;
using System.Collections.Generic;

public class DissolveController : MonoBehaviour
{
    public static DissolveController instance;
    public List<Renderer> objectRenderers = new List<Renderer>();
    public float dissolveSpeed = 0.5f;

    private List<Material> materials = new List<Material>();

    private float dissolveAmount = 0f;
    public bool isDissolving = false;

    void Start()
    {
        instance = this;
        foreach (Renderer objRenderer in objectRenderers)
        {
            foreach (Material mat in objRenderer.materials)
            {
                materials.Add(mat);
                mat.SetFloat("_DisolveAmmount", 0f);
            }
        }
    }

    void Update()
    {
        if (isDissolving)
        {
            dissolveAmount += dissolveSpeed * Time.deltaTime;
            dissolveAmount = Mathf.Clamp01(dissolveAmount);

            foreach (Material mat in materials)
            {
                mat.SetFloat("_DisolveAmmount", dissolveAmount);
            }

            if (dissolveAmount >= 1f)
            {
                isDissolving = false;
            }
        }


    }

    public void Dissolve()
    {
        if (dissolveAmount < 1f)
        {
            isDissolving = true;
        }
    }

    public bool FoiDisolvido()
    {
        return isDissolving;
    }

    public void ResetDissolve()
    {
        isDissolving = false;
        dissolveAmount = 0f;

        foreach (Material mat in materials)
        {
            mat.SetFloat("_DisolveAmmount", 0f);
        }
    }
}
