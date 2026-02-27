using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clicker : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // If you click
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // If you clicked on a block
            if (Physics.Raycast(ray, out hit))
            {
                Block block = hit.collider.GetComponent<Block>();
                if (block != null)
                {
                    // Call block's specific OnClicked method
                    block.OnClicked();
                }
            }
        }
    }
}
