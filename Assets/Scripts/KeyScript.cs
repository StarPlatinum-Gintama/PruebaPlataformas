using UnityEngine;

public class KeyScript : MonoBehaviour
{
    public bool HasKey;

    private void OnTriggerEnter2D (Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            gameObject.SetActive(false);
        }
    }
}
