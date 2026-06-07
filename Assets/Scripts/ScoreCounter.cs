using UnityEngine;
using UnityEngine.UI;

public class ScoreCounter : MonoBehaviour
{

    public Text scoreNumber;
    public static int coinAmount;

    void Start()
    {
        scoreNumber = GetComponent<Text>();
    }

    void Update()
    {
        scoreNumber.text = coinAmount.ToString();
    }

    

}
