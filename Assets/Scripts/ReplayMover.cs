using System;
using UnityEngine;

namespace DefaultNamespace
{
	[RequireComponent(typeof(PositionSaver))]
	public class ReplayMover : MonoBehaviour
	{
		private PositionSaver _save;

		private int _index;
		private PositionSaver.Data _prev;
		private float _duration;

		private void Start()
		{
			////todo comment: зачем нужны эти проверки?
			// - первая првоерка на то что компонент PositionSaver удалось получить, вторая - что хотя бы одна запись есть
			if (!TryGetComponent(out _save) || _save.Records.Count == 0)
			{
				Debug.LogError("Records incorrect value", this);
				//todo comment: Для чего выключается этот компонент?
				// - чтобы в следующих кадрах не вызывался метод Update
				enabled = false;
			}
		}

		private void Update()
		{
			var curr = _save.Records[_index];
			//todo comment: Что проверяет это условие (с какой целью)?
			// - проверяется, что текущее игровое время стало больше curr.Time и объект может переходить к следующей контрльной точке
			if (Time.time > curr.Time)
			{
				_prev = curr;
				_index++;
				//todo comment: Для чего нужна эта проверка?
				// - предотвращает выхход за границы списка
				if (_index >= _save.Records.Count)
				{
					enabled = false;
					Debug.Log($"<b>{name}</b> finished", this);
				}
			}
			//todo comment: Для чего производятся эти вычисления (как в дальнейшем они применяются)?
			// - вычисляется коэффициент интерполяции, это нужно, чтоб показать, какую часть времени
			// объект прошел между _prev и  curr 
			var delta = (Time.time - _prev.Time) / (curr.Time - _prev.Time);
			//todo comment: Зачем нужна эта проверка?
			// - защита от деления на ноль
			if (float.IsNaN(delta)) delta = 0f;
            //todo comment: Опишите, что происходит в этой строчке так подробно, насколько это возможно
            // - Vector3.Lerp выполняет линейную интерполяцию между двумя векторами
            // (_prev.Position) — начальная позиция
            // (curr.Position) — конечная позиция
            // (delta) — коэффициент интерполяции
            // при delta = 0 возвращается _prev.Position
            // при delta = 1 возвращается curr.Position
            // при значениях между 0 и 1 возвращается промежуточная точка между ними
            // затем полученная позиция записывается в transform.position и благодаря этому объект плавно перемещается между сохранёнными точками траектории

            transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta);
		}
	}
}