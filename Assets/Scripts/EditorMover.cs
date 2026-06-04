using UnityEngine;

namespace DefaultNamespace
{
	
	[RequireComponent(typeof(PositionSaver))]
	public class EditorMover : MonoBehaviour
	{
		private PositionSaver _save;
		private float _currentDelay;

        //todo comment: Что произойдёт, если _delay > _duration?
        // не сохранится ни одна точка либо только одна

        [Range(0.2f, 1.0f)]
        private float _delay = 0.5f;

        [Min(0.2f)]
        private float _duration = 5f;

		private void Start()
		{


            if (_duration <= _delay)
            {
                _duration = _delay * 5f;
            }

            //todo comment: Почему этот поиск производится здесь, а не в начале метода Update?
            // - здесь ссылка один раз и затем  переиспользуется, если поместить это в Update, то поиска компонента
            // будет происходить каждый кадр, что не оптимально 
            _save = GetComponent<PositionSaver>();
			_save.Records.Clear();
		}

		private void Update()
		{
			_duration -= Time.deltaTime;
			if (_duration <= 0f)
			{
				enabled = false;
				Debug.Log($"<b>{name}</b> finished", this);
				return;
			}
			
			//todo comment: Почему не написать (_delay -= Time.deltaTime;) по аналогии с полем _duration?
			// _delay хранит в себе изначальные данные и не изменяемо
			_currentDelay -= Time.deltaTime;
			if (_currentDelay <= 0f)
			{
				_currentDelay = _delay;
				_save.Records.Add(new PositionSaver.Data
				{
					Position = transform.position,
                    //todo comment: Для чего сохраняется значение игрового времени?
                    // -  для сохранения момента времени, когда объект находился в этой позиции, без этого мы бы не знали его скорость движения
                    Time = Time.time,
				});
			}
		}
	}
}