using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NPCTrigger : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI triggerText;
    [SerializeField] GameObject minigamePanel;
    [SerializeField] PlayerController playerController;

    bool playerInRange;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && playerInRange == true)
        {
            minigamePanel.SetActive(true);
            playerController.gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            triggerText.gameObject.SetActive(true);
            playerInRange = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            triggerText.gameObject.SetActive(false);
            playerInRange = false;
        }
    }
}
