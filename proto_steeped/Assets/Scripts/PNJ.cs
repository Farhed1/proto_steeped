using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "SO_[NomDuPNJ]", menuName = "Scriptable Objects/PNJ")]
public class PNJ : ScriptableObject
{
    public string pnjName;
    public int pnjAge;

    //public List de ses phrases et le moment où le pnj demande les boissons

    public Sprite pnjSpriteUI;
    
}
