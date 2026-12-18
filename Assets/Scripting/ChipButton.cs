using UnityEngine;
using UnityEngine.UI;
using TMPro;

// À mettre sur chaque jeton du tapis (un par valeur : 1, 5, 10, 25...)
public class ChipButton : MonoBehaviour
{
    [Header("Valeur du jeton")]
    [SerializeField] private int value = 1;

    [Header("Sprites (remplace-les par les tiens)")]
    [SerializeField] private Sprite chipSprite;         // sprite normal du jeton
    [SerializeField] private Sprite unaffordableSprite; // optionnel : sprite quand le solde est trop bas

    [Header("Références")]
    [SerializeField] private ChipBetting betting;
    [SerializeField] private Button addButton;     // le jeton lui-même : ajoute de la valeur
    [SerializeField] private Button removeButton;  // optionnel : petit bouton "-" : enlève de la valeur
    [SerializeField] private Image chipImage;      // l'Image qui affiche le jeton

    [Header("Textes (optionnels)")]
    [SerializeField] private TMP_Text valueText;   // affiche la valeur du jeton
    [SerializeField] private TMP_Text countText;   // affiche "x3" = 3 jetons posés

    private void Awake()
    {
        if (addButton == null) addButton = GetComponent<Button>();
        if (chipImage == null) chipImage = GetComponent<Image>();

        if (addButton != null) addButton.onClick.AddListener(OnAdd);
        if (removeButton != null) removeButton.onClick.AddListener(OnRemove);

        if (valueText != null) valueText.text = value.ToString();
    }

    private void OnEnable()
    {
        if (betting == null) return;
        betting.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (betting != null) betting.Changed -= Refresh;
    }

    // Dans l'éditeur : le sprite change dès que tu le modifies dans l'Inspector
    private void OnValidate()
    {
        if (chipImage == null) chipImage = GetComponent<Image>();
        if (chipImage != null && chipSprite != null) chipImage.sprite = chipSprite;
    }

    private void OnAdd()    { betting.AddChip(value); }
    private void OnRemove() { betting.RemoveChip(value); }

    private void Refresh()
    {
        int count = betting.GetCount(value);
        bool canAfford = betting.Balance >= value;

        if (chipImage != null)
        {
            bool useAlt = !canAfford && unaffordableSprite != null;
            chipImage.sprite = useAlt ? unaffordableSprite : chipSprite;
        }

        if (addButton != null) addButton.interactable = canAfford;
        if (removeButton != null) removeButton.interactable = count > 0;
        if (countText != null) countText.text = count > 0 ? "x" + count : "";
    }
}
