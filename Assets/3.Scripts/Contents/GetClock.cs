using UnityEngine;

public class GetClock : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.GetComponentInParent<PlayerController>()) return;
        var clock = Managers.Game.timeController;
        if (clock.day != 0) return;
        var training = FindAnyObjectByType<DefenseEvent>();
        if (training && training.open.activeSelf) clock.StartFirstFieldDay();
    }
}
