using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Ej_Decrementar : MonoBehaviour
{
    public TMP_InputField input_Numero;
    public TextMeshProUGUI txt_Resultado;
    int numero;
    int cantidadDeToquesDelBoton;

    // Start is called before the first frame update
    void Start()
    {
        txt_Resultado.gameObject.SetActive(false);
    }

    public void ShowOperationsResults()
    {
        numero = int.Parse(input_Numero.text);
        if(numero - cantidadDeToquesDelBoton > 0)
        {
        cantidadDeToquesDelBoton = cantidadDeToquesDelBoton + 1;
        txt_Resultado.gameObject.SetActive(true);
        txt_Resultado.text = (numero - cantidadDeToquesDelBoton).ToString();  
        }
    }
}
