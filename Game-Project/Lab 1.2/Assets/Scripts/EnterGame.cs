using UnityEngine;

public class EnterGame : MonoBehaviour
{
    public Canvas GameMenu;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameMenu != null)
            {
                GameMenu.enabled = true;
                Debug.Log("🚀 Player entered the wall trigger! Canvas enabled: " + GameMenu.enabled);
            }
            else
            {
                Debug.LogError("❌ GameMenu Canvas is not assigned!");
            }
            
            AirplaneController ctrl = other.GetComponent<AirplaneController>();
            if (ctrl != null)
            {
                ctrl.StopPlane();
                Debug.Log("✈️ Airplane stopped!");
            }
            
            gameObject.SetActive(false);
        }
    }
}
