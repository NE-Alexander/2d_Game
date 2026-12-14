using UnityEngine;

public class CollectableScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlatformControler player = collision.GetComponent<PlatformControler>();

        if (player != null)
        {
            player.collectableCount++;
            this.gameObject.SetActive(false);
            Debug.Log("collected");
        }
    }
}
