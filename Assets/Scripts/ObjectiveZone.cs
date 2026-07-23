using UnityEngine;

public class ObjectiveZone : MonoBehaviour
{
    [SerializeField] private GameObject r_objectiveCheck;
    [SerializeField] private GameObject b_objectiveCheck;
    [SerializeField] private GameObject y_objectiveCheck;

    private void OnTriggerEnter(Collider other)
    {
        if (gameObject.CompareTag("Red"))
        {
            r_objectiveCheck.SetActive(true);
        }

        if (gameObject.CompareTag("Blue"))
        {
            b_objectiveCheck.SetActive(true);
        }

        if (gameObject.CompareTag("Yellow"))
        {
            y_objectiveCheck.SetActive(true);
        }
    }
}
