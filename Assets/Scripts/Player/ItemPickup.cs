using UnityEngine;
using TMPro;

public class ItemPickup : MonoBehaviour
{
    private int snowCounter = 0;
    public TMP_Text counterText;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Snowball") && collision.gameObject.activeSelf == true)
        {
            collision.gameObject.SetActive(false);
            snowCounter += 1;
            counterText.text = "Snow: " + snowCounter;
        }
    }
}
