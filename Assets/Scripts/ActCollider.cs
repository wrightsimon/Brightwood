using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActCollider : MonoBehaviour
{
    void OnTriggerStay(Collider other) {
        transform.parent.gameObject.GetComponent<CreatureController>().Act(other);
    }
}
