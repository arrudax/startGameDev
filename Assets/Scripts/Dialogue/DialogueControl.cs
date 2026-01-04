using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueControl : MonoBehaviour
{
    [System.Serializable]
    public enum idiom
    {
        pt,
        eng,
        spa,
    }

    public idiom language;

    [Header("Components")]
    public GameObject dialogueObj;
    public Image profileSprite;
    public Text speechText;
    public Text actorNameText;

    [Header("Settings")]
    public float typingSpeed;

    private bool _isShowing;
    private int index;

    private string[] sentences;
    private string[] actorName;
    private Sprite[] actorProfile;

    public static DialogueControl instance;
    private Player player;

    private void Awake()
    {
        instance = this;
        player = FindObjectOfType<Player>();
    }

    public bool isShowing
    {
        get { return _isShowing; }
        set { _isShowing = value; }
    }
    IEnumerator TypeSentence()
    {
        foreach (char letter in sentences[index].ToCharArray())
        {
            speechText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
    public void NextSentence()
    {
        if (speechText.text == sentences[index])
            if (index < sentences.Length - 1)
            {
                index++;
                profileSprite.sprite = actorProfile[index];
                actorNameText.text = actorName[index];
                speechText.text = "";
                StartCoroutine(TypeSentence());
            }
            else
            {
                speechText.text = "";
                actorNameText.text = "";
                index = 0;
                dialogueObj.SetActive(false);
                sentences = null;
                _isShowing = false;
                player.isPaused = false;
            }
    }

    public void Speech(string[] text, string[] arrName, Sprite[] arrProfile)
    {
        if (!_isShowing)
        {
            dialogueObj.SetActive(true);
            sentences = text;
            actorName = arrName;
            actorProfile = arrProfile;
            profileSprite.sprite = actorProfile[index];
            actorNameText.text = actorName[index];
            StartCoroutine(TypeSentence());
            _isShowing = true;
            player.isPaused = true;
        }

    }
}
