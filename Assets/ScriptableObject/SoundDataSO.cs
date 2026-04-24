using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundDataSO", menuName = "Audio/Sound data", order = 0)]
public class SoundDataSO : ScriptableObject {
    public AudioClip[] clips;

    [Header("Volume")]
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0f, 20f)] public float volumeMixer = 1f;
    public Vector2 volumeRandomRange = new Vector2(0.95f, 1.05f);

    [Header("Pitch")]
    public Vector2 pitchRandomRange = new Vector2(0.95f, 1.05f);

    [Header("3D")]
    public bool is3D = true;
    [Range(0f, 1f)] public float spatialBlend = 1f;

    [Header("Priority Settings")]
    public int priority = 128;
}
