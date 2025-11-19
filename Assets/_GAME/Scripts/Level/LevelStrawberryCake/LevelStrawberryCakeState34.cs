using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using _GAME.Scripts.Level.LevelStrawberryCake;
using UnityEngine;
using UnityEngine.Serialization;

public class LevelStrawberryCakeState34 : LevelStateCtrl
{
    public static LevelStrawberryCake Instance;
    
    [SerializeField] protected List<ArrangeOb>  listTrayToBlender;
    [SerializeField] protected List<GameObject> listObAppear1, listObAppear2;
    [SerializeField] protected List<ArrangeOb> lidToJar;
    [SerializeField] protected List<ArrangeOb> jarToKitchen;
    [SerializeField] protected List<ArrangeOb> kitchenToBowl;

    private bool hasTransitioned = false;
    
    [SerializeField] private List<Transform> iconFinishStepPositions;
    [SerializeField] private List<Transform> tray2Positions;

    [SerializeField] private ButtonMotorClickObj switchBlenderMotor;
    [SerializeField] private GameObject strawberryInJar;
    [SerializeField] private GameObject strawberryForegroundInJar;

    
    [SerializeField] private GameObject strawberryInJarPick;
    [SerializeField] private GameObject strawberryFallInJarPick;
    [SerializeField] private GameObject strawberryInCooker;
    
    [SerializeField] private ButtonCookerClickObj switchCookerMotor;
    [SerializeField] private ButtonCookerClickObj switchCookerMotor2;
    [SerializeField] private SpriteRenderer cookerHeatSprite;
    [SerializeField] private SpriteRenderer cookerSmokeSprite;
    [SerializeField] private GameObject timeCooker;
    [SerializeField] private BlenderShakeAnimation blenderShake;

    [SerializeField] private GameObject strawberry1;
    [SerializeField] private GameObject strawberry2;
    [SerializeField] private GameObject strawberry3;
    [SerializeField] private GameObject strawberryFall;
    [SerializeField] private GameObject cookerMask;
    [SerializeField] private SpriteRenderer strawberryInBowlSprite;

    [Header("Ladle Stir Settings")]
    [SerializeField] private List<ArrangeOb> ladleToCooker;
    [SerializeField] private LadleStirTool ladleStirTool;
    private float stirProgress = 0f;
    
    
    [Header("Scene 4 Flour Settings")]
    [SerializeField] private List<ArrangeOb> flourToBowl;
    [SerializeField] private List<ArrangeOb> arrangeLidPowder;
    [SerializeField] private List<ArrangeOb> arrangeSpoonToJarPowder;
    [SerializeField] private List<ArrangeOb> spoonBakingPowderToBowl;
    [SerializeField] private List<ArrangeOb> arrangeLidSalt;
    [SerializeField] private List<ArrangeOb> spoonSaltToBowl;
    [SerializeField] private List<ArrangeOb> bakingSodaToBowl;
    [SerializeField] private List<ArrangeOb> whiskToBowl;
    [SerializeField] private GameObject flourInBowl;
    
    [Header("Whisk Stir Settings")]
    [SerializeField] private WhiskStirTool whiskStirTool;
    private float whiskProgress = 0f;

    public override void Init(BaseLevelCtrl baseLevelCtrl)
    {
        base.Init(baseLevelCtrl);
    }

