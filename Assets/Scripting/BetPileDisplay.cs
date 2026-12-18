using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class PileLevel
{
    public int minBet;   // à partir de cette mise...
    public Sprite sprite; // ...ce sprite est affiché
}

// Affiche sur le tapis un tas de jetons dont le sprite change selon la mise totale
public class BetPileDisplay : MonoBehaviour
{
    [SerializeField] private ChipBetting betting;
    [SerializeField] private Image pileImage;
    [SerializeField] private Sprite emptySprite;   // sprite quand la mise vaut 0 (vide = image cachée)
    [SerializeField] private PileLevel[] levels;   // ex : 1 -> pile_1, 25 -> pile_2, 100 -> pile_3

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

    private void Refresh()
    {
        int bet = betting.CurrentBet;
        Sprite chosen = null;
        int best = -1;

        // Prend le palier le plus élevé atteint par la mise
        foreach (PileLevel level in levels)
        {
            if (level.sprite != null && bet >= level.minBet && level.minBet > best)
            {
                best = level.minBet;
                chosen = level.sprite;
            }
        }

        if (bet <= 0) chosen = emptySprite;

        pileImage.sprite = chosen;
        pileImage.enabled = chosen != null;
    }
}
