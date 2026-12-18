using UnityEngine;
using UnityEngine.UI;

public class SymbolSelector : MonoBehaviour
{
    [SerializeField] private Image[] symbolImages;      // les Images des 4 boutons
    [SerializeField] private Sprite[] normalSprites;    // image normale de chaque bouton (même ordre)
    [SerializeField] private Sprite[] selectedSprites;  // image "enfoncée" de chaque bouton (même ordre)

    // Symbole choisi par le joueur (-1 = aucun)
    public int SelectedSymbol { get; private set; } = -1;

    private void Start()
    {
        RefreshVisuals();
    }

    // Appelée par chaque bouton, avec son numéro (0 à 3)
    public void OnSymbolClicked(int index)
    {
        SelectedSymbol = index;
        Debug.Log($"Bouton {index + 1} clic");
        RefreshVisuals();
    }

    private void RefreshVisuals()
    {
        for (int i = 0; i < symbolImages.Length; i++)
        {
            symbolImages[i].sprite = (i == SelectedSymbol) ? selectedSprites[i] : normalSprites[i];
        }
    }
}