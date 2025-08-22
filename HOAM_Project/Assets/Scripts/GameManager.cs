using UnityEngine;

public class GameManager : MonoBehaviour
{

    public GameState gameState;
    delegate void OnEnterInitState();
    OnEnterInitState onEnterInitState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangeState(GameState.INIT);
    }

    private void OnEnable()
    {
        onEnterInitState += DebugInitState;
    }
    private void OnDisable()
    {
        onEnterInitState -= DebugInitState;
    }

    // Update is called once per frame
    public void ChangeState(GameState newState)
    {
        switch(gameState)
        {
            case GameState.INIT:
            if(onEnterInitState != null)
                onEnterInitState();
                break;
            case GameState.PLAYING:
                break;
            case GameState.PAUSE:
                break;
            case GameState.GAME_OVER:
                break;
        }
        gameState = newState;
    }
    
    public void DebugInitState()
    {
        Debug.Log("Entrando al estado inicial");
    }

}

public enum GameState{
    INIT,
    PLAYING,
    PAUSE,
    GAME_OVER
}
