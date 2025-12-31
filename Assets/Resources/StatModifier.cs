using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "StatModifier")]
public class StatModifier : ScriptableObject
{
    public string statName;
    public float amount;
}