using UnityEngine;

public class MorseEncrypter : MonoBehaviour
{
    public string Message;
    public string EncryptedCode;

    [ContextMenu("Encrypt Message")]
    public void EncryptCode()
    {
        EncryptedCode = string.Empty;
        Encrypt(Message);
    }
    public void Encrypt(string code)
    {
        string[] CodeWords = code.Split(" ");
        int i = 0;
        foreach (string word in CodeWords)
        {
            char[] WordLetters = CodeWords[i].ToCharArray();
            foreach (char Character in WordLetters)
            {
                string leter = Character.ToString();
                EncryptedCode += EncryptLetter(leter);
                EncryptedCode += " ";
            }
            EncryptedCode += "/";
            i++;
        }

    }
    private string EncryptLetter(string letter)
    {
        string codedLetter = null;
        switch (letter)
        {
            case "A": codedLetter = "._";    break;
            case "B": codedLetter = "_...";  break;
            case "C": codedLetter = "_._.";  break;
            case "D": codedLetter = "_..";   break;
            case "E": codedLetter = ".";     break;
            case "F": codedLetter = ".._.";  break;
            case "G": codedLetter = "__.";   break;
            case "H": codedLetter = "....";  break;
            case "I": codedLetter = "..";    break;
            case "J": codedLetter = ".___";  break;
            case "K": codedLetter = "_._";   break;
            case "L": codedLetter = "._..";  break;
            case "M": codedLetter = "__";    break;
            case "N": codedLetter = "_.";    break;
            case "O": codedLetter = "___";   break;
            case "P": codedLetter = ".__.";  break;
            case "Q": codedLetter = "__._";  break;
            case "R": codedLetter = "._.";   break;
            case "S": codedLetter = "...";   break;
            case "T": codedLetter = "_";     break;
            case "U": codedLetter = ".._";   break;
            case "V": codedLetter = "..._";  break;
            case "W": codedLetter = ".__";   break;
            case "X": codedLetter = "_.._";  break;
            case "Y": codedLetter = "_.__";  break;
            case "Z": codedLetter = "__..";  break;
            case "1": codedLetter = ".____"; break;
            case "2": codedLetter = "..___"; break;
            case "3": codedLetter = "...__"; break;
            case "4": codedLetter = "...._"; break;
            case "5": codedLetter = "....."; break;
            case "6": codedLetter = "-...."; break;
            case "7": codedLetter = "__..."; break;
            case "8": codedLetter = "___.."; break;
            case "9": codedLetter = "____."; break;
            case "0": codedLetter = "_____"; break;
            default:  codedLetter = "#";     break;
        }
        return codedLetter;
    }
}
