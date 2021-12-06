using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
[DisallowMultipleComponent]
public class CreatureController : MonoBehaviour
{

    // declare reference variables
    NavMeshAgent _agent;
    Animator _animator;
    Enemy _enemy;

    int isWalkingHash;
    int isRunningHash;
    int isEatingHash;

    public bool afraid;
    public bool aggressive;
    public float moveRange = 10.0f;

    // variables to store player input values
    Vector3 destination;
    bool isBusy = false;

    void OnDrawGizmosSelected() {
        //Draw a sphere that denotes move range
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, moveRange);
    }

    void Awake() {
        // initially set reference variables
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _enemy = GetComponent<Enemy>();

        // set the parameter hash references
        isWalkingHash = Animator.StringToHash("isWalking");
        isRunningHash = Animator.StringToHash("isRunning");
        isEatingHash = Animator.StringToHash("isEating");

    }

    // Update is called once per frame
    void Update()
    {
        // if walking, check if at final location
        if (_animator.GetBool(isWalkingHash)) { CheckLocation(); }
        if (!isBusy) {
            int actionNum = Random.Range(1, 3);
            //Debug.Log("actionNumber for " + name + ": " + actionNum);
            DoSomething(actionNum);
        }
    }

    // check distance from final location. If close, stop walking and become available.
    void CheckLocation() {
        //Debug.Log(_agent.remainingDistance);
        if (_agent.remainingDistance < 0.1) {
            isBusy = false;
            _animator.SetBool(isWalkingHash, false);
        }
    }

    void DoSomething(int num) {
        if (num == 1) {
            MoveSomewhere();
        }
        if (num == 2) {
            StartCoroutine(Eat());
        }
    }

    void MoveSomewhere() {
        isBusy = true;
        Vector3 randomDirection = Random.insideUnitSphere * moveRange;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, moveRange, 1)) {
            destination = hit.position;
        }
        transform.LookAt(destination);
        _agent.SetDestination(destination);
        _animator.SetBool(isWalkingHash, true);
    }

    IEnumerator Eat() {
        isBusy = true;
        _animator.SetBool(isEatingHash, true);
        yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length+_animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        _animator.SetBool(isEatingHash, false);
        isBusy = false;
    }

    public IEnumerator Hate(Collider other) {
        isBusy = true;
        _animator.SetTrigger("Hate");
        transform.LookAt(other.transform.position);
        yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length+_animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        isBusy = false;
    }

    public void Act(Collider other) {
        isBusy = true;
        if (afraid) {
            // run away
            transform.LookAt(2 * transform.position - other.transform.position);
        }

        if (aggressive) {
            transform.LookAt(other.transform.position);
            _agent.SetDestination(other.transform.position);
            _animator.SetBool(isWalkingHash, true);
            if (_agent.remainingDistance <= _agent.stoppingDistance) { 
                _animator.SetBool(isWalkingHash, false);
                if (!IsInvoking("Attack")) {
                    InvokeRepeating("Attack", _enemy.attackRate, _enemy.attackRate);
                }
            } else {
                CancelInvoke("Attack");
            }
        }
    }

    void Attack() {
        _animator.SetTrigger("Attack");
        _enemy.Attack();
    }
}
