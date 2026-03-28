using UnityEngine;


namespace OmniumLessons.Projectiles
{
	public class ForwardProjectileController : ProjectileController
	{
		[SerializeField] private Rigidbody rigidbody;


		protected override void OnMove()
		{
			rigidbody ??= GetComponent<Rigidbody>();
			rigidbody.linearVelocity = projectileDirection * projectileSpeed * Time.deltaTime;
		}
	}
}