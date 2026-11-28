using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    [SerializeField] private List<Day> daysList = new List<Day>();
    private int _dayIndex = 0;
    private Day _actualDay;
    private int _actualDayPnjListCount;
    private int _clientsServedCount = 0;

    [SerializeField] private GameObject _directionalLight;

    [SerializeField] private float _dayStartAngle = 180f;
    [SerializeField] private float _dayEndAngle = 0f;
    [SerializeField] private float _sunYAngle = -30f;

    [SerializeField] private float _timeSunMove = 5f;

    private Coroutine _lightCoroutine;

    void Start()
    {
        StartDay();
    }

    private void StartDay()
    {
        _actualDay = daysList[_dayIndex];
        _actualDayPnjListCount = _actualDay.pnjList.Count;
        _clientsServedCount = 0;

        _directionalLight.transform.rotation = Quaternion.Euler(_dayStartAngle, _sunYAngle, 0f);
    }

    public void ClientServed()
    {
        if (_clientsServedCount >= _actualDayPnjListCount) return;

        float lFromAngle = GetAngleForClient(_clientsServedCount);
        _clientsServedCount++;
        float lToAngle = GetAngleForClient(_clientsServedCount);

        if (_lightCoroutine != null) StopCoroutine(_lightCoroutine);
        _lightCoroutine = StartCoroutine(RotateLight(lFromAngle, lToAngle, _timeSunMove));

        if (_clientsServedCount >= _actualDayPnjListCount)
        {
            //tout le monde est servi, fin de journée
        }
    }

    private float GetAngleForClient(int pClientCount)
    {
        float lProgress = (float)pClientCount / _actualDayPnjListCount;
        return Mathf.Lerp(_dayStartAngle, _dayEndAngle, lProgress);
    }

    private IEnumerator RotateLight(float pFromAngle, float pToAngle, float pDuration)
    {
        float lElapsed = 0f;

        while (lElapsed < pDuration)
        {
            lElapsed += Time.deltaTime;
            float lTime = lElapsed / pDuration;

            float lAngleX = Mathf.Lerp(pFromAngle, pToAngle, lTime);
            _directionalLight.transform.rotation = Quaternion.Euler(lAngleX, _sunYAngle, 0f);

            yield return null;
        }

        _directionalLight.transform.rotation = Quaternion.Euler(pToAngle, _sunYAngle, 0f);
    }
}