using UnityEngine;

public class BasicSoundsHandler : MonoBehaviour
{
    public PlayerControl PlayerControl;
   
    public float speed;
    public GameObject player;
    public PlayerControl Checker;
    public bool isWalking2;
    public bool isJumping;
    public bool isDashing;
    [Header("AudioClips")]
    public AudioSource audioSource;
    public AudioClip walkClip;
    public AudioClip jumpClip;
    public AudioClip dashClip;
    public AudioClip succsefulParryClip;
   

    public AudioClip currentClip;
    void Start()
    {
        Checker = player.GetComponent<PlayerControl>();
        

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        isJumping = Checker.jumpBool;
        isWalking2 = Checker.isWalking;
        isDashing = Checker.dashing;
        WalkChecker();
        JumpChecker();
        DashChecker();       

    }
    void WalkChecker()
    {
        if (isWalking2)
        {
            if(!audioSource.isPlaying || audioSource.clip != walkClip) 
            {
                audioSource.clip = walkClip;
                audioSource.loop = true;
                audioSource.Play();
            }
            

        }
        else
        {
            if(audioSource.isPlaying && audioSource.clip == walkClip)
            {
                audioSource.Stop();
            }
            
        }
    }
    void JumpChecker()
    {
        if (isJumping)
        {
            if(!audioSource.isPlaying || audioSource.clip != jumpClip) 
            {
                audioSource.clip = jumpClip;
                audioSource.loop = false;
                audioSource.Play();
            }
            

        }
        else
        {
            if(audioSource.isPlaying && audioSource.clip == jumpClip)
            {
                audioSource.Stop();
            }
            
        }
    }
    void DashChecker()
    {
        if (isDashing)
        {
            if (!audioSource.isPlaying || audioSource.clip != dashClip)
            {
                audioSource.clip = dashClip;
                audioSource.loop = false;
                audioSource.Play();
            }


        }
        else
        {
            if (audioSource.isPlaying && audioSource.clip == dashClip)
            {
                audioSource.Stop();
            }

        }
    }
}
