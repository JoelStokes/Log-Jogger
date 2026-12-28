using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StoreManager : MonoBehaviour
{
    public GameObject[] SkinButtons;

    public SkinLoader storeMole;
    //public GameObject Sparkles;   //Play sparkles over mole every time skin changed
    public Sprite checkmarkSprite;  // Check next to selected skin for clarity

    public TextMeshProUGUI WormCount;
    
    private SaveManager saveManager;
    private float volume;

    public AudioClip PurchaseSFX;
    public AudioClip SelectSFX;
    public AudioClip ErrorSFX;
    public AudioClip HomeSFX;
    public TextMeshProUGUI RGBName;
    public Animator hintAnim;

    private List<Image> lockSprites = new List<Image>();  // spriteRenderers for all corner locks, used to fill checkmark when selected

    void Start()
    {
        saveManager = GameObject.Find("SaveManager").GetComponent<SaveManager>();

        for (int i=0; i<SkinButtons.Length; i++){
            SetSprite(i);
            SetButtonDetails(i);
        }

        SetNewWormCount();

        volume = saveManager.state.sfxVolume;
    }

    public void SkinClicked(int index){
        //Handle secret skin first
        if (index == 12){
            if (saveManager.state.secretBeaten){
                SetNewSkin(index);
                AudioSource.PlayClipAtPoint(SelectSFX, Camera.main.transform.position, volume);
            } else {
                AudioSource.PlayClipAtPoint(ErrorSFX, Camera.main.transform.position, volume);
                hintAnim.SetBool("Open", true);
            }
        } else if (saveManager.IsSkinOwned(index)){  //If owned, change current skin. If not, check price vs current worm count. If enough, subtract worms & buy skin
            SetNewSkin(index);
            AudioSource.PlayClipAtPoint(SelectSFX, Camera.main.transform.position, volume);
        } else {
            int cost = int.Parse(SkinButtons[index].transform.Find("Price").gameObject.GetComponent<TextMeshProUGUI>().text);

            if (saveManager.state.wormCount >= cost){
                saveManager.UnlockSkin(index);
                saveManager.state.wormCount -= cost;
                SetNewPurchase(index);
                saveManager.Save();
                AudioSource.PlayClipAtPoint(PurchaseSFX, Camera.main.transform.position, volume);
            } else {
                AudioSource.PlayClipAtPoint(ErrorSFX, Camera.main.transform.position, volume);
            }
        }
    }

    private void SetButtonDetails(int index){
        //If owned, hide lock & text, set button to white
        if (index == 12){
            if (saveManager.state.secretBeaten){
                RGBName.text = "RGB";
                if (saveManager.state.currentSkin == index)
                {
                    lockSprites[index].enabled = true;
                    lockSprites[index].sprite = checkmarkSprite;
                } else
                {
                    lockSprites[index].enabled = false;
                }
                SkinButtons[index].transform.Find("Price").gameObject.SetActive(false);
                SkinButtons[index].GetComponent<Image>().color = Color.white;
            } else {
                RGBName.text = "???";
            }
        } else if (saveManager.IsSkinOwned(index)){
            if (saveManager.state.currentSkin == index)
            {
                lockSprites[index].enabled = true;
                lockSprites[index].sprite = checkmarkSprite;
            } else
            {
                lockSprites[index].enabled = false;
            }
            SkinButtons[index].transform.Find("Price").gameObject.SetActive(false);

            SkinButtons[index].GetComponent<Image>().color = Color.white;
        }
    }

    private void SetNewSkin(int index){ // Swap checkmark sprite, save skin index, and update the shop mole
        lockSprites[saveManager.state.currentSkin].enabled = false;
        saveManager.state.currentSkin = index;
        lockSprites[index].enabled = true;
        lockSprites[index].sprite = checkmarkSprite;
        storeMole.UpdateSkin();
    }

    private void SetNewPurchase(int index){
        SetButtonDetails(index);
        SetNewSkin(index);
        SetNewWormCount();
    }

    private void SetNewWormCount(){
        WormCount.text = "Worms: " + saveManager.state.wormCount.ToString();
    }

    public void CloseHint(){
        hintAnim.SetBool("Open", false);
    }

    public void SetSprite(int index)    // Add Lock sprite to current sprite list to prevent repeated gameObject find calls
    {
        lockSprites.Add(SkinButtons[index].transform.Find("Lock").gameObject.GetComponent<Image>());
    }
}
