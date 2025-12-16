using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class Knife : MonoBehaviour
{
    public static event Action OnLogHitted;

    public float ThrowForce;

    private Rigidbody2D _rigidbody;
    private BoxCollider2D _collider;
    private bool _throw = true;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Fruit>())
        {
            Destroy(collision.gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        List<GameObject> knives = new List<GameObject>();

        if (collision.gameObject.GetComponent<Log>())
        {
            knives.Add(gameObject);
            foreach (var knife in knives)
            {
                
            }
            OnLogHitted?.Invoke();
            transform.parent = collision.gameObject.transform;
            _collider.isTrigger = true;
            _throw = true;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && _throw)
        {
            _rigidbody.linearVelocity = Vector2.up * ThrowForce;
            _throw = false;
        }
    }
}
