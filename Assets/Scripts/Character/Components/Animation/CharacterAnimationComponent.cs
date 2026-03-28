
namespace OmniumLessons
{
	// У аниматора Unity очень много разного функционала, доступного "из коробки", 
	// то есть, большой набор возможностей, которые не нужно дописывать руками.
	// На этом уроке, познакомимся с частью из них
	public class CharacterAnimationComponent : IAnimationComponent
	{
		private Character character;


		public void Initialize(Character character)
		{
			this.character = character;
		}

		// Мы можем напрямую запускать анимацию по ее названию
		public void SetAnimation(string animationName)
		{
			character.CharacterData.Animator.Play(animationName);
		}

		// есть возможность вызывать анимацию по триггеру.
		// Если на данный момент работает анимация, для которой переход на другую анимацию заблокирован триггерным свойством,
		// то SetTrigger позволит сделать переход один единственный раз
		public void SetTrigger(string triggerName)
		{
			character.CharacterData.Animator.SetTrigger(triggerName);
		}

		// Внутри аниматора можно заводить свои bool, int и float свойства для более точного контроля поведения аниматора.
		// например, можно завести переменную "Movement", и отправлять значение скорости передвижения от 0 до 1,
		// чтобы проигрывать анимацию в зависимости от того, насколько сильно вы отклонили стик.
		public void SetBool(string boolName, bool status)
		{
			character.CharacterData.Animator.SetBool(boolName, status);
		}

		public void SetValue(string valueName, float value)
		{
			character.CharacterData.Animator.SetFloat(valueName, value);
		}
	}
}