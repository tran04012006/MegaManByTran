using System;
using System.Collections;
using TMPro;
using UnityEngine;

    public class Type  : MonoBehaviour
    {
        public TextMeshProUGUI textMeshPro;
        public AudioSource TypingSource; 
        public float typingSpeed = 0.05f;
        public AudioClip typing;
        public bool finish = false;


        private void Start()
        {
            TypingSource.clip = typing;
            TypingSource.loop = true;
        }

        public IEnumerator TypeSentence(string sentence)
        {
            finish = false;
            textMeshPro.text = "";
            TypingSource.Play();

            for (int i=0 ; i<sentence.Length ; i++)
            {
                char character = sentence[i];
                textMeshPro.text += character;
                yield return new WaitForSecondsRealtime(typingSpeed);
            }
            TypingSource.Stop();
            finish = true;
        }
    }
