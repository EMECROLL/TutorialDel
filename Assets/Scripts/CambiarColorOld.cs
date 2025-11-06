using UnityEngine;

public class CambiarColor : MonoBehaviour
{
    private void Awake()
    {
        Debug.Log("Cargar elementos esenciales del objeto");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Estado inicial del objeto");
    }

    // Update is called once per frame
    void Update()
    {
        /* Let's check some
		 * input from keyboard
		 * and change colors! */
        if (Input.GetKeyDown(KeyCode.R))
        {
            this.GetComponent<SpriteRenderer>().color = Color.red;
        }

        if (Input.GetKeyDown(KeyCode.Y))
        {
            this.GetComponent<SpriteRenderer>().color = Color.yellow;
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            this.GetComponent<SpriteRenderer>().color = Color.cyan;
        }

        if (Input.GetKeyDown(KeyCode.G))
        {
            this.GetComponent<SpriteRenderer>().color = Color.green;
        }
    }
}
