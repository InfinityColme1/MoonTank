using UnityEngine;

public abstract class Colorable : MonoBehaviour
{
    [SerializeField] protected GameColors currentColor;
    [SerializeField] private Sprite redSprite;
    [SerializeField] private Sprite greenSprite;
    [SerializeField] private Sprite blueSprite;

    public enum GameColors
    {
        Red,
        Green,
        Blue
    }


    public GameColors getColor()
    {
        return currentColor;
    }


    public void ChangeColor()
    {
        switch (currentColor) 
        {
            case GameColors.Red:
                currentColor = GameColors.Green;
                InternalColorChange(greenSprite);
                break;
            case GameColors.Green:
                currentColor = GameColors.Blue;
                InternalColorChange(blueSprite);
                break;
            case GameColors.Blue:
                currentColor = GameColors.Red;
                InternalColorChange(redSprite);
                break;
        }
        
    }

    protected abstract void InternalColorChange(Sprite newSprite);
}
