using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerItems : MonoBehaviour
{
    private int _totalWood;
    private int _totalCarrot;
    private int _totalFishes;
    private float _curretWater;

    [SerializeField] private float _limitWood = 5f;
    [SerializeField] private float _limitWater = 50f;
    [SerializeField] private float _limitCarrot = 5f;
    [SerializeField] private float _limitFishes = 15f;

    public int totalFishes
    {
        get { return _totalFishes; }
        set { _totalFishes = value; }
    }
    public int totalWood
    {
        get { return _totalWood; }
        set { _totalWood = value; }
    }
    public int totalCarrot
    {
        get { return _totalCarrot; }
        set { _totalCarrot = value; }
    }
    public float curretWater
    {
        get { return _curretWater; }
        set { _curretWater = value; }
    }
    public float limitWater
    {
        get { return _limitWater; }
        set { _limitWater = value; }
    }
    public float limitCarrot
    {
        get { return _limitCarrot; }
        set { _limitCarrot = value; }
    }
    public float limitWood
    {
        get { return _limitWood; }
        set { _limitWood = value; }
    }
    public float limitFishes
    {
        get { return _limitFishes; }
        set { _limitFishes = value; }
    }

    public void WaterLimit(float water)
    {
        if (_curretWater < _limitWater)
            _curretWater += water;
    }
}
