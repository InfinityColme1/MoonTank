using UnityEngine;

public class GoalTile : MonoBehaviour, IInteractuable
{
    [SerializeField] private GoalType goalType = GoalType.FinishLine;
    private enum GoalType 
    { 
        FinishLine,
        NextZone
    }

    public void Interact(PlayerController player)
    {
        if (goalType == GoalType.NextZone)
        {
            GameManager.instance.MoveToNextZone();
        }
        else 
        {
            GameManager.instance.OnLoadLevel(false);
        }

            Destroy(this.gameObject);
    }

    public void Use()
    {
        return;
    }
}
