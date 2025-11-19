using _GAME.Scripts.Level.LevelStrawberryCake;
using DG.Tweening;
using UnityEngine;
/// <summary>
/// Phím tắt:
/// - A: Skip step hiện tại (chuyển sang step tiếp theo trong cùng state)
/// - D: Skip state hiện tại (chuyển sang state tiếp theo)
/// </summary>
public class LevelDebugHelper : MonoBehaviour
{
    [Header("Debug Settings")]
    [SerializeField] private bool isDebugMode = true;
    [SerializeField] private bool showDebugLog = true;
    [SerializeField] private bool showDebugUI = true;

    [Header("Hotkeys (Chỉ hoạt động khi isDebugMode = true)")]
    [SerializeField] private KeyCode skipStepKey = KeyCode.A;
    [SerializeField] private KeyCode skipStateKey = KeyCode.D;

    private GamePlayScreen gamePlayScreen;
    private BaseLevelCtrl currentLevelCtrl;
    private LevelStateCtrl currentStateCtrl;
    
    // UI Debug
    private GUIStyle debugTextStyle;
    private bool isInitialized = false;

    private void Start()
    {
        InitializeDebugHelper();
    }

    private void InitializeDebugHelper()
    {
        gamePlayScreen = FindObjectOfType<GamePlayScreen>();
        
        if (gamePlayScreen == null)
        {
            Debug.LogWarning("[LevelDebugHelper] Không tìm thấy GamePlayScreen trong scene!");
            enabled = false;
            return;
        }
        debugTextStyle = new GUIStyle();
        debugTextStyle.fontSize = 20;
        debugTextStyle.normal.textColor = Color.yellow;
        debugTextStyle.alignment = TextAnchor.UpperLeft;
        debugTextStyle.fontStyle = FontStyle.Bold;

        isInitialized = true;
        
        if (showDebugLog)
        {
            Debug.Log("[LevelDebugHelper] Initialized! Debug Mode: " + (isDebugMode ? "ON" : "OFF"));
        }
    }

    private void Update()
    {
        if (!isInitialized || !isDebugMode || GameManager.GameState != GameState.Playing)
            return;
        UpdateCurrentLevel();
        HandleDebugInput();
    }

    private void UpdateCurrentLevel()
    {
        if (gamePlayScreen != null)
        {
            currentLevelCtrl = gamePlayScreen.curLevelCtrl;
            currentStateCtrl = gamePlayScreen.curIntancelv;
        }
    }

    private void HandleDebugInput()
    {
        if (!isDebugMode) return;

        // Skip Step
        if (Input.GetKeyDown(skipStepKey))
        {
            SkipCurrentStep();
        }

        // Skip State
        // if (Input.GetKeyDown(skipStateKey))
        // {
        //     SkipCurrentState();
        // }
    }

    public void SkipCurrentStep()
    {
        if (currentStateCtrl == null)
        {
            LogWarning("Không thể skip step - currentStateCtrl null!");
            return;
        }

        if (currentStateCtrl.isFinishLv)
        {
            LogWarning("Level đã hoàn thành!");
            return;
        }
        int currentStepIndex = GetCurrentStepIndex();
        int totalSteps = GetTotalSteps();

        Log($"Skipping Step {currentStepIndex + 1}/{totalSteps}...");
        
        ForceCompleteCurrentStep();

        Log($"Step {currentStepIndex + 1} skipped!");
    }

    public void SkipCurrentState()
    {
        if (currentLevelCtrl == null || currentStateCtrl == null)
        {
            LogWarning("Không thể skip state - Level hoặc State null!");
            return;
        }

        int currentStateIndex = GetCurrentStateIndex();
        int totalStates = GetTotalStates();

        if (currentStateCtrl.isLastState)
        {
            LogWarning("Đây là state cuối cùng! Dùng F3 để Win level.");
            return;
        }
        Log($"Skipping State {currentStateIndex + 1}/{totalStates}...");
        CallMainStepOnExit();
        DOVirtual.DelayedCall(0.1f, () =>
        {
            if (currentLevelCtrl != null)
            {
                currentLevelCtrl.OnChangeNextState();
                Log($"State {currentStateIndex + 1} skipped! Moved to State {currentStateIndex + 2}");
            }
        });
    }

