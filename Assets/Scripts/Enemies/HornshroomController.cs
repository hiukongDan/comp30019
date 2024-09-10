using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HornshroomController : MonoBehaviour
{
    public int age = 1; // 1 for young, 2 for old
    private int status = 1; // 1-catalysis(origin) 2-Nourishment 3-Hypnosis 4-Inverse
    public GameObject ItemSpore;

    public int sporeTypeCollision = 1;

    private Material origin;
    private Material ps;
    private Material wisdom;
    private Material debris;

    public GameObject replacement;

    private float dropRadius = 1.0f;
  

    void Start()
    {
        origin = Resources.Load<Material>("Materials/Spores/Spore of Hornshroom");
        ps = Resources.Load<Material>("Materials/Spores/Peaceful Sleep");
        wisdom = Resources.Load<Material>("Materials/Spores/Wisdom");
        debris = Resources.Load<Material>("Materials/Spores/Debris");

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        if(other.CompareTag("projectile")) {
            sporeTypeCollision = other.gameObject.GetComponent<MovingForward>().SporeType;
        }

        if (sporeTypeCollision == 1) {
            if (status == 1) {
                SetUpDropItem(origin);
            } else if (status == 2) {
                SetUpDropItem(wisdom);
            } else if (status == 3) {
                SetUpDropItem(ps);
            } else if (status == 4) {
                SetUpDropItem(debris);
            }
        } else if (sporeTypeCollision == 2) {
            status = 2;
        } else if (sporeTypeCollision == 3) {
            status = 3;
        } else if (sporeTypeCollision == 4) {
            status = 4;
            gameObject.SetActive(false);
            replacement.SetActive(true);
        }
    }

    private void SetUpDropItem (Material m) {

        float randomX = Random.Range(-dropRadius, dropRadius);
        float randomZ = Random.Range(-dropRadius, dropRadius);
        Vector3 loc = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        GameObject drop_item = Instantiate(ItemSpore, loc, Quaternion.identity);
        drop_item.SetActive(false);
        drop_item.tag = "item";

        Renderer dropRenderer = drop_item.GetComponent<Renderer>();

        if (dropRenderer != null) {
            dropRenderer.material = m; 
        } 

        drop_item.SetActive(true);
    }
}
