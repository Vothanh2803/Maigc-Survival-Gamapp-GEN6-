using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;

public class WaveUI : MonoBehaviour
{
    [SerializeField] TMP_Text waveText;
    public SpawnManager spawnManager;
    public float onActiveTime;

    private void Awake() {
        if (spawnManager == null)
        {
            spawnManager = FindObjectOfType<SpawnManager>();
        }

        spawnManager.onChangeWave += OnChangeWave;
        gameObject.SetActive(false);
    }

    private void Start()
    {
        spawnManager.onChangeWave += OnChangeWave;
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnChangeWave(int waveIndex)
    {
        waveText.text = "Wave: " + waveIndex;
        gameObject.SetActive(true);
        waveText.DOFade(1f, 0.2f);
        StartCoroutine(UnactiveText());
    }

    IEnumerator UnactiveText()
    {
        //Debug.Log("start");
        yield return new WaitForSeconds(onActiveTime);
        //Debug.Log("end");
        waveText.DOFade(0f, 0.2f);
        yield return new WaitForSeconds(0.2f);
        gameObject.SetActive(false);
    }
}
