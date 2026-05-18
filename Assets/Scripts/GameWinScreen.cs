using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameWinScreen : MonoBehaviour
{
    public GameObject button;

   public void SetUp()
    {
        button.SetActive(true);
        gameObject.SetActive(true);
    }
}
