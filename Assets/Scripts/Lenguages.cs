using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Lenguages", menuName = "Scriptable Objects/Lenguages")]
public class Lenguages : ScriptableObject
{
    public List<string> keys = new List<string>();
    public List<string> values = new List<string>();
}
