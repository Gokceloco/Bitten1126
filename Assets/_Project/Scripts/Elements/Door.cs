using DG.Tweening;
using System;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;

    private bool _isOpen;
    private bool _isInProgress;
    private bool _isPlayerNear;

    public float doorOpenDuration;

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame && _isPlayerNear && !_isInProgress)
        {
            if (GetComponentInParent<Level>().EnemyLeftInLevel())
            {
                GameDirector.instance.uIManager.messageUI.ShowMessage("DEFEAT ALL ENEMIES!", 3);
                return;
            }
            if (!_isOpen)
            {
                Open();
            }
            else
            {
                Close();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerNear = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _isPlayerNear = false;
            if (_isOpen)
            {
                Close();
            }
        }
    }

    private void Close()
    {
        _isInProgress = true;
        _isOpen = false;
        leftDoor.DOKill();
        rightDoor.DOKill();
        leftDoor.DOLocalMoveZ(0, doorOpenDuration).OnComplete(()=> _isInProgress = false);
        rightDoor.DOLocalMoveZ(-1.43f, doorOpenDuration);
    }

    private void Open()
    {
        _isInProgress = true;
        _isOpen = true;
        leftDoor.DOKill();
        rightDoor.DOKill();
        leftDoor.DOLocalMoveZ(1.3f, doorOpenDuration).OnComplete(() => _isInProgress = false);
        rightDoor.DOLocalMoveZ(-2.8f, doorOpenDuration);
    }
}
