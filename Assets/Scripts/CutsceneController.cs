using UnityEngine;
using UnityEngine.Playables;

[RequireComponent(typeof(PlayableDirector))]
public class CutsceneController : MonoBehaviour
{
    [Header("Referências do Jogador")]
    public MonoBehaviour playerMovementScript; // Arraste o script PlayerPlatformer2D do Player
    public Rigidbody2D playerRigidbody;        // Arraste o Rigidbody2D do Player

    [Header("Opcional: Pausar Inimigos Durante a Cena")]
    public MonoBehaviour[] enemyScripts;       // Arraste o EnemyPatrol se quiser pausar o cogumelo também

    private PlayableDirector director;

    void Awake()
    {
        director = GetComponent<PlayableDirector>();
    }

    void OnEnable()
    {
        director.played += OnCutsceneStarted;
        director.stopped += OnCutsceneStopped;
    }

    void OnDisable()
    {
        director.played -= OnCutsceneStarted;
        director.stopped -= OnCutsceneStopped;
    }

    void Start()
    {
        // Garante o travamento caso o Playable Director tenha "Play On Awake" marcado
        if (director.state == PlayState.Playing)
        {
            SetGameplayLocked(true);
        }
    }

    private void OnCutsceneStarted(PlayableDirector obj)
    {
        SetGameplayLocked(true);
    }

    private void OnCutsceneStopped(PlayableDirector obj)
    {
        SetGameplayLocked(false);
    }

    private void SetGameplayLocked(bool locked)
    {
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = !locked;
        }

        // Zera a velocidade horizontal para o personagem não deslizar se estava andando
        if (locked && playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = new Vector2(0f, playerRigidbody.linearVelocity.y);
        }

        if (enemyScripts != null)
        {
            for (int i = 0; i < enemyScripts.Length; i++)
            {
                if (enemyScripts[i] != null)
                    enemyScripts[i].enabled = !locked;
            }
        }
    }
}