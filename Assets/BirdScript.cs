using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;
    public LogicScript logic;
    public bool birdIsAlive = true;
    public AudioSource deathSound;

    public Sprite[] birdSprites; 
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // ربط سكريبت التحكم الرئيسي بالطائر
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // جلب صورة الطائر عند بداية اللعبة
        UpdateBirdSkin();
    }
 
    void Update()
    {
        // تحديث صورة الطائر بشكل فوري أثناء التواجد في المتجر
        if (Time.timeScale == 0f)
        {
            UpdateBirdSkin();
        }

        // كود الطيران عند الضغط على مسافة
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive && Time.timeScale == 1f)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
    }

    public void UpdateBirdSkin()
{
    int selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 0);

    Debug.Log("Updating Bird Skin To: " + selectedCharacter);

    SpriteRenderer sr = GetComponent<SpriteRenderer>();

    sr.sprite = birdSprites[selectedCharacter];
}
    private void OnCollisionEnter2D(Collision2D collision)
{
    Debug.Log("Hit: " + collision.gameObject.name);

    if (deathSound != null)
        deathSound.Play();

    logic.DamagePlayer();
}
}