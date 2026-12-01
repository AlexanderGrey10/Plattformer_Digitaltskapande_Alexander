using JetBrains.Annotations;
using UnityEngine;

public class Dontdestroy : MonoBehaviour
{
    private void Awake()
    {
        int numberOfInstaces = FindObjectsByType<Dontdestroy>().Length;
        
        if (numberOfInstaces > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(this);
        }
        
    }
    public void DestroyGameObject()
    {
        Destroy(gameObject);
    }

}
