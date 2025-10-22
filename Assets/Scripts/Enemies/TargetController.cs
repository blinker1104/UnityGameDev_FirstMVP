// TargetController.cs
using UnityEngine;

public class TargetController : MonoBehaviour
{
    public enum MoveType { Static, Horizontal, Vertical }
    public MoveType moveType = MoveType.Static;
    public float moveAmplitude = 1.5f;
    public float moveSpeed = 1f;
    public int maxHP = 30;

    Vector3 startPos; int hp;
    void Awake(){ startPos = transform.position; hp = maxHP; }

    void Update()
    {
        switch (moveType)
        {
            case MoveType.Horizontal:
                transform.position = startPos + new Vector3(Mathf.Sin(Time.time * moveSpeed) * moveAmplitude, 0, 0);
                break;
            case MoveType.Vertical:
                transform.position = startPos + new Vector3(0, Mathf.Sin(Time.time * moveSpeed) * moveAmplitude, 0);
                break;
        }
    }

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        if (hp <= 0) Destroy(gameObject);
    }
}
