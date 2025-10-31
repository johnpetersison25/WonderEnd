using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;



public class CardController : MonoBehaviour
{
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform gridTransform;
    [SerializeField] private Sprite[] sprites;

    [SerializeField] private GameObject cardGame;
    [SerializeField] private GameObject onTriggerForNextEvent;

    private bool playSfx = false;



    private List<Sprite> spritePairs;

    Card firstSelected;
    Card secondSelected;

    int matchCounts;

    private void Start()
    {
        onTriggerForNextEvent.SetActive(false);
        cardGame.SetActive(false);

        PrepareSprites();
        CreateCards();
    }

    private void PrepareSprites()
    {
        spritePairs = new List<Sprite>();

        // Make sure each sprite appears twice (for pairs)
        foreach (Sprite s in sprites)
        {
            spritePairs.Add(s);
            spritePairs.Add(s);
        }

        ShuffleSprites(spritePairs);
    }

    private void CreateCards()
    {
        // Create exactly as many cards as there are sprite pairs
        for (int i = 0; i < spritePairs.Count; i++)
        {
            GameObject card = Instantiate(cardPrefab, gridTransform);
            card.GetComponent<Card>().SetIconSprite(spritePairs[i]);
            card.GetComponent<Card>().controller = this;

        }
    }

    public void SetSelected(Card card)
    {
        if (card.isSelected == false)
        {
            card.Show();

            if (firstSelected == null)
            {
                firstSelected = card;
                return;
            }

            if (secondSelected == null)
            {
                secondSelected = card;
                StartCoroutine(CheckMatching(firstSelected, secondSelected));
                firstSelected = null;
                secondSelected = null;
            }
        }
    }

    IEnumerator CheckMatching(Card a, Card b)
    {
        yield return new WaitForSeconds(0.3f);
        if (a.iconSprite == b.iconSprite)
        {
            //Matched
            matchCounts++;
            if (matchCounts == spritePairs.Count / 2)
            {
                // level complete animation
                PrimeTween.Sequence.Create()
                    .Chain(PrimeTween.Tween.Scale(gridTransform, Vector3.one * 1.2f, 0.2f, ease: PrimeTween.Ease.OutBack))
                    .Chain(PrimeTween.Tween.Scale(gridTransform, Vector3.one, 0.1f));


                playSfx = true;
                if(playSfx)
                {
                    playSfx = false;

                    if (AudioManager.instance != null)
                    {
                        AudioManager.instance.PlaySFX(AudioManager.instance.minigameWin);
                    }
                }

                StartCoroutine(MinigameFinish());
              
            }


        }
        else
        {
            //flip them back
            a.Hide();
            b.Hide();
        }
    }
    private void ShuffleSprites(List<Sprite> spriteList)
    {
        for (int i = spriteList.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            Sprite temp = spriteList[i];
            spriteList[i] = spriteList[randomIndex];
            spriteList[randomIndex] = temp;
        }
    }


    IEnumerator MinigameFinish()
    {
        onTriggerForNextEvent.SetActive(true);

        yield return new WaitForSeconds(1.5f);
        Destroy(cardGame);
        Destroy(gameObject);

    }
}
