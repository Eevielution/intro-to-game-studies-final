using UnityEngine;

public class CactusLogic : MonoBehaviour
{
    public PlaceableWrapper pw;
    public LayerMask bulletLayer;
    public float bulletRadius;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pw = gameObject.GetComponent<PlaceableWrapper>();
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, bulletRadius, bulletLayer);
        foreach(Collider col in hitColliders)
        {
            BulletMove bm = col.gameObject.GetComponent<BulletMove>();

            if(bm.attackPlayer)
            {
                pw.health -= bm.damage;

                if(pw.hasThorns && bm.ogParent)
                {
                    bm.ogParent.GetComponent<BasicEnemyLogic>().health -= bm.damage;

                    bm.ogParent.GetComponent<BasicEnemyLogic>().checkForDeath();
                }

                Destroy(bm.gameObject);

                if(pw.health <= 0)
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    void OnCollisionEnter(Collision col)
    {
        Debug.Log("collision entered " + col.gameObject.tag);

        if(col.gameObject.tag == "player")
        {
            col.gameObject.GetComponent<PlayerMovement>().hasThorns = true;
        } else if(col.gameObject.tag == "gunTurret" || col.gameObject.tag == "attackPlant" || col.gameObject.tag == "composter")
        {
           col.gameObject.GetComponent<PlaceableWrapper>().hasThorns = true;
        } 
    }

    void OnCollisionExit(Collision col)
    {
        if(col.gameObject.tag == "player")
        {
            col.gameObject.GetComponent<PlayerMovement>().hasThorns = false;
        } else if(col.gameObject.tag == "gunTurret" || col.gameObject.tag == "attackPlant" || col.gameObject.tag == "composter")
        {
            col.gameObject.GetComponent<PlaceableWrapper>().hasThorns = false;
        }
    }
}
