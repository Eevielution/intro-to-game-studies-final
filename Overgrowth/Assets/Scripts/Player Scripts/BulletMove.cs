using System.Collections;
using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public GameObject ogParent;
    public Transform target;
    public float life;
    public int damage;
    public int speed;
    public bool attackPlayer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(timeToDeath());
        transform.LookAt(target);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    IEnumerator timeToDeath()
    {
        yield return new WaitForSeconds(life);
        Destroy(gameObject);
    }
}
