using UnityEngine;
using UnityEngine.UI;

public class SymbolSelector : MonoBehaviour
{
    [SerializeField] private Image[] symbolImages;   // les Images des 4 boutons
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = new Color(1f, 0.85f, 0.3f); // doré

    // Symbole choisi par le joueur (-1 = aucun). Lisible par les autres scripts plus tard.
    public int SelectedSymbol { get; private set; } = -1;

    // Appelée par chaque bouton, avec son numéro (0 à 3)
    public void OnSymbolClicked(int index)
    {
        SelectedSymbol = index;
        Debug.Log($"Bouton {index + 1} clic");

        // Surligne le bouton choisi, remet les autres en blanc
        for (int i = 0; i < symbolImages.Length; i++)
        {
            symbolImages[i].color = (i == index) ? selectedColor : normalColor;
        }
    }
}