    protected override void InitDicStepAction()
    {
        _stepActions = new Dictionary<StepType, MainStep.StepAction>()
        {
            { StepType.Arrange, ArrangeStep },
            { StepType.Click, ClickStep },
            { StepType.Pour, StirStep },
            { StepType.BlendHand, WhiskStep },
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
                    foreach (var item in listObAppear1)
                        item.SetActive(false);
                    DOVirtual.DelayedCall(0.2f, () =>
                    {
                        MoveDownAndFadeInSequential(listObAppear1, 0.5f, true, 0.2f, () =>
                        {
                        });
                    });
                    _curLiAs = listTrayToBlender.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 1:
                    _curLiAs = lidToJar.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 3:
                    _curLiAs = lidToJar.ToList();
                    (lidToJar[0].posCorrects[0], lidToJar[0].posDefault) = (lidToJar[0].posDefault, lidToJar[0].posCorrects[0]);
                    HandleListArrange(_curLiAs);
                    break;
                case 4:
                    _curLiAs = jarToKitchen.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                
                case 6:
                    _curLiAs = ladleToCooker.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 9:
                    _curLiAs = kitchenToBowl.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 10:
                    foreach (var item in listObAppear2)
                        item.SetActive(false);
                    DOVirtual.DelayedCall(0.2f, () =>
                    {
                        MoveDownAndFadeInSequential(listObAppear2, 0.5f, true, 0.2f, () =>
                        {
                        });
                    });
                    _curLiAs = flourToBowl.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 11:
                    _curLiAs = arrangeLidPowder.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 12:
                    _curLiAs = arrangeSpoonToJarPowder.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 13:
                    _curLiAs = spoonBakingPowderToBowl.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 14:
                    _curLiAs = arrangeLidSalt.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 15:
                    _curLiAs = spoonSaltToBowl.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 16:
                    _curLiAs = bakingSodaToBowl.ToList();
                    HandleListArrange(_curLiAs);
                    break;
                case 17:
                    _curLiAs = whiskToBowl.ToList();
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
                if (curStepIndex == 4)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        ob.transform.DORotate(new Vector3(0, 0, 35f), 0.5f)
                            .SetEase(Ease.OutQuad);
                        
                        strawberryInJar.SetActive(true);
                        strawberryFallInJarPick.SetActive(true);
                        strawberryInCooker.SetActive(true);
                        strawberryForegroundInJar.SetActive(true);

                        SpriteRenderer sr1 = strawberryInJar.GetComponent<SpriteRenderer>();
                        SpriteRenderer sr2 = strawberryFallInJarPick.GetComponent<SpriteRenderer>();
                        SpriteRenderer sr3 = strawberryInCooker.GetComponent<SpriteRenderer>();
                        SpriteRenderer sr4 = strawberryForegroundInJar.GetComponent<SpriteRenderer>();

                        Sequence seq = DOTween.Sequence();
                        seq.Append(sr1.DOFade(1f, 0.3f));
                        seq.AppendInterval(0.2f);
                        seq.Append(sr2.DOFade(1f, 0.3f));
                        seq.AppendInterval(0.2f);
                        seq.Append(sr3.DOFade(1f, 0.8f));
                        seq.Append(sr4.DOFade(1f, 0.2f));
                        seq.AppendInterval(0.2f);
                        seq.Append(sr1.DOFade(0f, 0.5f));
                        seq.AppendInterval(.1f);
                        seq.Append(sr2.DOFade(0f, 0.4f));
                        seq.AppendInterval(.25f);
                        seq.Append(ob.transform.DORotate(new Vector3(0, 0, 0f), 0.5f)
                            .SetEase(Ease.OutQuad));
                        seq.AppendInterval(0.2f);
                            seq.OnComplete(()=>
                            {
                                if (ob != null) ob.MoveBack();
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });

                    });
                    return;

                }
                else if (curStepIndex == 6)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        ladleStirTool.gameObject.SetActive(true);
                        ladleStirTool.gameObject.GetComponent<BoxCollider2D>().enabled = true;
                        ladleToCooker[0].gameObject.SetActive(false);
                        
                    });
                }
                else if (curStepIndex == 9)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        ob.transform.DORotate(new Vector3(0, 0, -20f), 0.5f)
                            .SetEase(Ease.OutQuad);
                        
                        var col = ob.GetComponent<Collider2D>();
                        if (col != null) col.enabled = false;
                        curBaseOb = null;

                        cookerMask.SetActive(true);
                        strawberryInBowlSprite.gameObject.SetActive(true);
                        
                        strawberry1.SetActive(true);
                        strawberry2.SetActive(true);
                        strawberry3.SetActive(true);
                        strawberryFall.SetActive(true);
                        
                        SpriteRenderer sr1 = strawberry1.GetComponent<SpriteRenderer>();
                        SpriteRenderer sr2 = strawberry2.GetComponent<SpriteRenderer>();
                        SpriteRenderer sr3 = strawberry3.GetComponent<SpriteRenderer>();
                        SpriteRenderer sr4 = strawberryFall.GetComponent<SpriteRenderer>();
                        Sequence seq = DOTween.Sequence();

                        seq.AppendCallback(() =>
                        {
                            SpriteRenderer sr5 = strawberryInCooker.GetComponent<SpriteRenderer>();

                            seq.Append(sr1.DOFade(1f, 0.3f));
                            seq.Append(sr2.DOFade(1f, 0.3f));
                            seq.Append(sr3.DOFade(1f, 0.3f));
                            seq.Append(sr5.DOFade(0f, 0.3f));
                        });
                        seq.Append(sr4.DOFade(1f, 0.3f));
                        seq.AppendInterval(0.2f);
                        seq.Append(sr1.DOFade(0f, 0.3f));
                        seq.Append(strawberryInBowlSprite.DOFade(1f, 0.8f));
                        seq.AppendInterval(0.2f);
                        seq.Append(sr2.DOFade(0f, 0.3f));
                        seq.AppendInterval(0.2f);
                        seq.Append(sr3.DOFade(0f, 0.3f));
                        seq.Append(sr4.DOFade(0f, 0.3f));
                        seq.Append(ob.transform.DORotate(new Vector3(0, 0, 0f), 0.5f)
                            .SetEase(Ease.OutQuad));
                        seq.AppendInterval(0.2f);
                        seq.OnComplete(()=>
                        {
                            if (ob != null) ob.MoveBack(false);
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                if (curStepIndex == 9 && !hasTransitioned)
                                {
                                    hasTransitioned = true;
                                    GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrectWithPos(steps.Count == curStepIndex
                                        ? iconFinishStepPositions[^1].position
                                        : iconFinishStepPositions[curStepIndex].position);
                                    DOVirtual.DelayedCall(.2f, TransitionToNextScene);
                                }
                        });

                    });
                    return;

                }
                else if (curStepIndex == 10)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        FlourBowlItem item = ob.GetComponent<FlourBowlItem>();
                        
                        Sequence seq = DOTween.Sequence();
                        seq.AppendCallback(() =>
                        {
                            item.flourFall.gameObject.SetActive(true);
                            item.flourFall.DOFade(1f, 0.3f);
                        });
                        seq.AppendCallback(() =>
                        {
                            flourInBowl.SetActive(true);
                            flourInBowl.GetComponent<SpriteRenderer>().DOFade(1f, 0.5f);
                        });
                        seq.AppendInterval(.45f);
                        seq.AppendCallback(() =>
                        {
                            item.flour.DOFade(0f, 0.5f);
                        });
                        seq.AppendInterval(.45f);
                        seq.AppendCallback(() =>
                        {
                            item.flourFall.DOFade(0f, 0.3f);
                        });
                        seq.AppendInterval(1f);
                        seq.OnComplete(()=>
                        {
                            item.flour.gameObject.SetActive(false);
                            if (ob != null) ob.MoveBack();
                            curBaseOb = null;
                            isFinishStep = true;
                            SetPercentStep(1f);
                            CheckWinOrNextState();
                        });

                    });
                    return;

                }
                else if (curStepIndex == 13 || curStepIndex == 15)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        SpoonItem item = ob.GetComponent<SpoonItem>();
                        Sequence scoopSequence = DOTween.Sequence();
                        scoopSequence.Append(
                            item.transform.DORotate(new Vector3(0,0,25), 0.25f)
                                .SetEase(Ease.OutQuad)
                        );
                        scoopSequence.AppendInterval(0.5f);
                        scoopSequence.AppendCallback(()=>
                        {
                            item.saltSprite.DOFade(0, 0.3f);
                        });
                        scoopSequence.Append(
                            item.transform.DORotate(new Vector3(0,0,0), 0.25f)
                                .SetEase(Ease.OutQuad)
                        );
                        scoopSequence.Append(
                            item.transform.DOMove(item.spoonTransformMove.transform.position, 0.25f)
                                .SetEase(Ease.OutQuad)
                        );
                        scoopSequence.AppendInterval(1f);
                        scoopSequence.OnComplete(()=>
                        {
                            if (ob != null) ob.MoveBack();
                            curBaseOb = null;
                            isFinishStep = true;
                            SetPercentStep(1f);
                            CheckWinOrNextState();
                        });

                    });
                    return;

                }
                else if (curStepIndex == 16)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        BakingSodaItem item = ob.GetComponent<BakingSodaItem>();
                        Sequence scoopSequence = DOTween.Sequence();
                        scoopSequence.Append(
                            item.transform.DORotate(new Vector3(0,0,45), 0.35f)
                                .SetEase(Ease.OutQuad)
                        );
                        scoopSequence.AppendCallback(()=>
                        {
                            item.flourFall.gameObject.SetActive(true);
                            item.flourFall.GetComponent<SpriteRenderer>().enabled = true;
                            item.flourFall.DOFade(0, 0);
                            item.flourFall.DOFade(1, 0.3f);
                        });
                        scoopSequence.AppendInterval(1.25f);
                        scoopSequence.AppendCallback(()=>
                        {
                            item.flourFall.DOFade(0, 0.3f);
                        });
                        scoopSequence.Append(
                            item.transform.DORotate(new Vector3(0,0,0), 0.35f)
                                .SetEase(Ease.OutQuad)
                        );
                        scoopSequence.Append(
                            item.transform.DOMove(item.bakingSodaTransformMove.transform.position, 0.35f)
                                .SetEase(Ease.OutQuad)
                        );
                        scoopSequence.AppendInterval(.5f);
                        scoopSequence.AppendCallback(()=>
                        {
                            item.ResetSortingLayer();
                        });
                        scoopSequence.AppendInterval(1f);
                        scoopSequence.OnComplete(()=>
                        {
                            if (ob != null) ob.MoveBack();
                            curBaseOb = null;
                            isFinishStep = true;
                            SetPercentStep(1f);
                            CheckWinOrNextState();
                        });

                    });
                    return;

                }
                else if (curStepIndex == 17)
                {
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        whiskToBowl[0].gameObject.SetActive(false);
                        whiskStirTool.gameObject.SetActive(true);
                    });
                }
                else
                {
                    ob?.MoveInMultiplePlaces();
                }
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
            
                DOVirtual.DelayedCall(0.2f, CheckWinOrNextState);
        };

        onExit = () =>
        {
            // if (curStepIndex == 5)
            // {
            //     foreach (var item in listSinkToTray1)
            //         item.gameObject.SetActive(false);
            // }
        };
    }
    
    private void TransitionToNextScene()
    {
        DOVirtual.DelayedCall(1f, () =>
        {
            if (scene3 != null && scene4 != null)
            {
                scene3.transform.DOLocalMoveX(-18f, 1f)
                    .SetEase(Ease.InOutQuad);
                
                scene4.transform.DOLocalMoveX(0f, 1f)
                    .SetEase(Ease.InOutQuad)
                    .OnComplete(() =>
                    {
                        scene3.SetActive(false);
                        base.CheckWinOrNextState();
                    });
            }
            else
            {
                CheckWinOrNextState();
            }
        });
    }
    
    public GameObject scene3, scene4;
    private void ClickStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
    {
        onEnter = () =>
        {
            switch (curStepIndex)
            {
                case 2:
                    switchBlenderMotor.Init(this);
                    switchBlenderMotor.SetCanUseWithCol(true);
                    break;
                case 5:
                    switchCookerMotor.Init(this);
                    switchCookerMotor.SetCanUseWithCol(true);
                    break;
                case 8:
                    switchCookerMotor.gameObject.SetActive(false);
                    switchCookerMotor2.gameObject.SetActive(true);
                    switchCookerMotor2.Init(this);
                    switchCookerMotor2.SetCanUseWithCol(true);
                    if (ladleToCooker != null && ladleToCooker.Count > 0)
                    {
                        ladleToCooker[0].gameObject.SetActive(true);
                        ladleToCooker[0].MoveBack();
                    }
                    if (ladleStirTool != null)
                    {
                        ladleStirTool.gameObject.SetActive(false);
                    }
                    break;
            }
        };

        onExecute = () =>
        {
            if (isFinishStep) return;
            switch (curStepIndex)
            {
                case 2:
                    if (switchBlenderMotor.isCompleted)
                    {
                        if (blenderShake != null )
                        {
                            blenderShake.StartShake(2.5f);
                        }
                        Sequence seq = DOTween.Sequence();
                        seq.AppendCallback(() =>
                        {
                            foreach (var t in listTrayToBlender)
                            {
                                t.GetComponent<SpriteRenderer>().DOFade(0, 0.5f);
                            }
                        });
                        seq.Append(strawberryInJar.GetComponent<SpriteRenderer>().DOFade(1f, 0.5f));
                        seq.AppendCallback(()=>
                        {
                            strawberryInJar.SetActive(true);
                        });
                        seq.AppendInterval(1f);
                        seq.AppendCallback(() =>
                        {
                            foreach (var t in listTrayToBlender)
                            {
                                t.gameObject.SetActive(false);
                            }
                        });
                        isFinishStep = true;
                        SetPercentStep(1f);
                        strawberryForegroundInJar.SetActive(true);
                        
                        DoFadeInSprite(strawberryInJar.GetComponent<SpriteRenderer>());
                        DoFadeInSprite(strawberryForegroundInJar.GetComponent<SpriteRenderer>());
                        
                        switchBlenderMotor.transform.DORotate(new Vector3(0, 0, 0f),0.5f);
                        switchBlenderMotor.SetCanUseWithCol(false);

                        DOVirtual.DelayedCall(2.5f, () =>
                        {
                            if (blenderShake != null)
                            {
                                blenderShake.StopShake();
                            }
                            CheckWinOrNextState();
                        });
                    }
                    break;
                case 5:
                    if (switchCookerMotor.isCompleted)
                    {
                        cookerHeatSprite.gameObject.SetActive(true);
                        isFinishStep = true;
                        SetPercentStep(1f);
                        switchCookerMotor.SetCanUseWithCol(false);

                        Sequence seq = DOTween.Sequence();
                        seq.Append(cookerHeatSprite.DOFade(1f, 0.3f));
                        seq.AppendInterval(1f);
                        // seq.AppendInterval(0.2f);
                        // seq.AppendCallback(() =>
                        // {
                        //     timeCooker.GetComponent<TimeRadialFill>().StartFill();
                        // });
                        // seq.AppendInterval(3f);
                        // seq.AppendCallback(() =>
                        // {
                        //     timeCooker.SetActive(false);
                        // });
                        // seq.Append(cookerSmokeSprite.DOFade(1f, 0.5f));
                        // seq.AppendInterval(1f);
                        // seq.Append(cookerHeatSprite.DOFade(0f, 0.2f));
                        // seq.Append(cookerSmokeSprite.DOFade(0f, 0.2f));
                        seq.OnComplete(()=>
                        {
                            // switchCookerMotor.transform.DORotate(new Vector3(0, 0, 0f),0.5f);
                            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
                            CheckWinOrNextState();
                        });
                    }
                    break;
                case 8:
                    if (switchCookerMotor2.isCompleted)
                    {
                        isFinishStep = true;
                        SetPercentStep(1f);
                        Sequence seq1 = DOTween.Sequence();
                        seq1.Append(cookerHeatSprite.DOFade(0f, 0.3f));
                        seq1.Append(cookerSmokeSprite.DOFade(0f, 0.3f));
                        if (switchCookerMotor2 != null)
                        {
                            switchCookerMotor2.transform.DORotate(new Vector3(0, 0, 0f), 0.5f);
                        }
                        if (cookerHeatSprite != null)
                        {
                            seq1.AppendInterval(0.2f);
                            seq1.OnComplete(() =>
                            {
                                curBaseOb = null;
                            });

                            DOVirtual.DelayedCall(1f, () =>
                            {
                                CheckWinOrNextState();
                            });
                        }
                    }
                    break;
            }
        };
        onExit = () =>
        {

        };
    }

    private void StirStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
    {
        onEnter = () =>
        {
            isFinishStep = false;
            stirProgress = 0f;
            
            switch (curStepIndex)
            {
                case 7:
                    if (ladleStirTool != null)
                    {
                        ladleStirTool.Init(this);
                        ladleStirTool.gameObject.SetActive(true);
                        ladleStirTool.ResetStir();
                        curStepToolOb = ladleStirTool;
                    }
                    
                    // Hiển thị đồng hồ và cooker smoke
                    if (timeCooker != null)
                    {
                        timeCooker.SetActive(true);
                    }
                    
                    if (cookerSmokeSprite != null)
                    {
                        cookerSmokeSprite.gameObject.SetActive(true);
                        cookerSmokeSprite.color = new Color(
                            cookerSmokeSprite.color.r, 
                            cookerSmokeSprite.color.g, 
                            cookerSmokeSprite.color.b, 
                            0f
                        );
                    }
                    break;
            }
        };

        onExecute = () =>
        {
            if (isFinishStep) return;
            
            switch (curStepIndex)
            {
                case 7:
                    if (stirProgress >= 1f)
                    {
                        isFinishStep = true;
                        SetPercentStep(1f);
                        if (timeCooker != null)
                        {
                            timeCooker.SetActive(false);
                        }
                        
                        Sequence seq = DOTween.Sequence();
                        // if (cookerHeatSprite != null)
                        // {
                        //     seq.Append(cookerHeatSprite.DOFade(0f, 0.3f));
                        // }
                        if (cookerSmokeSprite != null)
                        {
                            seq.Join(cookerSmokeSprite.DOFade(1f, 0.5f));
                        }
                        seq.AppendInterval(0.2f);
                        seq.OnComplete(() =>
                        {
                            // if (switchCookerMotor != null)
                            // {
                            //     switchCookerMotor.transform.DORotate(new Vector3(0, 0, 0f), 0.5f);
                            // }
                            // if (ladleToCooker != null && ladleToCooker.Count > 0)
                            // {
                            //     ladleToCooker[0].gameObject.SetActive(true);
                            // }
                            // if (ladleStirTool != null)
                            // {
                            //     ladleStirTool.gameObject.SetActive(false);
                            // }
                            
                            curBaseOb = null;
                        });
                        
                        DOVirtual.DelayedCall(1f, CheckWinOrNextState);
                    }
                    break;
            }
        };

        onExit = () =>
        {

            if (ladleStirTool != null)
            {
                ladleStirTool.gameObject.SetActive(false);
            }
            
            if (timeCooker != null)
            {
                timeCooker.SetActive(false);
            }
        };
    }
    
    public void SetStirProgress(float progress)
    {
        stirProgress = progress;
        SetPercentStep(progress);
        
        if (timeCooker != null && timeCooker.activeSelf)
        {
            var timeRadialFill = timeCooker.GetComponent<TimeRadialFill>();
            if (timeRadialFill != null)
            {
                timeRadialFill.SetFillAmount(progress);
            }
        }
    }
    
    public void OnStirCompleted()
    {
        stirProgress = 1f;
        SetPercentStep(1f);
    }

    public List<BaseTool> toolDisAppears;
    public SpriteRenderer bgWin;
    protected override void Win()
    {
        _mainStep.onExit?.Invoke();
        var delay = 0f;
        for (int i = 0; i < toolDisAppears.Count; i++)
        {
            var tool = toolDisAppears[i];
            tool.Move(tool.transform.position, tool.transform.position + Vector3.down * 50f, 1f,delay, () =>
            {
                tool.gameObject.SetActive(false);
            });
            delay += 0.1f*i;
        }
        bgWin.gameObject.SetActive(true);
        bgWin.DOFade(1f, 1f);
        DOVirtual.DelayedCall(8f, () =>
        {
            base.Win();
        });
    }

    private void WhiskStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
    {
        onEnter = () =>
        {
            isFinishStep = false;
            whiskProgress = 0f;
            
            switch (curStepIndex)
            {
                case 18:
                    if (whiskStirTool != null)
                    {
                        whiskStirTool.Init(this);
                        whiskStirTool.gameObject.SetActive(true);
                        whiskStirTool.ResetWhisk();
                        curStepToolOb = whiskStirTool;
                    }
                    break;
            }
        };

        onExecute = () =>
        {
            if (isFinishStep) return;
            
            switch (curStepIndex)
            {
                case 18:
                    if (whiskProgress >= 1f)
                    {
                        isFinishStep = true;
                        SetPercentStep(1f);
                        DOVirtual.DelayedCall(0.5f, CheckWinOrNextState);
                    }
                    break;
            }
        };

        onExit = () =>
        {
            if (whiskStirTool != null)
            {
                whiskStirTool.gameObject.SetActive(false);
            }
        };
    }

    public void SetWhiskProgress(float progress)
    {
        whiskProgress = progress;
        SetPercentStep(progress);
    }

    public void OnWhiskCompleted()
    {
        whiskProgress = 1f;
        SetPercentStep(1f);
        
        GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
    }
    
    protected override void CheckWinOrNextState()
    {
        base.CheckWinOrNextState();
        GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrectWithPos(steps.Count == curStepIndex
            ? iconFinishStepPositions[^1].position
            : iconFinishStepPositions[curStepIndex - 1].position);
        Debug.Log("Check Next State 345");
    }
    
    private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
    {
        spriteRenderer.DOFade(0f, 0.5f);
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
    
    private void DoFadeInSprite(SpriteRenderer spriteRenderer)
    {
        spriteRenderer.DOFade(1f, 0.5f);
    }
}

