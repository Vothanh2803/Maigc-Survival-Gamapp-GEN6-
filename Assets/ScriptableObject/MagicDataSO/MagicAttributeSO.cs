using UnityEngine;

[CreateAssetMenu(fileName = "Attribute_Data", menuName = "Magic/Attribute")]
public class MagicAttributeSO : ScriptableObject
{
    [Header("Info")]
    public string attributeName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Compile System Tag")]
    public string compilationTag; 

    [Header("Visual")]
    public Sprite attributeSprite;
}