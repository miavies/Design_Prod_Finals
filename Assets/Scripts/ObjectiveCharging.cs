using TMPro;
using UnityEngine;

public class ObjectiveCharging : MonoBehaviour
{
    [SerializeField] private GameObject b_objectiveCheck;
    [SerializeField] private GameObject y_objectiveCheck;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TextMeshProUGUI objectiveStatus;

    private float chargeTime;
    // Update is called once per frame
    void Update()
    {
        if(b_objectiveCheck.activeInHierarchy && y_objectiveCheck.activeInHierarchy)
        {
            chargeTime += Time.deltaTime / 2;
            if (chargeTime >= 100)
            {
                chargeTime = 100;
                winPanel.SetActive(true);
            }
            objectiveStatus.text = chargeTime.ToString("F0") + "%";
        }
    }
}
