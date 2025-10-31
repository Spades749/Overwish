using System.Collections;
using UnityEngine;

public class ShowUI : MonoBehaviour
{
    public GameObject uiObject;
    public GameObject playerObject;

    private void Start()
    {
        uiObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == playerObject)
        {
            Debug.Log("Contact avec le joueur !");
            uiObject.SetActive(true);
            StartCoroutine(HideUIAfterDelay());
        }
    }

    private IEnumerator HideUIAfterDelay()
    {
        yield return new WaitForSeconds(5);
        uiObject.SetActive(false);
        Destroy(gameObject);
    }
}

