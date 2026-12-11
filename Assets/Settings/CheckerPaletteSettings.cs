using UnityEngine;

[CreateAssetMenu(fileName = "CheckerPaletteSettings", menuName = "Settings/CheckerPaletteSettings")]
public class CheckerPaletteSettings : ScriptableObject
{
    [SerializeField] private Material _onePlayer;
    [SerializeField] private Material _twoPlayer;
    
    public Material OnePlayer => _onePlayer;
    public Material TwoPlayer => _twoPlayer;
}