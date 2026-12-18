using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChipBetting : MonoBehaviour
{
    [Header("Solde")]
    [SerializeField] private int startingBalance = 100;

    [Header("Textes (optionnels)")]
    [SerializeField] private TMP_Text balanceText; // jetons disponibles
    [SerializeField] private TMP_Text betText;     // total posé sur le tapis

    public int Balance { get; private set; }
    public int CurrentBet { get; private set; }

    // Les autres scripts (ChipButton, BetPileDisplay) s'abonnent pour se mettre à jour
    public event Action Changed;

    private readonly Dictionary<int, int> chipCounts = new Dictionary<int, int>();

    private void Awake()
    {
        Balance = startingBalance;
        Notify();
    }

    // Nombre de jetons de cette valeur actuellement posés sur le tapis
    public int GetCount(int value)
    {
        return chipCounts.TryGetValue(value, out int n) ? n : 0;
    }

    // Ajoute de la valeur à la mise (prend les jetons du solde)
    public void AddChip(int value)
    {
        if (value <= 0 || Balance < value) return;

        Balance -= value;
        CurrentBet += value;
        chipCounts[value] = GetCount(value) + 1;
        Notify();
    }

    // Enlève de la valeur à la mise (rend les jetons au solde)
    public void RemoveChip(int value)
    {
        if (GetCount(value) <= 0) return;

        Balance += value;
        CurrentBet -= value;
        chipCounts[value]--;
        Notify();
    }

    // Reprend tous les jetons posés
    public void ClearBet()
    {
        Balance += CurrentBet;
        ResetBet();
        Notify();
    }

    // À appeler en fin de tour : 0 = perdu, 4 = mise x4, etc.
    public void ResolveBet(int multiplier)
    {
        Balance += CurrentBet * multiplier;
        ResetBet();
        Notify();
    }

    private void ResetBet()
    {
        CurrentBet = 0;
        chipCounts.Clear();
    }

    private void Notify()
    {
        if (balanceText != null) balanceText.text = Balance.ToString();
        if (betText != null) betText.text = CurrentBet.ToString();
        Changed?.Invoke();
    }
}
