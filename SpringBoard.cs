using System;
using Unity.VisualScripting;
using UnityEngine;

public class SpringBoard : MonoBehaviour
{
    [SerializeField] private float _force = 40;
    [SerializeField] private float _duration = .4f;
    [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0, 1, 1, 0);

    private void OnTriggerEnter(Collider col)
    {
        if (Player.Owner && col.gameObject == Player.Owner.gameObject)
        {
            Debug.Log("Player Detected");
            Player.Owner.AddExtraForce(Vector3.up * _force, true, _duration);
        }
    }
}
