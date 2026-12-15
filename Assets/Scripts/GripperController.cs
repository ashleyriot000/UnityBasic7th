using System.Collections.Generic;
using UnityEngine;

public class GripperController : MonoBehaviour
{
    public List<Rigidbody> triggerList = new List<Rigidbody>();
    public Rigidbody grabbed = null;

    private Vector3 prevPosition;
    private Vector3 currentVelocity;

    private void Start()
    {
        prevPosition = transform.position;
    }

    private void FixedUpdate()
    {
        currentVelocity = (transform.position - prevPosition) / Time.fixedDeltaTime;
        prevPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Add(other.attachedRigidbody);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Remove(other.attachedRigidbody);
    }
    /// <summary>
    /// 그리퍼 안에 감지한 객체를 실제로 잡는다.
    /// </summary>
    public void Grab()
    {
        if (triggerList.Count == 0)
            return;

        triggerList[0].isKinematic = true;
        triggerList[0].transform.SetParent(transform);
        grabbed = triggerList[0];
    }

    /// <summary>
    /// 잡은 객체를 놓는다.
    /// </summary>
    public void Release()
    {
        if (grabbed == null)
            return;

        grabbed.transform.SetParent(null);
        grabbed.isKinematic = false;
        grabbed.linearVelocity = currentVelocity;
        grabbed = null;
    }
}
