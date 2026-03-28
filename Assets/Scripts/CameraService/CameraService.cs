using UnityEngine;

namespace OmniumLessons
{
    public class CameraService : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new Vector3(0f, 11f, -10f);
        [SerializeField] private Vector3 rotationEuler = new Vector3(52f, 0f, 0f);
        [SerializeField] private float lerpSpeed = 6f;

        private Camera _camera;


        private void LateUpdate()
        {
            var player = GameManager.Instance.CharacterFactory.Player;
            if (player == null)
                return;

            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null)
                    return;
            }

            _camera.transform.position = Vector3.Lerp(
                _camera.transform.position,
                player.transform.position + offset,
                lerpSpeed * Time.deltaTime);

            _camera.transform.rotation = Quaternion.Lerp(
                _camera.transform.rotation,
                Quaternion.Euler(rotationEuler),
                lerpSpeed * Time.deltaTime);
        }
    }
}
