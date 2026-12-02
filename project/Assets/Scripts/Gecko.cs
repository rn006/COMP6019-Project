using System.Collections;
using UnityEngine;
using UnityEngine.AI;
public class Gecko : MonoBehaviour
{
    Transform player;
    NavMeshAgent nav;
    public Animator animator;

    int hp = 100;

    bool canBeHit = true;
    bool aggravated = false;

    float runSpeed = 3.5f;
    float slowSpeed = 1f;
    float slowDuration = 2f;
    float escapeDistance = 3f;
    float maxDistance = 8f;

    Vector3 startPosition;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        nav = GetComponent<NavMeshAgent>();
    }

    // Start is called once before the first execution of Update
    void Start()
    {
        nav.speed = runSpeed;
        nav.stoppingDistance = 0;
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (canBeHit && player)
        {
            if (aggravated && nav.isOnNavMesh)
            {
                Vector3 direction = transform.position - player.position;
                Vector3 destination = transform.position + direction.normalized * escapeDistance;
                Vector3 offset = destination - startPosition;
                if (offset.magnitude > maxDistance)
                {
                    destination = startPosition + offset.normalized * maxDistance;
                }

                NavMeshHit hit;
                if (NavMesh.SamplePosition(destination, out hit, escapeDistance, NavMesh.AllAreas))
                {
                    if (Vector3.Distance(startPosition, hit.position) <= maxDistance)
                    {
                        nav.SetDestination(hit.position);
                    }
                }
            }
        }
    }

    public void Aggravate()
    {
        if (!aggravated && canBeHit)
        {
            aggravated = true;
            animator.SetBool("Aggravated", true);
            StartCoroutine("SlowDownCycle");
        }
    }

    IEnumerator SlowDownCycle()
    {
        while (canBeHit && player)
        {
            yield return new WaitForSeconds(Random.Range(2f, 7f));

            nav.speed = slowSpeed;
            animator.SetBool("Slowed", true);

            yield return new WaitForSeconds(slowDuration);

            nav.speed = runSpeed;
            animator.SetBool("Slowed", false);
        }
    }

    public void Hit(int _damage)
    {
        //If we can be hit
        if (canBeHit)
        {
            //Remove _damage value from hp
            hp -= _damage;

            Gecko[] geckos = FindObjectsByType<Gecko>(FindObjectsSortMode.None);
            foreach (Gecko gecko in geckos)
            {
                gecko.Aggravate();
            }

            //If hp is less than 1
            if (hp < 1)
            {
                canBeHit = false;
                StopAllCoroutines();
                nav.enabled = false;

                animator.SetBool("Slowed", false);
                animator.SetTrigger("Dead");

                //Add to every animal script
                GameManager.instance.challengeTracker.EnemyKilled();
                GameManager.instance.questTracker.EnemyKilled();

                //Destroy after death animation
                Destroy(gameObject, 2f);
            }
        }
    }
}