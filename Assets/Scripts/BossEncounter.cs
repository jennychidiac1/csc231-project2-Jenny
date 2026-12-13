using UnityEngine;
using UnityEngine.UI;

public class BossEncounter : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject boss;          
    [SerializeField] private GameObject healthBarRoot;
    [SerializeField] private Image healthFill;
    [SerializeField] private GameObject chest;         

    [Header("Dialogue")]
    [SerializeField] private string npcName = "Customer";
    [SerializeField] private string playerName = "Witch";
    [TextArea(2, 4)][SerializeField] private string[] orderLines;
    [TextArea(2, 4)][SerializeField] private string[] playerReplyLines;
    [TextArea(2, 4)][SerializeField] private string[] angryLines;

    private Enemy bossEnemy;
    private bool started;
    private bool fighting;

    void Start()
    {
        bossEnemy = boss.GetComponent<Enemy>();
        bossEnemy.enabled = false;               
        bossEnemy.OnDied += OnBossDefeated;
        healthBarRoot.SetActive(false);
        if (chest != null) chest.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (started) return;
        if (other.GetComponentInParent<PlayerHealth>() == null) return;
        if (DialogueManager.Instance == null || DialogueManager.Instance.IsActive) return;

        started = true;

       
        DialogueManager.Instance.Show(npcName, orderLines, () =>
            DialogueManager.Instance.Show(playerName, playerReplyLines, () =>
                DialogueManager.Instance.Show(npcName, angryLines, StartFight)));
    }

    void StartFight()
    {
       
        Behaviour idleScript = boss.GetComponent("NpcIdleVariety") as Behaviour;
        if (idleScript != null)
        {
            idleScript.enabled = false;
            Animator anim = boss.GetComponentInChildren<Animator>();
            if (anim != null) anim.ResetTrigger("Idle2");
        }

        bossEnemy.enabled = true;               
        healthBarRoot.SetActive(true);
        fighting = true;
    }

    void Update()
    {
        if (fighting && bossEnemy != null)
            healthFill.fillAmount = bossEnemy.Health01;
    }

    void OnBossDefeated()
    {
        fighting = false;
        healthBarRoot.SetActive(false);

        if (chest != null) chest.SetActive(true);   
        else EndScreens.Instance.ShowWin();         
    }
}