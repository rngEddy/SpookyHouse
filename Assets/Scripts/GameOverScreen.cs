using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverScreen : MonoBehaviour
{
    public GameObject button;

    public void SetUp()
    {
        button.SetActive(true);
        gameObject.SetActive(true);
    }
}