    private void ForceCompleteCurrentStep()
    {
        if (currentStateCtrl == null) return;
        int currentStepIndex = GetCurrentStepIndex();
        int totalSteps = GetTotalSteps();

        CallMainStepOnExit();
        SetFieldValue(currentStateCtrl, "isFinishStep", true);
        CallMethod(currentStateCtrl, "SetPercentStep", new object[] { 1f });

        // Xử lý logic đặc biệt cho StrawberryCake
        HandleSpecialTransitions(currentStepIndex);

        DOVirtual.DelayedCall(0.3f, () =>
        {
            if (currentStateCtrl == null) return;

            if (!IsSpecialTransitionStep(currentStepIndex))
            {
                var nextStepMethod = typeof(LevelStateCtrl).GetMethod("NextStep", 
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (nextStepMethod != null && currentStepIndex < totalSteps - 1)
                {
                    SetFieldValue(currentStateCtrl, "curStepIndex", currentStepIndex + 1);
                    var startStepMethod = typeof(LevelStateCtrl).GetMethod("StartStep", 
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (startStepMethod != null)
                    {
                        startStepMethod.Invoke(currentStateCtrl, null);
                        Log($"Started next step {currentStepIndex + 2}/{totalSteps}");
                    }
                }
                else
                {
                    CallMethod(currentStateCtrl, "CheckWinOrNextState", null);
                }
            }
        });
    }

    /// <summary>
    /// Xử lý các transition đặc biệt
    /// </summary>
    private void HandleSpecialTransitions(int stepIndex)
    {
        if (currentStateCtrl == null) return;

        var strawberryLevel = currentStateCtrl as LevelStrawberryCake;
        if (strawberryLevel != null)
        {
            if (stepIndex == 0)
            {
                var hasTransitionedField = typeof(LevelStrawberryCake).GetField("hasTransitioned",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                
                if (hasTransitionedField != null)
                {
                    bool hasTransitioned = (bool)hasTransitionedField.GetValue(strawberryLevel);
                    
                    if (!hasTransitioned)
                    {
                        hasTransitionedField.SetValue(strawberryLevel, true);
                        if (gamePlayScreen != null)
                        {
                            gamePlayScreen.ActiveIconCorrect();
                        }
                        var transitionMethod = typeof(LevelStrawberryCake).GetMethod("TransitionToNextScene",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        
                        if (transitionMethod != null)
                        {
                            DOVirtual.DelayedCall(1f, () =>
                            {
                                transitionMethod.Invoke(strawberryLevel, null);
                                Log("Transitioning to next scene...");
                            });
                        }
                    }
                }
            }
        }
    }

    private bool IsSpecialTransitionStep(int stepIndex)
    {
        if (currentStateCtrl == null) return false;
        if (stepIndex == 0)
        {
            if (currentStateCtrl is LevelStrawberryCake)
            {
                return true;
            }
        }

        return false;
    }
    private void CallMainStepOnExit()
    {
        if (currentStateCtrl == null) return;

        try
        {
            var mainStepField = typeof(LevelStateCtrl).GetField("_mainStep", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            if (mainStepField != null)
            {
                var mainStep = mainStepField.GetValue(currentStateCtrl);
                if (mainStep != null)
                {
                    var onExitField = mainStep.GetType().GetField("onExit", 
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
                    
                    if (onExitField != null)
                    {
                        var onExit = onExitField.GetValue(mainStep) as System.Action;
                        onExit?.Invoke();
                        Log("Called onExit callback");
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            LogWarning($"Error calling onExit: {e.Message}");
        }
    }

    // Helper methods
    private void SetFieldValue(object obj, string fieldName, object value)
    {
        var field = obj.GetType().GetField(fieldName, 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            field.SetValue(obj, value);
        }
    }

    private void CallMethod(object obj, string methodName, object[] parameters)
    {
        var method = obj.GetType().GetMethod(methodName, 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (method != null)
        {
            method.Invoke(obj, parameters);
        }
    }

    private int GetCurrentStepIndex()
    {
        if (currentStateCtrl == null) return -1;
        
        var field = typeof(LevelStateCtrl).GetField("curStepIndex", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        return field != null ? (int)field.GetValue(currentStateCtrl) : -1;
    }

    private int GetTotalSteps()
    {
        if (currentStateCtrl == null) return 0;
        
        var field = typeof(LevelStateCtrl).GetField("steps", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            var steps = field.GetValue(currentStateCtrl) as System.Collections.IList;
            return steps != null ? steps.Count : 0;
        }
        
        return 0;
    }

    private int GetCurrentStateIndex()
    {
        if (currentLevelCtrl == null) return -1;
        
        var field = typeof(BaseLevelCtrl).GetField("curStateIndex", 
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        return field != null ? (int)field.GetValue(currentLevelCtrl) : -1;
    }

    private int GetTotalStates()
    {
        if (currentLevelCtrl == null) return 0;
        
        var field = typeof(BaseLevelCtrl).GetField("levelCtrlStates", 
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            var states = field.GetValue(currentLevelCtrl) as System.Collections.IList;
            return states != null ? states.Count : 0;
        }
        
        return 0;
    }

    // Logging helpers
    private void Log(string message)
    {
        if (showDebugLog)
        {
            Debug.Log($"[LevelDebugHelper] {message}");
        }
    }

    private void LogWarning(string message)
    {
        if (showDebugLog)
        {
            Debug.LogWarning($"[LevelDebugHelper] {message}");
        }
    }

    // UI Debug
    private void OnGUI()
    {
        if (!isDebugMode || !showDebugUI || !isInitialized) return;

        float x = 10;
        float y = 10;
        float lineHeight = 25;
        int line = 0;
        
        GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
            "=== LEVEL DEBUG HELPER ===", debugTextStyle);
        
        debugTextStyle.normal.textColor = isDebugMode ? Color.green : Color.red;
        
        GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
            $"Debug Mode: {(isDebugMode ? "ON" : "OFF")}", debugTextStyle);
        debugTextStyle.normal.textColor = Color.yellow;

        GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
            $"[{skipStepKey}] Skip Step", debugTextStyle);
        GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
            $"[{skipStateKey}] Skip State", debugTextStyle);

        if (currentStateCtrl != null && currentLevelCtrl != null)
        {
            line++;
            debugTextStyle.normal.textColor = Color.cyan;
            
            int curStep = GetCurrentStepIndex();
            int totalSteps = GetTotalSteps();
            int curState = GetCurrentStateIndex();
            int totalStates = GetTotalStates();
            
            GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
                $"Current State: {curState + 1}/{totalStates}", debugTextStyle);
            GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
                $"Current Step: {curStep + 1}/{totalSteps}", debugTextStyle);
            GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
                $"Progress: {currentStateCtrl.GetPercentStep() * 100:F0}%", debugTextStyle);
            
            // Show level type
            debugTextStyle.normal.textColor = Color.green;
            GUI.Label(new Rect(x, y + line++ * lineHeight, 500, lineHeight), 
                $"Level: {currentStateCtrl.GetType().Name}", debugTextStyle);
            
            debugTextStyle.normal.textColor = Color.yellow;
        }
    }
}