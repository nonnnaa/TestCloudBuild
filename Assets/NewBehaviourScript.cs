using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private Button btn;

    [SerializeField] private TextMeshProUGUI scoreText;
    // Start is called before the first frame update

    private int score;
    void Start()
    {
        score = 0;
        btn.onClick.AddListener((() =>
        {
            score++;
            scoreText.text = "Score : " + score;
        }));
    }
}
