using UnityEngine;

public class MainMenuScript : MonoBehaviour
{
    public GameObject menuUI; 
    public GameObject shopUI; 

public BirdScript bird;
    void Start()
    {
        // إيقاف اللعبة عند البداية حتى يختار اللاعب
        Time.timeScale = 0f; 
    }

    public void StartGame()
    {
        // تشغيل اللعبة وإخفاء قوائم البداية
        Time.timeScale = 1f; 
        menuUI.SetActive(false); 
        shopUI.SetActive(false); 
    }

    public void SetEasyDifficulty()
    {
        // مستوى الصعوبة السهل
        PlayerPrefs.SetFloat("Difficulty", 3f); 
        Debug.Log("Difficulty: Easy");
    }

    public void SetNormalDifficulty()
    {
        // مستوى الصعوبة المتوسط
        PlayerPrefs.SetFloat("Difficulty", 2f); 
        Debug.Log("Difficulty: Normal");
    }

    public void SetHardDifficulty()
    {
        // مستوى الصعوبة الصعب
        PlayerPrefs.SetFloat("Difficulty", 1f); 
        Debug.Log("Difficulty: Hard");
    }

    public void OpenShop()
    {
        // فتح واجهة المتجر
        menuUI.SetActive(false); 
        shopUI.SetActive(true);  
    }

    public void CloseShop()
    {
        // إغلاق واجهة المتجر
        shopUI.SetActive(false); 
        menuUI.SetActive(true);  
    }

    public void SelectCharacter(int characterIndex)
{
    PlayerPrefs.SetInt("SelectedCharacter", characterIndex);

    Debug.Log("Character Selected: " + characterIndex);

    if (bird != null)
    {
        bird.UpdateBirdSkin();
    }
}
}