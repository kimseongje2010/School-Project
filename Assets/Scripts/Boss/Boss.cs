using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Categorization;

public class Boss : MonoBehaviour
{
    public static Boss Instance{ get; private set; }

    public event Action<float> BossHit;
    public event Action OnBossDeath;
    public enum BossState
    {
        Idle,
        StartAttack,
        Telegraph,
        Attacking,
        Recovery,
        Dead,
        Init
    }
    public BossState bossState;
    public float hp;

    [SerializeField] private GameObject player;
    public float maxHp = 5000;
    [SerializeField] private float attackStartDelay = 1f;
    [SerializeField] private float attackTelegraphDelay = 1f;
    [SerializeField] private float attackRecoverDelay = 1f;

    [Space (0.2f)]
    [Header ("Laser Attack")]
    [SerializeField] private Vector3 LAPos;
    [SerializeField] private float LSDuration = 4f;
    private BossLaserSweep LS;
    
    [Space (0.2f)]
    [Header ("Bullet Hell")]
    [SerializeField] private Vector3 BHPos;
    [SerializeField] private float BHDuration = 4f;
    private BossBulletHell BH;
    
    [Space (0.2f)]
    [Header ("Missile Barrage")]
    [SerializeField] private Vector3 MBPos;
    [SerializeField] private float MBDuration = 2f;
    private BossMissileBarrage MB;
    
    [Space (0.2f)]
    [Header ("Laser Hell")]
    [SerializeField] private Vector3 LHPos;
    [SerializeField] private float LHDuration = 2f;
    private BossLaserHell LH;
    
    [Space (0.2f)]
    [Header ("Area Attack")]
    [SerializeField] private Vector3 AAPos;
    [SerializeField] private float AADuration= 2f;
    private BossAreaAttack AA;

    private BossInit bossInit;
    private BossFloat bossFloat;
    private List<Func<IEnumerator>> attacks = new();
    private Vector3 initPos;
    private float t = 0;

    private void Awake()
    {
        Instance = this;
        hp = maxHp;
        bossInit = GetComponent<BossInit>();
        bossFloat = GetComponent<BossFloat>();
        LS = GetComponent<BossLaserSweep>();
        BH = GetComponent<BossBulletHell>();
        MB = GetComponent<BossMissileBarrage>();
        LH = GetComponent<BossLaserHell>();
        AA = GetComponent<BossAreaAttack>();

        bossState = BossState.Init;

        attacks.Add(LaserSweep);
        attacks.Add(BulletHell); 
        attacks.Add(MissileAttack);
        attacks.Add(LaserHell);
        attacks.Add(AreaAttack);
    }

    private void Start()
    {
        initPos = transform.position;
    }

    private void Update()
    {
        bool isDead = hp <= 0;
        
        if (isDead)
        {
            OnBossDeath.Invoke();
        }
        if (bossState == BossState.Idle && !isDead)
        {
            DoAttack();
        }

        t += Time.deltaTime;
    }

    private void DoAttack()
    {
        int idx = UnityEngine.Random.Range(0, attacks.Count);

        StartCoroutine(attacks[idx]());
    }

    private IEnumerator MoveTo(Vector3 targetPos, float time)
    {
        t = 0;
        Vector3 pos = transform.position;

        while (t <= time)
        {
            transform.position = Vector3.Lerp(pos, targetPos, Mathf.SmoothStep(0f, 1f, t / time));
            yield return null;
        }

        yield return null;
    }

    private IEnumerator LaserSweep()
    {
        bossState = BossState.StartAttack;
        Debug.Log("laser attack started!");
        StartCoroutine(MoveTo(LAPos, 0.5f));
        bossFloat.SetMovementActive(false);
        yield return new WaitForSeconds(attackStartDelay);

        // Telegraph
        bossState = BossState.Telegraph;
        LS.origin = LAPos;
        LS.PrepareAttack(LSDuration);
        // Debug.Log("position set");
        yield return new WaitForSeconds(attackTelegraphDelay);

        // Attack
        bossState = BossState.Attacking;
        LS.StartAttack();
        yield return new WaitForSeconds(LSDuration);

        // Recovery
        bossState = BossState.Recovery;
        LS.EndAttack();
        StartCoroutine(MoveTo(initPos, 0.5f));
        bossFloat.SetMovementActive(true);
        yield return new WaitForSeconds(attackRecoverDelay);

        bossState = BossState.Idle;
    }

