using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField] private TextMeshProUGUI redAmmoAmmount;
    [SerializeField] private TextMeshProUGUI greenAmmoAmmount;
    [SerializeField] private TextMeshProUGUI blueAmmoAmmount;

    [SerializeField] private Image itemDisplay;

    [SerializeField] private TextMeshProUGUI moves;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    private void Start()
    {
        ClearItemDisplay();
    }

    public void UpdateRedAmmo(int ammount) 
    {
        redAmmoAmmount.text = ammount.ToString();
    }

    public void UpdateGreenAmmo(int ammount) 
    {
        greenAmmoAmmount.text = ammount.ToString();
    }

    public void UpdateBlueAmmo(int ammount) 
    {
        blueAmmoAmmount.text = ammount.ToString();
    }

    public void SetItemDisplay(Sprite item) 
    {
        itemDisplay.sprite = item;
        itemDisplay.enabled = true;
    }

    public void ClearItemDisplay() 
    {
        itemDisplay.enabled = false;
    }

    public void UpdateMoves(int ammount) 
    {
        moves.text = ammount.ToString();
    }
}
