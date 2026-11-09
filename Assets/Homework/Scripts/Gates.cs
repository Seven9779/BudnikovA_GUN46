using UnityEngine;

namespace Game.Gameplay
{
    public class Gates : MonoBehaviour
    {
        private int _score;
        
        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent<Ball>(out var ball))
            {
                Debug.Log("Ball not found");
            }

            else
            {
                Destroy(other.gameObject);
                _score++;
                Debug.Log($"Current Score: {_score}");
            }
        }
    }
}