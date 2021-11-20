using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HateCollider : MonoBehaviour
{
    void OnTriggerStay(Collider other) {
        transform.parent.gameObject.GetComponent<CreatureController>().Hate(other);
    }
}
