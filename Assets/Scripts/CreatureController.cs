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
    int isWalkingHash;
    int isRunningHash;
    int isEatingHash;

    public float eyeSight = 6.0f;

    // variables to store player input values
    Vector3 destination;
    bool isBusy = false;

    void OnDrawGizmosSelected() {
        // Draw a sphere that denotes sight range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, eyeSight);
    }

    void Awake() {
        // initially set reference variables
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        // set the parameter hash references
        isWalkingHash = Animator.StringToHash("isWalking");
        isRunningHash = Animator.StringToHash("isRunning");
        isEatingHash = Animator.StringToHash("isEating");
    }

    // Update is called once per frame
    void Update()
    {
        CheckLocation();
        if (!isBusy) {
            int actionNum = Random.Range(1, 3);
            Debug.Log(actionNum);
            DoSomething(actionNum);
        }
    }

    void CheckLocation() {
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
            StartCoroutine(EatStuff());
        }
    }

    void MoveSomewhere() {
        isBusy = true;
        Vector3 randomDirection = Random.insideUnitSphere * eyeSight;
        randomDirection += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, eyeSight, 1)) {
            destination = hit.position;
        }
        _agent.SetDestination(destination);
        Debug.Log("Stag is moving to " + destination);
        _animator.SetBool(isWalkingHash, true);
    }

    IEnumerator EatStuff() {
        isBusy = true;
        _animator.SetBool(isEatingHash, true);
        yield return new WaitForSeconds(5);
        _animator.SetBool(isEatingHash, false);
        isBusy = false;
    }
}
