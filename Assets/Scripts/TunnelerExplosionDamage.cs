using UnityEngine;
using System.Collections;
public class TunnelerExplosionDamage : MonoBehaviour
{
    public GameObject player;
    public bool hitPlayer;
    private Animator anim;
    void Start()
    {
        player = GameObject.Find("Player");
        hitPlayer = false;
        anim = GetComponent<Animator>();
        StartCoroutine(ExplosionAnimation());
    }
    IEnumerator ExplosionAnimation()
    {
        anim.SetTrigger("Explosion");
        yield return new WaitForSeconds(0.21f);
        Destroy(gameObject);
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Player")&&hitPlayer==false)
        {
            col.gameObject.GetComponent<Player>().health -= 1;
            col.gameObject.GetComponent<Rigidbody2D>().AddForce(((Vector2)col.transform.position - (Vector2)transform.position).normalized * 6f, ForceMode2D.Impulse);
            hitPlayer = true;
        }
    }
}