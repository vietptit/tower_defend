using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CardSelector : MonoBehaviour
{
    [System.Serializable]
    public class CardSetup
    {
        public string cardName; 
        public VisualCard cardObject;
        public bool isEnabled; 
    }

    [Header("Cấu hình 7 thẻ")]
    [Tooltip("Kéo 7 thẻ vào đây và tick chọn những thẻ muốn bật")]
    public List<CardSetup> cards = new List<CardSetup>();
    CardRowManager cardRowManager;

    void Awake()
    {
        cardRowManager=GetComponent<CardRowManager>();
    }

    [ContextMenu("GetCard")]
    void GetCard()
    {
        List<VisualCard> visualCards= new List<VisualCard>();
        visualCards.AddRange(GetComponentsInChildren<VisualCard>(true));
        cards.Clear();
        foreach(var hit in visualCards)
        {
            CardSetup cardSetup= new CardSetup();
            cardSetup.cardName=hit.gameObject.name;
            cardSetup.cardObject=hit;
            cards.Add(cardSetup);
        }
        
    }

    void Start()
    {
        // ApplyCardSettings();
    }

    void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            ApplyCardSettings();
        }
    }

    // Hàm xử lý logic Bật/Tắt thẻ moio khi apply xong cx phải cập nhật luôn ở car row
    public void ApplyCardSettings()
    {
        List<VisualCard> visualCards= new List<VisualCard>();
        foreach (var card in cards)
        {
           
            if (card.cardObject != null) 
            {
                
                card.cardObject.gameObject.SetActive(card.isEnabled);
                if (card.isEnabled)
                {
                    visualCards.Add(card.cardObject);
                }
            }
        }

        cardRowManager.SetUpCard(visualCards);

    }

   
}
