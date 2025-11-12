using System;
using UnityEngine;

public class Player : MonoBehaviour
{

    private Rigidbody2D corpo;
    private Animator anim;
    public float velocidade = 2.0f;
    private SpriteRenderer sprite;

    //confere do pulo

    public Transform confere_o_chao;
    public LayerMask layerDoChao;
    
    void Start()
    {
        anim = GetComponent<Animator>();
        corpo = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        //pega o input
        float horizontal = Input.GetAxis("Horizontal");
        //Debug.Log(horizontal);

        // processa o input
        Pular();
        Atacar();

        corpo.linearVelocity = new Vector2(horizontal * velocidade, corpo.linearVelocity.y); //(x,y)- (-1,0)
        Flip(horizontal);
        anim.SetFloat("speed", Math.Abs(horizontal)); // |-1| ou |1| = 1


        if (corpo.linearVelocity.y < 0)
        {
            anim.SetBool("Caindo", true);
        }
    
        CuidarDasLayers();
    }

    private void Flip(float horizontal)
    {
        if (horizontal > 0)
        {
            sprite.flipX = false;
        }
        else if (horizontal < 0)
        {
            sprite.flipX = true;
        }
    }
    private void Pular()
    {
        if (Input.GetKeyDown(KeyCode.Space) && EstounoChao())
        {
            corpo.AddForce(new Vector2(0, 300.0f));
            anim.SetTrigger("Pular");
        }
    }
    
    private void Atacar()
    {
        if (Input.GetKeyDown(KeyCode.Z) && EstounoChao())
        {
            anim.SetTrigger("Atacar");
            corpo.linearVelocity = Vector2.zero;
        }
    }

    private bool EstounoChao()
    {
        if (corpo.linearVelocity.y <= 0)
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(confere_o_chao.position, 0.5f, layerDoChao);
           
            for (int i = 0; i < colliders.Length; i++)
            {
                anim.SetBool("Caindo",false);
                return true;
            }
        }
        return false;
    }
    
    private void CuidarDasLayers()
    {
        if (!EstounoChao())
        {
            anim.SetLayerWeight(1, 1);
        }
        else
        {
            anim.SetLayerWeight(1, 0);
        }
    }
}
