using UnityEngine;
using TMPro;
using System.Collections;

public class EducationPopup : MonoBehaviour
{
    public TextMeshProUGUI popupText;
    public GameObject popupPanel;

    void Start()
    {
        popupPanel.SetActive(false);
    }

    public void ShowFact(WasteType type)
    {
        switch(type)
        {
            case WasteType.Organic:
                popupText.text = "Organic Waste!\nOrganic waste produces harmful methane gas!";
                break;
            case WasteType.Recyclable:
                popupText.text = "Recyclable Waste!\nRecycling 1 ton of paper saves 17 trees!";
                break;
            case WasteType.Hazardous:
                popupText.text = "Hazardous Waste!\nHazardous waste poisons groundwater!";
                break;
        }
        StartCoroutine(ShowAndHide());
    }

    IEnumerator ShowAndHide()
    {
        popupPanel.SetActive(true);
        yield return new WaitForSeconds(3f);
        popupPanel.SetActive(false);
    }
}