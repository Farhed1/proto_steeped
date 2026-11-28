using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SO_Day[Number]", menuName = "Scriptable Objects/Day")]
public class Day : ScriptableObject
{
    public List<PNJ> pnjList = new List<PNJ>();
}
