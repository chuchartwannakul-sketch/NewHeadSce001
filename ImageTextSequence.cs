using UnityEngine;
using TMPro;

[CreateAssetMenu(menuName = "Game/ImageTextSequence")]
public class ImageTextSequence : ScriptableObject
{
    public Sprite[] images;
    [TextArea(2, 4)] public string[] texts;
}
