using UnityEngine;
using System.Collections;

public class GameStarter : MonoBehaviour
{
    public Camera topCamera;
    public Camera mainCamera;

    public Playermovement playerMovement;
    public GameManager gameManager;

    IEnumerator Start()
    {
        topCamera.enabled = true;
        mainCamera.enabled = false;

        yield return new WaitForSeconds(3f);

        topCamera.enabled = false;
        mainCamera.enabled = true;

        playerMovement.canMove = true;
        gameManager.gameStarted = true;
    }
}