using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneButtonUI : MonoBehaviour
{
    public void PlayGame()
    {
        SceneTransition.Instance.PlayTransition(() => {SceneManager.LoadScene("StageSelectScene");});
    }

    public void MainMenu()
    {
        SceneTransition.Instance.PlayTransition(() => {SceneManager.LoadScene("MenuScene");});
    }

    public void EnterArea()
    {
        SceneTransition.Instance.PlayTransition(() => {SceneManager.LoadScene("GameScene");});
    }

    public void QuitGame()
    {
        Debug.Log("Quit game");
        SceneTransition.Instance.PlayTransition(() => {Application.Quit();});
    } 

  
}
