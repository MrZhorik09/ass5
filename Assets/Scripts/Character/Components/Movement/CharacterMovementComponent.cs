using OmniumLessons.AudioSystem;
using UnityEngine;

namespace OmniumLessons
{
	public class CharacterMovementComponent : IMovementComponent
	{
		private Character character;
		private float _speed;
		private AudioController _audioController;
		private AudioClip _walkClip;
		private bool _isWalkSoundPlaying;

		public float Speed
		{
			get => _speed;
			set
			{
				if (value < 0)
					value = 0;
				_speed = value;
			}
		}

		public Vector3 Position { get; private set; }

		public void Initialize(Character character)
		{
			this.character = character;
			_speed = character.CharacterData.DefaultSpeed;
			_walkClip = character.CharacterData.WalkSound;

			if (GameManager.Instance != null && GameManager.Instance.AudioSystem != null)
			{
				var audioSource = GameManager.Instance.AudioSystem.CreateAudioSource(
					character.gameObject,
					AudioSystemType.Sounds);
				_audioController = new AudioController(audioSource);
			}
		}

		public void Move(Vector3 direction)
		{
			if (direction == Vector3.zero)
			{
				character.AnimationComponent.SetValue("Movement", 0);
				StopWalkSound();
				return;
			}
			
			float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
			Vector3 move = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
			
			character.CharacterData.CharacterController.Move(move * Speed * Time.deltaTime);
			character.AnimationComponent.SetValue("Movement", direction.magnitude);
			PlayWalkSound();
			
			Position = character.transform.position;
		}

		public void Rotation(Vector3 direction)
		{
			if (direction == Vector3.zero)
				return;

			float smooth = 0.1f;
			float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
			float angle = Mathf.SmoothDampAngle(
				character.CharacterData.CharacterTransform.eulerAngles.y,
				targetAngle,
				ref smooth,
				smooth);
			
			character.CharacterData.CharacterTransform.rotation = Quaternion.Euler(0, angle, 0);
		}

		private void PlayWalkSound()
		{
			if (_audioController == null || _walkClip == null || _isWalkSoundPlaying)
				return;

			_audioController.PlayLoopedSound(_walkClip);
			_isWalkSoundPlaying = true;
		}

		private void StopWalkSound()
		{
			if (_audioController == null || _walkClip == null || !_isWalkSoundPlaying)
				return;

			_audioController.StopLoopedSound(_walkClip);
			_isWalkSoundPlaying = false;
		}
	}
}