    private IEnumerator BulletHell()
    {
        bossState = BossState.StartAttack;
        Debug.Log("bullet hell attack started!");
        StartCoroutine(MoveTo(BHPos, 0.5f));
        bossFloat.SetMovementActive(false);
        yield return new WaitForSeconds(attackStartDelay);

        // Telegraph
        bossState = BossState.Telegraph;
        BH.StartAttack(attackTelegraphDelay);   // 불렛스프레드 안에 텔레그래프 기능이 있음
        yield return new WaitForSeconds(attackTelegraphDelay);

        // Attack
        bossState = BossState.Attacking;
        yield return new WaitForSeconds(BHDuration);

        // Recovery
        bossState = BossState.Recovery;
        BH.EndAttack();
        StartCoroutine(MoveTo(initPos, 0.5f));
        bossFloat.SetMovementActive(true);
        yield return new WaitForSeconds(attackRecoverDelay);

        bossState = BossState.Idle;
    }

    private IEnumerator MissileAttack()
    {
        bossState = BossState.StartAttack;
        Debug.Log("missile barrage attack started!");
        StartCoroutine(MoveTo(MBPos, 0.5f));
        bossFloat.SetMovementActive(false);
        yield return new WaitForSeconds(attackStartDelay);

        // Attack
        bossState = BossState.Attacking;
        MB.StartAttack();
        yield return new WaitForSeconds(MBDuration);

        // Recovery
        bossState = BossState.Recovery;
        BH.EndAttack();
        StartCoroutine(MoveTo(initPos, 0.5f));
        bossFloat.SetMovementActive(true);
        yield return new WaitForSeconds(attackRecoverDelay);

        bossState = BossState.Idle;
    }

    private IEnumerator LaserHell()
    {
        bossState = BossState.StartAttack;
        Debug.Log("Laser hell attack started!");
        StartCoroutine(MoveTo(LHPos, 0.5f));
        bossFloat.SetMovementActive(false);
        yield return new WaitForSeconds(attackStartDelay);

        // Telegraph
        bossState = BossState.Telegraph;
        LH.StartAttack(attackTelegraphDelay);   // 불렛스프레드 안에 텔레그래프 기능이 있음
        yield return new WaitForSeconds(attackTelegraphDelay);

        // Attack
        bossState = BossState.Attacking;
        yield return new WaitForSeconds(LHDuration);

        // Recovery
        bossState = BossState.Recovery;
        LH.EndAttack();
        StartCoroutine(MoveTo(initPos, 0.5f));
        bossFloat.SetMovementActive(true);
        yield return new WaitForSeconds(attackRecoverDelay);

        bossState = BossState.Idle;
    }

    private IEnumerator AreaAttack()
    {
        bossState = BossState.StartAttack;
        Debug.Log("Area attack started!");
        StartCoroutine(MoveTo(AAPos, 0.5f));
        bossFloat.SetMovementActive(false);
        yield return new WaitForSeconds(attackStartDelay);

        // Telegraph
        bossState = BossState.Telegraph;
        AA.StartAttack(attackTelegraphDelay);   // 에어리어어택 안에 텔레그래프 기능이 있음
        yield return new WaitForSeconds(attackTelegraphDelay);

        // Attack
        bossState = BossState.Attacking;
        yield return new WaitForSeconds(AADuration);

        // Recovery
        bossState = BossState.Recovery;
        AA.EndAttack();
        StartCoroutine(MoveTo(initPos, 0.5f));
        bossFloat.SetMovementActive(true);
        yield return new WaitForSeconds(attackRecoverDelay);

        bossState = BossState.Idle;
    }

    public void BeReady()
    {
        bossState = BossState.Idle;
    }

    public void GetDamaged(float damage)
    {
        hp -= damage;
        BossHit?.Invoke(hp);
    }

    public void TakeSlashDamage()
    {
        GetDamaged(50f);
    }

    public void TakeBulletDamage()
    {
        GetDamaged(5f);
    }

    public void Die()
    {
        OnBossDeath?.Invoke();
    }
}
