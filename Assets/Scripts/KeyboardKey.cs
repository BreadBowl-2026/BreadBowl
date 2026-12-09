using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class KeyboardKey : MonoBehaviour
{
    [SerializeField] private string legend = "";
    [SerializeField] private TMP_Text text;
    [SerializeField] private SpriteRenderer border;
    [SerializeField] private Color lightUpColour = Color.blue;
    [SerializeField] private Color defaultColour = Color.black;
    KeyControl keyControl;
    private List<string> kneadingKeys = new List<string>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        legend = text.text.ToLower();
        PopulateKeyboardKeysList();

        string keyString = text.text.Trim().ToLower();
        if (keyString.Contains("lshift"))
        {
            keyControl = Keyboard.current.leftShiftKey;
        } else if (keyString.Contains("rshift"))
        {
            keyControl = Keyboard.current.rightShiftKey;
        } else
        {
            keyControl = Keyboard.current?[keyString] as KeyControl;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        if (keyControl != null && keyControl.isPressed)
        {
            text.color = lightUpColour;
            border.color = lightUpColour;
        }
        else
        {
            text.color = defaultColour;
            border.color = defaultColour;
        }
    }

    private void PopulateKeyboardKeysList()
    {
        kneadingKeys.Add("3");
        kneadingKeys.Add("4");
        kneadingKeys.Add("5");
        kneadingKeys.Add("6");
        kneadingKeys.Add("7");
        kneadingKeys.Add("8");
        kneadingKeys.Add("9");
        kneadingKeys.Add("0");
        kneadingKeys.Add("E");
        kneadingKeys.Add("R");
        kneadingKeys.Add("T");
        kneadingKeys.Add("Y");
        kneadingKeys.Add("U");
        kneadingKeys.Add("I");
        kneadingKeys.Add("O");
        kneadingKeys.Add("D");
        kneadingKeys.Add("F");
        kneadingKeys.Add("G");
        kneadingKeys.Add("H");
        kneadingKeys.Add("J");
        kneadingKeys.Add("K");
        kneadingKeys.Add("C");
        kneadingKeys.Add("V");
        kneadingKeys.Add("B");
        kneadingKeys.Add("N");
        kneadingKeys.Add("M");
        kneadingKeys.Add("SPACE");

    }
}
