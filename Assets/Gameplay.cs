using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

[System.Serializable]
public class Card
{
    public enum Suit { Clubs, Diamonds, Hearts, Spades }
    public enum Rank { Ace = 1, Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King }
    public Suit suit;
    public Rank rank;
    public Sprite cardSprite;

    public Card(Suit s, Rank r)
    {
        suit = s;
        rank = r;
    }

    public int GetPokDengValue()
    {
        if (rank >= Rank.Jack) return 0;
        if (rank == Rank.Ace) return 1;
        return (int)rank;
    }

    public string GetCardName()
    {
        return rank.ToString() + " of " + suit.ToString();
    }
}

public class Gameplay : MonoBehaviour
{
    [Header("UI References")]
    public Button butDeal;
    public Image imgPlayerCard1;
    public Image[] imgCard = new Image[4];
    public TextMeshProUGUI txtPlayerScore;
    public TextMeshProUGUI txtAIScore;
    public TextMeshProUGUI txtResult; // เพิ่มบรรทัดนี้

    [Header("Card Sprites")]
    public Sprite[] cardSprites = new Sprite[52];
    public Sprite cardBackSprite;
    private object imgPlayerCardl;

    private List<Card> deck = new List<Card>();
    private List<Card> playerHand = new List<Card>();
    private List<Card> aiHand = new List<Card>();

    void Start()
    {
        butDeal.onClick.AddListener(DealCards);
    }

    void CreatDeck()
    {
        deck.Clear();
        for (int suit = 0; suit < 4; suit++)
        {
            for (int rank = 1; rank <= 13; rank++)
            {
                Card newCard = new Card((Card.Suit)suit, (Card.Rank)rank);
                int spriteIndex = suit * 13 + (rank - 1);
                if (spriteIndex < cardSprites.Length && cardSprites[spriteIndex] != null)
                {
                    newCard.cardSprite = cardSprites[spriteIndex];

                }
                deck.Add(newCard);
            }
        }
    }

    void ShuffleDeck()
    {
        for (int i = 0; i < deck.Count; i++)
        {
            Card temp = deck[i];
            int randomIndex = Random.Range(i, deck.Count);
            deck[i] = deck[randomIndex];
            deck[randomIndex] = temp;
        }
    }

    void ClearHands()
    {
        playerHand.Clear();
        aiHand.Clear();
    }

    void DealCards()
    {
        ClearHands();
        for (int i = 0; i < 2; i++)
        { 
            playerHand.Add(DrawCard());
            aiHand.Add(DrawCard());
        }
        UpdateImges();
        UpdateScore(); // เรียกใช้เมธอดที่ถูกต้อง
    }

    void UpdateScore()
    {
        int playerScore = playerHand.Sum(card => card.GetPokDengValue()) % 10;
        int aiScore = aiHand.Sum(card => card.GetPokDengValue()) % 10;
        txtPlayerScore.text = $"Player: {playerScore}";
        txtAIScore.text = $"AI: {aiScore}";

        // แสดงผลผู้ชนะ
        if (playerScore > aiScore)
            txtResult.text = "Player Wins!";
        else if (playerScore < aiScore)
            txtResult.text = "AI Wins!";
        else
            txtResult.text = "Draw!";
    }

    Card DrawCard()
    {
        if (deck.Count == 0)
        { 
            CreatDeck();
            ShuffleDeck();
        }
        Card drawnCard = deck[0];
        deck.RemoveAt(0);
        return drawnCard;
    }

    void UpdateImges()
    {
        for (int i = 0; i < 2; i++)
        {
            imgCard[i].sprite = playerHand[i].cardSprite;
            imgCard[i + 2].sprite = aiHand[i].cardSprite;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
