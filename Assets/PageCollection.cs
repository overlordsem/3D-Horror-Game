using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PageCollection : MonoBehaviour
{
    private int Page = 0;

    public TextMeshProUGUI pageText;

    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == "Page")
        {
            Page++;
            pageText.text = "Pages: " + Page.ToString();
            Debug.Log(Page);
            Destroy(other.gameObject);
        }
        if(Page == 5)
        {
            SceneManager.LoadScene("Win Screen");
        }
    }
}
