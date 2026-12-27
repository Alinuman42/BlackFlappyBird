using System.Collections.Generic;
using UnityEngine;
public class SpawnManager : MonoBehaviour
{
 
    public GameObject[] PrefabObjects;

    [Header("Components of Objects")]
    [SerializeField] private Vector3 SpawnPoint = new Vector3(15f, 1f, 0f);
    [Range(1f, 15f)]
    [SerializeField] public float SpawnTriggerX = 7f;

    [Range(-50f, -15f)]
    [SerializeField] public float PositionDestroyX = -30f;

    List<GameObject> mylist = new List<GameObject>();



    [SerializeField] private GameObject currentMap;

    private void Start()
    {
        ActivateMap();
       
    }

    private void Update()
    {
        CheckDistance();
        DeactivateMap();
    }

    void ActivateMap()
    {
        if (PrefabObjects == null || PrefabObjects.Length == 0) return;

        int RandomNumber = Random.Range(0, PrefabObjects.Length);


        GameObject CloneMap = Instantiate(PrefabObjects[RandomNumber], SpawnPoint, Quaternion.identity);

        currentMap = CloneMap;

        mylist.Add(currentMap);



    }
    void DeactivateMap()
    {
   
        for (int i = mylist.Count -1 ; i >= 0; i--)
        {
            GameObject map = mylist[i]; 

            if(map == null)
            {
                mylist.RemoveAt(i);
                continue;
            }

            if(map.transform.position.x < PositionDestroyX)
            {
                Destroy(map);
                mylist.RemoveAt(i);
            }

        }






    }

    void CheckDistance()
    {
        if (currentMap == null) return;

        if(currentMap.transform.position.x <= SpawnTriggerX)
        {
            ActivateMap();
        }



    }


}
