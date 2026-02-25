using UnityEngine;

public class EndingPopupManager : MonoBehaviour
{
    public EndingPopupUI perfectPopup;
    public EndingPopupUI infectedPopup;
    public EndingPopupUI falseAccusationPopup;

    public void ShowEnding(EndingType type)
    {
        switch (type)
        {
            case EndingType.Perfect:
                perfectPopup.Show();
                break;

            case EndingType.InfectedInside:
                infectedPopup.Show();
                break;

            case EndingType.FalseAccusation:
                falseAccusationPopup.Show();
                break;
        }
    }
}