using UnityEngine;

[CreateAssetMenu(fileName = "NewExpOrb", menuName = "Exp Orbs/Exp Orb Data", order = 0)]
public class ExpOrbSO : ScriptableObject {
    public float expAmount;
    public float flySpeed;

    [Header("Visual")]
    public GameObject expOrbPrefab;

    [Header("Audio")]
    public SoundDataSO collectSound;
}