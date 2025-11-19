using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class LevelStrawberryCake : LevelStateCtrl
    {
        public static LevelStrawberryCake Instance;
        [SerializeField] protected List<ArrangeOb> currentListAttract, listBasketToSink, listSinkToTray1, listTray1ToCuttingBoard, listCuttingBoardToTray2;
        [SerializeField] protected GameObject scene1, scene2;
        [SerializeField] protected GameObject water1, water2;
        [SerializeField] protected List<GameObject> listObAppear1, listObAppear2, listObAppear3, listObAppear4, listObAppear5;
        // [SerializeField] protected GameObject water1, water2;
        [SerializeField]private WiperClickObj wiperClickObj;
        [SerializeField]private WiperClickObj wiperClickObj2;

        [Header("Scene Transition")]
        private bool hasTransitioned = false;
        [SerializeField] private List<Transform> iconFinishStepPositions;

        [Header("Cutting Board Step")]
        [SerializeField] private List<StrawberryItem> strawberriesInTray1;
        [SerializeField] private Transform cuttingBoardPosition;
        [SerializeField] private List<Transform> tray2Positions;
        [SerializeField] private StrawberryKnife knife;
        [SerializeField] private List<Transform> cuttingBoardPositions;

        private CuttingBoardManager cuttingBoardManager;

        private void Awake()
        {
            Instance = this;
        }

        protected override void InitDicStepAction()
        {
            _stepActions = new Dictionary<StepType, MainStep.StepAction>()
            {
                { StepType.Arrange, ArrangeStep },
                { StepType.Click, ClickStep },
                { StepType.Cutting, CuttingBoardStep },
            };
        }

        private List<ArrangeOb> _curLiAs = new List<ArrangeOb>();
        private void ArrangeStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
        {
            _curLiAs.Clear();
            float sumOfItem = 0;

            onEnter = () =>
            {
                isFinishStep = false;
                BaseStep curStep = steps[curStepIndex];
                curStepToolOb = curStep.stepTool;

                void HandleListArrange(List<ArrangeOb> listItem)
                {
                    foreach (var item in listItem)
                    {
                        item.Init(this);
                        var col = item.GetComponent<Collider2D>();
                        if (col != null) col.enabled = true;
                    }
                }

                switch (curStepIndex)
                {
                    case 0:
                        _curLiAs = currentListAttract.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 2:
                        _curLiAs = listBasketToSink.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 3:
                        foreach (var item in listBasketToSink)
                            item.gameObject.SetActive(false);

                        for(int i = 0; i < listSinkToTray1.Count; i++)
                        {
                            listSinkToTray1[i].transform.position = listBasketToSink[i].transform.position;
                            listSinkToTray1[i].gameObject.SetActive(true);
                        }

                        _curLiAs = listSinkToTray1.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                }
                if (_curLiAs != null) sumOfItem = _curLiAs.Count;
            };

            onExecute = () =>
            {
                if (isFinishStep) return;
                if (!Input.GetMouseButtonUp(0)) return;
            
                Debug.Log("Assemble step execute" + curStepIndex);
                if (curBaseOb == null) return;
                var ob = curBaseOb as ArrangeOb;
                if (ob == null) return;
            
                if (ob.CanAssembleMultiplePlaces())
                {
                    _curLiAs?.Remove(ob);
                    ob?.MoveInMultiplePlaces();
                    SetPercentStep((sumOfItem - (_curLiAs?.Count ?? 0)) / sumOfItem);
                    curBaseOb = null;
                }
                else
                {
                    if (ob != null) ob.MoveBack();
                    curBaseOb = null;
                }
            
                if (_curLiAs != null && _curLiAs.Count > 0) return;
            
                isFinishStep = true;
                if (curStepIndex == 0 && !hasTransitioned)
                {
                    hasTransitioned = true;
                    TransitionToNextScene();
                }
                else
                {
                    DOVirtual.DelayedCall(0.2f, CheckWinOrNextState);
                }
            };

            onExit = () =>
            {
                if (curStepIndex == 5)
                {
                    foreach (var item in listSinkToTray1)
                        item.gameObject.SetActive(false);
                }
            };
        }
    
        private void ClickStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
        {
            onEnter = () =>
            {
                switch (curStepIndex)
                {
                    case 1:
                        foreach (var item in listObAppear1)
                            item.SetActive(false);
                        DOVirtual.DelayedCall(0.2f, () =>
                        {
                            wiperClickObj.Init(this);
                            wiperClickObj.SetCanUseWithCol(true);
                            DoFadeAllSpriteRenderers(scene1, 0f, 0.5f, () =>
                            {
                                scene1.SetActive(false);
                                MoveDownAndFadeInSequential(listObAppear1, 0.5f, true, 0.2f, () =>
                                {
                                
                                });
                            });
                        });

                        break;
                }
            };

            onExecute = () =>
            {
                if (isFinishStep) return;
                switch (curStepIndex)
                {
                    case 1:
                        if (wiperClickObj.isCompleted)
                        {
                            SetPercentStep(1f);
                            isFinishStep = true;
                        
                            water1.SetActive(true);
                            water1.GetComponent<SpriteRenderer>().DOFade(1f, .75f);
                            DOVirtual.DelayedCall(.55f, () =>
                            {
                                water2.SetActive(true);
                                water2.GetComponent<SpriteRenderer>().DOFade(1f, .75f);
                            });
   
                            DOVirtual.DelayedCall(1.75f, () =>
                            {
                                CheckWinOrNextState();
                            });
                        }
                        break;
                }

            };
            onExit = () =>
            {

            };
        }
    
        protected override void CheckWinOrNextState()
        {
            base.CheckWinOrNextState();
            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrectWithPos(isLastState
                ? iconFinishStepPositions[^1].position
                : iconFinishStepPositions[curStepIndex - 1].position);
            Debug.Log("Check Next State 345");
        }

        // Step hỗn hợp: Arrange + Cutting
        private void CuttingBoardStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
        {
            onEnter = () =>
            {
                isFinishStep = false;
            
                cuttingBoardManager = new CuttingBoardManager();
                cuttingBoardManager.totalItemsToProcess = strawberriesInTray1.Count;
            
                if (knife != null)
                {
                    knife.Init(this);
                    knife.gameObject.SetActive(true);
                    curStepToolOb = knife;
                }

                foreach (var item in listSinkToTray1)
                {
                    item.gameObject.SetActive(false);
                }
            
                for (int i = 0; i < strawberriesInTray1.Count; i++)
                {
                    strawberriesInTray1[i].transform.position = listSinkToTray1[i].transform.position;
                    strawberriesInTray1[i].gameObject.SetActive(true);
                    strawberriesInTray1[i].Init(this);
                    var col = strawberriesInTray1[i].GetComponent<Collider2D>();
                    if (col != null) col.enabled = true;
                }
            };
        
            onExecute = () =>
            {
                if (isFinishStep) return;
            
                if (Input.GetMouseButtonUp(0))
                {
                    HandleCuttingBoardInteraction();
                }
            
                if (cuttingBoardManager != null && cuttingBoardManager.IsAllItemsCompleted())
                {
                    isFinishStep = true;
                    SetPercentStep(1f);
                    GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
                    DOVirtual.DelayedCall(1f, CheckWinOrNextState);
                }
            };
        
            onExit = () =>
            {
                // Disable knife
                if (knife != null)
                {
                    knife.gameObject.SetActive(false);
                }
            
                // Disable all items
                foreach (var item in strawberriesInTray1)
                {
                    if (item != null)
                    {
                        var col = item.GetComponent<Collider2D>();
                        if (col != null) col.enabled = false;
                    }
                }
            };
        }
    
        private void HandleCuttingBoardInteraction()
        {
            if (curBaseOb == null) return;
        
            var strawberry = curBaseOb as StrawberryItem;
            if (strawberry == null) return;
        
            switch (cuttingBoardManager.currentState)
            {
                case CuttingBoardManager.CuttingState.WaitingForItem:
                    if (CanMoveToBoard(strawberry))
                    {
                        MoveStrawberryToBoard(strawberry);
                    }
                    else
                    {
                        strawberry.MoveBackDisabled();
                    }
                    break;
                
                case CuttingBoardManager.CuttingState.ItemCut:
                    // Kéo từ cutting board sang tray2
                    if (strawberry == cuttingBoardManager.currentItem && CanMoveToTray2(strawberry))
                    {
                        MoveStrawberryToTray2(strawberry);
                    }
                    else
                    {
                        strawberry.MoveBack();
                    }
                    break;
                
                default:
                    strawberry.MoveBack();
                    break;
            }
        
            curBaseOb = null;
        }
    
        private bool CanMoveToBoard(StrawberryItem item)
        {
            if (cuttingBoardPosition == null) return false;
            float distance = Vector2.Distance(item.transform.position, item.GetFirstTransPosCorrect.position);
            return distance < item.GetLimitDistance() && cuttingBoardManager.CanPlaceItemOnBoard();
        }
    
        private void MoveStrawberryToBoard(StrawberryItem item)
        {
            item.transform.DOMove(item.GetFirstTransPosCorrect.position, 0.3f)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    item.SetOnCuttingBoard(true);
                
                    if (item.posDefault != null)
                    {
                        item.posDefault = item.GetFirstTransPosCorrect;
                        item.transform.DORotate(new Vector3(0,0,item.posDefault.rotation.eulerAngles.z), 0.3f);
                    }
                
                    cuttingBoardManager.OnItemPlacedOnBoard(item);
                
                    var col = item.GetComponent<Collider2D>();
                    if (col != null) col.enabled = true;
                
                    UpdateCuttingProgress();
                });
        }
    
        private bool CanMoveToTray2(StrawberryItem item)
        {
            if (!item.IsCut() || tray2Positions == null || tray2Positions.Count == 0)
                return false;
        
            foreach (var pos in tray2Positions)
            {
                if (pos.gameObject.activeSelf)
                {
                    float distance = Vector2.Distance(item.transform.position, pos.position);
                    if (distance < 1.5f)
                        return true;
                }
            }
        
            return false;
        }
    
        private void MoveStrawberryToTray2(StrawberryItem item)
        {
            // Tìm vị trí available trong tray2
            Transform targetPos = null;
            foreach (var pos in tray2Positions)
            {
                if (pos.gameObject.activeSelf)
                {
                    targetPos = pos;
                    break;
                }
            }
        
            if (targetPos == null) return;
        
            // AudioManager.Instance.PlaySFX(AudioClipId.PlaceInTray);
        
            item.transform.DOMove(targetPos.position, 0.3f)
                .SetEase(Ease.InOutQuad)
                .OnComplete(() =>
                {
                    item.SetOnCuttingBoard(false);
                    cuttingBoardManager.OnItemMovedToTray2();
                
                    targetPos.gameObject.SetActive(false);
                
                    var col = item.GetComponent<Collider2D>();
                    if (col != null) col.enabled = false;
                
                    // Update progress
                    UpdateCuttingProgress();
                
                    Debug.Log($"Strawberry moved to tray2. Completed: {cuttingBoardManager.itemsCompleted}/{cuttingBoardManager.totalItemsToProcess}");
                });
        }
    
        // Public methods cho Knife
        public bool CanCutStrawberry()
        {
            return cuttingBoardManager != null && cuttingBoardManager.CanCutItem();
        }
    
        public void OnStrawberryCut()
        {
            if (cuttingBoardManager != null)
            {
                cuttingBoardManager.OnItemCut();
                UpdateCuttingProgress();
            }
        }
    
        private void UpdateCuttingProgress()
        {
            if (cuttingBoardManager == null) return;
        
            float progress = (float)cuttingBoardManager.itemsCompleted / cuttingBoardManager.totalItemsToProcess;
            SetPercentStep(progress);
        }


        public override void HandleNextState(LevelStateCtrl curState, LevelStateCtrl nextState)
        {
            nextState.gameObject.SetActive(true);
            curState.transform.DOMoveX(curState.transform.position.x - 18f, 1.2f);
            nextState.transform.DOMoveX(0, 1f).OnComplete(() =>
            {
                levelCtrlFull.OnChangeNextState();
            });
        }

        private void TransitionToNextScene()
        {
            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
            DOVirtual.DelayedCall(1f, () =>
            {
                if (scene1 != null && scene2 != null)
                {
                    scene1.transform.DOLocalMoveX(-18f, 1f)
                        .SetEase(Ease.InOutQuad);
                
                    scene2.transform.DOLocalMoveX(0f, 1f)
                        .SetEase(Ease.InOutQuad)
                        .OnComplete(() =>
                        {
                            scene1.SetActive(false);
                            base.CheckWinOrNextState();
                        });
                }
                else
                {
                    CheckWinOrNextState();
                }
            });
        }
    }
}