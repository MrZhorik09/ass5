using UnityEngine;

namespace OmniumLessons
{
    // На этом уроке мы с вами поучимся работать с UI элементами
    // В современном программировании принято создавать сложную структуру окон интерфейса.
    // Это необходимо для решения нескольких задач.
    // Это порядок загрузки окон, контроль их открытия и закрытия, возможность возвращаться к предыдущему окну,
    // создание попапов разных типов, которые не будут мешать друг другу, создавать составные окна из отдельных готовых элементов и тд.
    
    // Интерфейсы - это целая наука, которой посвящается не меньше времени, чем разработке самой игры.
    // Интерфейсы должны быть удобные, они должны предоставлять всю необходимую информацию в простой форме и легко управляться.
    
    // Сегодня мы попробуем заложить некий простой базис интерфейсов, который в дальнейшем можно развить в полноценный сервис.
    
    // Начнем с абстрактного класса Window, которое будет описывать любое существующее окно в игре.
    public abstract class Window : MonoBehaviour
    {
        // Создаем с заделом на будущее
        [SerializeField] private string windowName;

        // Аниматор - компонент Unity, который позволяет проигрывать анимации любых игровых объектов на сцене.
        // В нашем случае, мы будем проигрывать анимации окна.
        [Space(10)] [SerializeField] private Animator windowAnimator;
        [SerializeField] protected string openAnimationName;
        [SerializeField] protected string idleAnimationName;
        [SerializeField] protected string closeAnimationName;
        [SerializeField] protected string hiddenAnimationName;

        public bool IsOpened { get; protected set; } = false;

        protected Animator WindowAnimator
        {
            get
            {
                if (windowAnimator == null)
                    windowAnimator = GetComponent<Animator>();

                return windowAnimator;
            }
        }


        public virtual void Initialize() { }

        // В основе, будут использованы 4 метода, два для открытия, начало и конец, и два на закрытие, также начало и конец этого действия.
        public void Show(bool isImmediately)
        {
            OpenStart();
            WindowAnimator.Play(isImmediately ? idleAnimationName : openAnimationName);

            if (isImmediately)
                OpenEnd();
        }

        public void Hide(bool isImmediately)
        {
            CloseStart();
            WindowAnimator.Play(isImmediately ? hiddenAnimationName : closeAnimationName);

            if (isImmediately)
                CloseEnd();
        }

        protected virtual void OpenStart()
        {
            this.gameObject.SetActive(true);
            IsOpened = true;
        }

        protected virtual void OpenEnd()
        {

        }

        protected virtual void CloseStart()
        {
            IsOpened = false;
        }

        protected virtual void CloseEnd()
        {
            this.gameObject.SetActive(false);
        }
    }
}