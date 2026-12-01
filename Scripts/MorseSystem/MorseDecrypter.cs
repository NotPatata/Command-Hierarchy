using UnityEngine;

public class MorseDecrypter : MonoBehaviour
{
    public string FullCode;
    public string DecryptedCode;

    [ContextMenu("Decrypt FullCode")]
    public void DecryptCode()
    {
        DecryptedCode = string.Empty;
        Decrypt(FullCode);
    }
    public void Decrypt(string code)
    {
        string[]CodeWords = code.Split("/");
        int i = 0;
        foreach (string word in CodeWords)
        { 
            string[] WordLetters = CodeWords[i].Split(" ");
            foreach (string letter in WordLetters)
            {
                DecryptedCode += DecryptLetter(letter);
            }
            DecryptedCode += " ";
            i++;
        }
        
    }
    private string DecryptLetter(string letter)
    {
        string decodedLetter = null;
        switch (letter)
        {
            case "._":    decodedLetter = "A"; break;
            case "_...":  decodedLetter = "B"; break;
            case "_._.":  decodedLetter = "C"; break;
            case "_..":   decodedLetter = "D"; break;
            case ".":     decodedLetter = "E"; break;
            case ".._.":  decodedLetter = "F"; break;
            case "__.":   decodedLetter = "G"; break;
            case "....":  decodedLetter = "H"; break;
            case "..":    decodedLetter = "I"; break;
            case ".___":  decodedLetter = "J"; break;
            case "_._":   decodedLetter = "K"; break;
            case "._..":  decodedLetter = "L"; break;
            case "__":    decodedLetter = "M"; break;
            case "_.":    decodedLetter = "N"; break;
            case "___":   decodedLetter = "O"; break;
            case ".__.":  decodedLetter = "P"; break;
            case "__._":  decodedLetter = "Q"; break;
            case "._.":   decodedLetter = "R"; break;
            case "...":   decodedLetter = "S"; break;
            case "_":     decodedLetter = "T"; break;
            case ".._":   decodedLetter = "U"; break;
            case "..._":  decodedLetter = "V"; break;
            case ".__":   decodedLetter = "W"; break;
            case "_.._":  decodedLetter = "X"; break;
            case "_.__":  decodedLetter = "Y"; break;
            case "__..":  decodedLetter = "Z"; break;
            case ".____": decodedLetter = "1"; break;
            case "..___": decodedLetter = "2"; break;
            case "...__": decodedLetter = "3"; break;
            case "...._": decodedLetter = "4"; break;
            case ".....": decodedLetter = "5"; break;
            case "-....": decodedLetter = "6"; break;
            case "__...": decodedLetter = "7"; break;
            case "___..": decodedLetter = "8"; break;
            case "____.": decodedLetter = "9"; break;
            case "_____": decodedLetter = "0"; break;
        }
        return decodedLetter;
    }
}
