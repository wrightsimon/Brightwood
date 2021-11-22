using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Menu : MonoBehaviour
{
    Animator _animator;

    void Awake() {
        _animator = GetComponent<Animator>();
    }

    public void OpenMenu () {
        _animator.SetBool("IsOpen", true);
    }

    public void CloseMenu() {
        _animator.SetBool("IsOpen", false);
    }
}
