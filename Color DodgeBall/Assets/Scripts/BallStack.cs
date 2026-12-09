using UnityEngine;

public class BallStack
{
    private GameObject[] balls;
    public int Count { get; private set; }

    public void Init(int quantity)
    {
        balls = new GameObject[Mathf.Max(0, quantity)];
        Count = 0;
    }

    public bool Push(GameObject ballPrefab)
    {
        if (ballPrefab == null || FullStack()) return false;
        balls[Count++] = ballPrefab;
        return true;
    }

    public GameObject Pop()
    {
        if (EmptyStack()) return null;

        int top = --Count;
        GameObject ball = balls[top];
        balls[top] = null;
        return ball;
    }

    public bool FullStack() => balls == null || Count >= balls.Length;
    public bool EmptyStack() => Count == 0;
}
