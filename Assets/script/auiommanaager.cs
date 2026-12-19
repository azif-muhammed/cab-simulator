using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class auiommanaager : MonoBehaviour
{
    public static auiommanaager am;
    public AudioSource bgmSource;
    public AudioClip bgmClip,gamebgm,mouseclicksound,moneybggm,rewardclaim;
    private void Awake()
    {
        if(am == null)
        {

            am = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded; 
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene,LoadSceneMode mode)
    {
        AudioClip newclip;
        if(scene.buildIndex==3)
        {
            newclip = gamebgm;
        }
        else
        {
            newclip = bgmClip;
        }
        if (bgmSource.clip != newclip)
        {
            bgmSource.clip = newclip;
            bgmSource.Play();
        }
    }
}
