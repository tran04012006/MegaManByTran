using System;
using System.Collections;
using UnityEngine;
using Random = System.Random;

public class UFO_stand_controller : MonoBehaviour
{
    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Vector3 originalPos;
    public GameObject beforeDisappearEffect;
    public GameObject DisapearEffect;
    public float lifeTime = 2f;
    private AudioSource _audioSource;
    public AudioClip brokenUFO;
    public AudioClip explosion;


    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        originalPos = transform.position;
        _audioSource = GetComponent<AudioSource>();
       
        
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _audioSource.loop = true;
            _audioSource.clip = brokenUFO;
            _audioSource.Play();
            StartCoroutine(Broken());
            GameObject tmp = Instantiate(beforeDisappearEffect, gameObject.transform.position, Quaternion.identity);
            Destroy(tmp, lifeTime);
        }
    }

    IEnumerator Broken()
    {
        //chop tat
        float second = 0;
        while (second < lifeTime)
        {
            sr.enabled = false;
            yield return new WaitForSeconds(0.5f);
            sr.enabled = true;
            yield return new WaitForSeconds(0.5f);
            second++;
        }
        yield return StartCoroutine(Disappear());
    }

    IEnumerator Disappear()
    {
        _audioSource.PlayOneShot(explosion);
        Instantiate(DisapearEffect, gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
        yield return null;
    }
}
