using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    void Update()
    {
      if (Input . GetKeyDown(KeyCode.G))
        {
            Physics2D.gravity = -Physics2D.gravity;
        }
        }
    }
