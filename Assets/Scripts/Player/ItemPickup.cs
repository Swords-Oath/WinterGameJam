using UnityEngine;
using TMPro;

public class ItemPickup : MonoBehaviour
{
    private int snowCounter = 0;
    public TMP_Text counterText;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Snowball") && collision.gameObject.activeSelf == true && CheckInventorySpaceFull())
        {
            collision.gameObject.SetActive(false);
            AddSnow(1);
        }
    }

    #region ChangeSnowAmount
    public void AddSnow(int additionalSnow)
    {
        if (CheckInventorySpace(10))
        {
            snowCounter += additionalSnow;
            counterText.text = "Snow: " + snowCounter;
        }
    }

    public void RemoveSnow(int additionalSnow) 
    {
        snowCounter -= additionalSnow;
        counterText.text = "Snow: " + snowCounter;
    }
    #endregion

    #region CheckInventorySpace
    public bool CheckInventorySpaceFull()
    {
        if (snowCounter < 10)
            return true;
        else return false;
    }

    public bool CheckInventorySpace(int checkNum)
    {
        if (snowCounter <= checkNum)
            return true;
        else return false;
    }
    #endregion

    #region CheckSnowSupply
    public bool CheckSnowSupplyEmpty()
    {
        if (snowCounter > 0)
            return true;
        else return false;
    }

    public bool CheckSnowSupply(int checkNum)
    {
        if(snowCounter >= checkNum)
            return true;
        else return false;
    }
    #endregion
}
