using UnityEngine;

public class ModeUI : MonoBehaviour
{
    private Animator anim;
    private SpriteRenderer sR;

    void Start()
    {
        anim = GetComponent<Animator>();
        sR = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Player_Movement.formConversion == true)
        {
            anim.SetBool("ModeUI", true);
        }
        else
        {
            anim.SetBool("ModeUI", false);
        }
        if(Player_Movement.Can_formConversion == false)
        {
            sR.color = new Color(0.7f, 0.7f, 0.7f, 1f);
        }
        else
        {
            sR.color = Color.white;
        }
    }
}
