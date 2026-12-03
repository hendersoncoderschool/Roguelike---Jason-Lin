using UnityEngine;
using System.Collections;
public class TowerShoot : MonoBehaviour
{
    public GameObject towerBullet;
    public float fireRate;
    void Start()
    {
        StartCoroutine(Firerate());
    }
    IEnumerator Firerate()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireRate);
            Quaternion firstBulletRotation = transform.rotation * Quaternion.Euler(0, 0, 90f);
            Vector2 firstSpawnPos = transform.position + (-transform.right * 0.5f);
            GameObject firstNewBullet = Instantiate(towerBullet, firstSpawnPos, firstBulletRotation);
            //firstNewBullet.transform.Translate(firstNewBullet.transform.up);
            Quaternion secondBulletRotation = transform.rotation * Quaternion.Euler(0, 0, 270f);
            Vector2 secondSpawnPos = transform.position + (transform.right * 0.5f);
            GameObject secondNewBullet = Instantiate(towerBullet, secondSpawnPos, secondBulletRotation);
            //secondNewBullet.transform.Translate(secondNewBullet.transform.up);
        }
    }
}