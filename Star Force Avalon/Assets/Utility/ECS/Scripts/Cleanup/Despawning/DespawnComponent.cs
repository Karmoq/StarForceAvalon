using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

[System.Serializable]
public struct DespawnData : IComponentData {

}

public class DespawnComponent : ComponentDataProxy<DespawnData> {

}