using UnityEngine;

[CreateAssetMenu(fileName = "CellPaletteSettings", menuName = "Settings/CellPaletteSettings")]
public class CellPaletteSettings : ScriptableObject
{
    [SerializeField] private Material _primaryCellMat;
    [SerializeField] private Material _secondaryCellMat;
    
    [SerializeField] private Material _selectMat;
    [SerializeField] private Material _moveMat;
    [SerializeField] private Material _attackMat;
    [SerializeField] private Material _moveAttackMat;
    
    public Material PrimaryCellMat => _primaryCellMat;
    public Material SecondaryCellMat => _secondaryCellMat;

    public Material SelectMat => _selectMat;
    public Material MoveMat => _moveMat;
    public Material AttackMat => _attackMat;
    public Material MoveAttackMat => _moveAttackMat;
    
}