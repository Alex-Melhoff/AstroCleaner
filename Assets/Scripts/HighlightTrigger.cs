using UnityEngine;

public class HighlightTrigger : MonoBehaviour
{
    public HighlightObject parent; // Ссылка на родительский объект

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что вошёл игрок
        if (other.CompareTag("Player") && parent != null)
        {
            parent.EnableHighlight();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && parent != null)
        {
            parent.DisableHighlight();
        }
    }
}