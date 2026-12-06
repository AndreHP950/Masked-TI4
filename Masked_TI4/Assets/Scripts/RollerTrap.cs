using UnityEngine;

public class RollerTrap : MonoBehaviour
{
    public enum Directions { Forward, Backward, Left, Right }
    public Directions Direction;

    public float pushSpeed = 4f;
    public bool onlyWhenGrounded = true;

    public bool isDead = false;

    private CharacterController target;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDead)
            target = other.GetComponent<CharacterController>();
    }

    private void OnTriggerExit(Collider other)
    {
        if (target != null && other.gameObject == target.gameObject)
        {
            target = null;
        }
    }

    private void Update()
    {
        if (isDead || target == null || !target.enabled)
            return;

        if (onlyWhenGrounded && !target.isGrounded)
            return;

        Vector3 push = GetDirection() * pushSpeed;
        push.y = -2f;

        target.Move(push * Time.deltaTime);
    }

    private Vector3 GetDirection()
    {
        switch (Direction)
        {
            case Directions.Forward: return Vector3.right;
            case Directions.Backward: return Vector3.left;
            case Directions.Left: return Vector3.forward;
            case Directions.Right: return Vector3.back;
        }

        return Vector3.zero;
    }

    public void TargetMorreu()
    {
        isDead = true;
        target = null;
        print("Passou");
    }

    public void TargetReviveu()
    {
        isDead = false;
    }
}