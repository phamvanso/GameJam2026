using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace Scene_Main
{
    public class CardIdPopupUI : MonoBehaviour
    {
        public Image avatarImage;
        public TMP_Text nameTxt;
        public TMP_Text IdTxt;
        public TMP_Text jobTxt;
        
        public void ShowPopup(Sprite avtSprite)
        {
            gameObject.SetActive(true);
            avatarImage.sprite = avtSprite;
            nameTxt.text = "Name: " + GetRandomPlayerName();
            IdTxt.text = "ID: " + Random.Range(1000000, 9999999); 
            jobTxt.text = "Job: " +  GetRandomOccupation();
        }
        
        PlayerName GetRandomPlayerName()
        {
            PlayerName[] values = (PlayerName[])Enum.GetValues(typeof(PlayerName));
            return values[UnityEngine.Random.Range(0, values.Length)];
        }
        
        Occupation GetRandomOccupation()
        {
            Occupation[] values = (Occupation[])Enum.GetValues(typeof(Occupation));
            return values[Random.Range(0, values.Length)];
        }
    }
}



