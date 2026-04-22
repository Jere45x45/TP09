using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Resta : MonoBehaviour
{
    public TMP_InputField input_num1;
    public TMP_InputField input_num2;
    public TextMeshProUGUI txt_Resultado;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Restar()
    {   
        int num1 = int.Parse(input_num1.text);
        int num2 = int.Parse(input_num2.text);
        int resultado = num1 - num2;

        if (resultado < 0) {
            txt_Resultado.text = "Error: Número negativo";
        } else {
            txt_Resultado.text = "Resultado: " + (num1 - num2).ToString();
        }

    }
}
