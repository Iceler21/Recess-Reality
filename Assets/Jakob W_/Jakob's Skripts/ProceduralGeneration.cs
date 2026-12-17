using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
public class
TestProceduralGeneration : MonoBehaviour
{
    [SerializeField] int width, height, Range;
    [SerializeField] GameObject[] Rooms;
    [SerializeField] GameObject[] Stuf;
    [SerializeField] Transform Grid;
    
    void Awake()
    {
        Grid sceneGrid = FindAnyObjectByType<Grid>();

        if (sceneGrid != null)
        {
            transform.SetParent(sceneGrid.transform, true);
        }
        else
        {
            Debug.LogWarning("No Grid");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) 
        { 
            SpawnNextRoom();
            Debug.Log("I See You");
        }
        
    }
    private void SpawnNextRoom()
    {
        
        var element = Rooms[Random.Range(0, Rooms.Length)];

        Vector3 spawnPosition = transform.position + new Vector3(Range * width, 0f, 1f);
        

        Vector2 checkSize = new Vector2(width/2 * 0.5f, 0.5f); 
        Collider2D hit = Physics2D.OverlapBox(spawnPosition, checkSize, 0f);
        Debug.Log("well, i got this far");
        if (hit != null) 
        { Debug.Log("I Dont WANNA"); return; }

        Instantiate(element, spawnPosition, Quaternion.identity, Grid);
        Debug.Log("Its hitting");

        GameObject playerObj = GameObject.FindWithTag("Player");
        spawnStuf();
    }
    void spawnStuf()
    {


        Vector3 SpawnPosition = transform.position + new Vector3(Range * width, 5f, 1f);

        int currentDifficulty = 0;
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            counter playerCounterComponent = playerObj.GetComponent<counter>();
            if (playerCounterComponent != null)
            {
                currentDifficulty = playerCounterComponent.kingkong;
            }
        }

        int spawnAmount = 1 + (currentDifficulty / 2);
        for (int i = 0; i < spawnAmount; i++)
        {
            var element = Stuf[Random.Range(0, Stuf.Length)];
            Instantiate(element, SpawnPosition, Quaternion.identity);
        }
    }


}