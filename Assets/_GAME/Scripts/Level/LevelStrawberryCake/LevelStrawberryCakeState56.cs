using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class LevelStrawberryCakeState56 : LevelStateCtrl
    {
        public static global::_GAME.Scripts.Level.LevelStrawberryCake.LevelStrawberryCakeState56 Instance;
    
        [SerializeField] protected List<GameObject> listObAppear1, listObAppear2;
        [SerializeField] protected List<ArrangeOb>  butterToBowl;
        [SerializeField] protected List<ArrangeOb> bowlToMachineBlend;
        [SerializeField] protected List<ArrangeOb> lidSugar;
        [SerializeField] protected List<ArrangeOb> sugarToBowl;
        [SerializeField] protected List<ArrangeOb> lidVanillaOpen;
        [SerializeField] protected List<ArrangeOb> vanillaToBowl;
        [SerializeField] protected List<ArrangeOb> bowlEggToPrepare;
        [SerializeField] protected List<ArrangeOb> eggToBowlEgg;
        [SerializeField] protected List<ArrangeOb> bowlEggToBowl;
        [SerializeField] protected List<ArrangeOb> stirToStrawberryBowl;
        [SerializeField] protected List<ArrangeOb> stirToBowl;
        [SerializeField] protected List<ArrangeOb> flourBowlToBowl;
        [SerializeField] protected List<ArrangeOb> milkToBowl;

        public SpriteRenderer eggInBowlArrangeToBowl;
        public SpriteRenderer strawInSpoonToBowl;

        public GameObject motorUp;
        public GameObject motorDown;

        private bool hasBlendedButter = false; 
        private bool hasBlendedStraw = false; 
        private bool hasBlendedFinal = false; 

        private bool hasTransitioned = false;
    
        [SerializeField] private List<Transform> iconFinishStepPositions;
        [SerializeField] private ButtonBlendMachineClickObj btnActiveBlendMachine;
        [SerializeField] private ButtonBlendMachineClickObj btnActiveBlendMachine2;
        [SerializeField] private ButtonBlendMachineClickObj btnActiveBlendMachine3;
        
        
        [Header("SCENE 4 PROPERTY")]
        [SerializeField] protected List<GameObject> listObAppear3;
        [SerializeField] protected List<ArrangeOb> bowlStrawberry;
        [SerializeField] protected List<ArrangeOb> oilSpayBottle;
        [SerializeField] protected List<ArrangeOb> stencils;
        [SerializeField] protected List<ArrangeOb> bowlToGriller;
        [SerializeField] protected List<ArrangeOb> bowlInGrillerToCarpet;
        
        public ButtonCloseGrillerClickObj grillerClose;
        public ButtonOpenGrillerClickObj grillerOpen;

        public ButtonStartGrillerClickObj startGriller;
        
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
            };
        }
        void HandleDisableListArrange(ArrangeOb Item)
        {
            var col = Item.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
        public int StepIndex => curStepIndex;
        private List<ArrangeOb> _curLiAs = new List<ArrangeOb>();
        private void ArrangeStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
        {
            _curLiAs.Clear();
            float sumOfItem = 0;
            int sumOfItem2 = 0;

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
                        _curLiAs = butterToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 1:
                        _curLiAs = bowlToMachineBlend.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 3:
                        _curLiAs = lidSugar.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 4:
                        _curLiAs = sugarToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 5:
                        _curLiAs = lidVanillaOpen.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 6:
                        _curLiAs = vanillaToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 7:
                        _curLiAs = bowlEggToPrepare.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 8:
                        _curLiAs = eggToBowlEgg.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 9:
                        _curLiAs = bowlEggToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 10:
                        _curLiAs = stirToStrawberryBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 11:
                        _curLiAs = stirToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 13:
                        _curLiAs = flourBowlToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 14:
                        _curLiAs = milkToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 16:
                        foreach (var item in listObAppear2)
                            item.SetActive(false);
                        DOVirtual.DelayedCall(0.2f, () =>
                        {
                            MoveDownAndFadeInSequential(listObAppear2, 0.5f, true, 0.2f, () =>
                            {
                            });
                        });
                        _curLiAs = oilSpayBottle.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 17:
                        _curLiAs = stencils.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 18:
                        _curLiAs = bowlStrawberry.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 20:
                        _curLiAs = bowlToGriller.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 23:
                        _curLiAs = bowlInGrillerToCarpet.ToList();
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
                    HandleDisableListArrange(ob);
                    _curLiAs?.Remove(ob);
                    if (curStepIndex == 0)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            ob.gameObject.SetActive(false);
                            var item = bowlToMachineBlend[0].GetComponent<BowlLargeItem>();
                            item.butter[sumOfItem2].gameObject.SetActive(true);
                            item.butter[sumOfItem2].GetComponent<SpriteRenderer>().enabled = true;
                            item.butter[sumOfItem2].DOFade(0,0);
                            item.butter[sumOfItem2].DOFade(1f,0.2f);
                            sumOfItem2++;
                        });
                    }
                    else if (curStepIndex == 4)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            SpoonItem item = ob.GetComponent<SpoonItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,45), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendInterval(.45f);
                            scoopSequence.AppendCallback(()=>
                            {
                                item.saltSprite.DOFade(0, 0.3f);
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().sugar.DOFade(1f,0.2f);
                            });
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,0), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.Append(
                                item.transform.DOMove(item.spoonTransformMove.transform.position, 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.OnComplete(()=>
                            {
                                if (ob != null) ob.MoveBackDisabled();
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
                            VanillaItem item = ob.GetComponent<VanillaItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,-103), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendCallback(()=>
                            {
                                item.fall.DOFade(1, 0.3f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().vanilla.DOFade(1f,0.5f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                                item.fall.DOFade(0, 0.3f);
                            });
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,0), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.Append(
                                item.transform.DOMove(item.TransformMove.transform.position, 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.OnComplete(()=>
                            {
                                if (ob != null) ob.MoveBackDisabled();
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    else if (curStepIndex == 7)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                
                        });
                    }
                    else if (curStepIndex == 8)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            bowlEggToPrepare[0].gameObject.SetActive(false);
                            bowlEggToBowl[0].gameObject.SetActive(true);
                            eggInBowlArrangeToBowl.gameObject.SetActive(true);
                            eggInBowlArrangeToBowl.GetComponent<SpriteRenderer>().enabled = true;
                            eggInBowlArrangeToBowl.DOFade(1f, 0.3f);
                        });
                    }
                    else if (curStepIndex == 9)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            curBaseOb = null;
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.AppendInterval(.35f);
                            scoopSequence.AppendCallback(()=>
                            {
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().egg.DOFade(1f,0.5f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            eggInBowlArrangeToBowl.DOFade(0f, 0.3f);
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.OnComplete(()=>
                            {
                                if (ob != null) ob.MoveBackDisabled();
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    else if (curStepIndex == 11)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            curBaseOb = null;
                            SpoonItem item = ob.GetComponent<SpoonItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().strawberry.DOFade(1f,0.5f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.Append(
                                item.transform.DOMove(item.spoonTransformMove.transform.position, 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            strawInSpoonToBowl.DOFade(0f, 0.3f);
                            scoopSequence.AppendInterval(1f);
                            scoopSequence.OnComplete(()=>
                            {
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    else if (curStepIndex == 13)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            curBaseOb = null;
                            FlourBowlItem item = ob.GetComponent<FlourBowlItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().flour.DOFade(1f,0.5f);
                            });
                            scoopSequence.AppendCallback(()=>
                            {
                                item.flour.DOFade(0, 0.3f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,0), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.Append(
                                item.transform.DOMove(item.transformMove.transform.position, 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.OnComplete(()=>
                            {
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    else if (curStepIndex == 14)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            curBaseOb = null;
                            MilkItem item = ob.GetComponent<MilkItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,-103), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendCallback(()=>
                            {
                                item.milkSprite.DOFade(1, 0.3f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().milk.DOFade(1f,0.5f);
                            });
                            scoopSequence.AppendCallback(()=>
                            {
                                bowlToMachineBlend[0].GetComponent<BowlLargeItem>().vanilla.DOFade(1f,0.5f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                                item.milkSprite.DOFade(0, 0.3f);
                            });
                            scoopSequence.Append(
                                item.transform.DORotate(new Vector3(0,0,0), 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.Append(
                                item.transform.DOMove(item.milkTransformMove.transform.position, 0.35f)
                                    .SetEase(Ease.OutQuad)
                            );
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.OnComplete(()=>
                            {
                                item.SetDefaultLayer();
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    // else if (curStepIndex == 16)
                    // {
                    //     ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    //     {
                    //         curBaseOb = null;
                    //         isFinishStep = true;
                    //         SetPercentStep(1f);
                    //         CheckWinOrNextState();
                    //     });
                    //     return;
                    // }
                    // else if (curStepIndex == 17)
                    // {
                    //     ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    //     {
                    //         curBaseOb = null;
                    //         isFinishStep = true;
                    //         SetPercentStep(1f);
                    //         CheckWinOrNextState();
                    //     });
                    //     return;
                    // }
                    // else if (curStepIndex == 18)
                    // {
                    //     ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    //     {
                    //         curBaseOb = null;
                    //         isFinishStep = true;
                    //         SetPercentStep(1f);
                    //         CheckWinOrNextState();
                    //     });
                    //     return;
                    // }
                    else if (curStepIndex == 23)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            curBaseOb = null;
                            isFinishStep = true;
                            SetPercentStep(1f);
                            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrectWithPos(steps.Count == curStepIndex
                                ? iconFinishStepPositions[^1].position
                                : iconFinishStepPositions[curStepIndex].position);
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.AppendInterval(.75f);
                            scoopSequence.OnComplete(()=>
                            {
                                DOVirtual.DelayedCall(0.2f, CheckWinOrNextState);
                            });
                        });
                        return;
                    }
                    else
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            curBaseOb = null;
                        });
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
                        motorUp?.SetActive(false);
                        motorDown?.SetActive(true);
                        btnActiveBlendMachine.gameObject.SetActive(true);
                        btnActiveBlendMachine.Init(this);
                        btnActiveBlendMachine.SetCanUseWithCol(true);
                        btnActiveBlendMachine.arrow.localEulerAngles = new Vector3(0, 0, 107f);
                        break;
                    
                    case 12:
                        motorUp?.SetActive(false);
                        motorDown?.SetActive(true);
                        btnActiveBlendMachine2.gameObject.SetActive(true);
                        btnActiveBlendMachine2.Init(this);
                        btnActiveBlendMachine2.SetCanUseWithCol(true);
                        btnActiveBlendMachine2.arrow.localEulerAngles = new Vector3(0, 0, 107f);
                        break;
                    
                    case 15:
                        motorUp?.SetActive(false);
                        motorDown?.SetActive(true);
                        btnActiveBlendMachine3.gameObject.SetActive(true);
                        btnActiveBlendMachine3.Init(this);
                        btnActiveBlendMachine3.SetCanUseWithCol(true);
                        btnActiveBlendMachine3.arrow.localEulerAngles = new Vector3(0, 0, 107f);
                        break;
                    case 19:
                        grillerClose.Init(this);
                        grillerClose.SetCanUseWithCol(true);
                        break;
      
                    case 21:
                        grillerOpen.Init(this);
                        grillerOpen.SetCanUseWithCol(true);
                        break;
                    case 22:
                        startGriller.Init(this);
                        startGriller.SetupCanvasTimer();
                        startGriller.SetCanUseWithCol(true);
                        break;
                }
            };

            onExecute = () =>
            {
                if (isFinishStep) return;
                
                switch (curStepIndex)
                {
                    case 2:
                        if (btnActiveBlendMachine.onClickDown)
                        {
                            Sequence blendSeq1 = DOTween.Sequence();
                            blendSeq1.AppendInterval(1f);
                            blendSeq1.AppendCallback(DoFadeButterPuree);
                        }
                        if (btnActiveBlendMachine.isCompleted)
                        {
                            isFinishStep = true;
                            SetPercentStep(1f);
                            Sequence blendSeq = DOTween.Sequence();
                            blendSeq.AppendInterval(0.2f);
                            blendSeq.AppendCallback(() =>
                            {
                                curBaseOb = null;
                            });
                            blendSeq.OnComplete(() =>
                            {
                                CheckWinOrNextState();
                            });
                        }
                        break;

                    case 12:
                        if (btnActiveBlendMachine2.onClickDown)
                        {
                            Sequence blendSeq2 = DOTween.Sequence();
                            blendSeq2.AppendInterval(1f);
                            blendSeq2.AppendCallback(DoFadeStrawPuree);
                        }
         
                        if (btnActiveBlendMachine2.isCompleted)
                        {
                            hasBlendedStraw = true;
                            isFinishStep = true;
                            SetPercentStep(1f);
                            
                            Sequence blendSeq = DOTween.Sequence();
                            blendSeq.AppendInterval(0.2f);
                            blendSeq.AppendCallback(() =>
                            {
                                curBaseOb = null;
                            });
                            blendSeq.OnComplete(() =>
                            {
                                CheckWinOrNextState();
                            });
                        }
                        break;
                    
                    case 15:
                        if (btnActiveBlendMachine3.onClickDown)
                        {
                            Sequence blendSeq3 = DOTween.Sequence();
                            blendSeq3.AppendInterval(1f);
                            blendSeq3.AppendCallback(DoFadeStrawPureeFinal);
                        }
                        if (btnActiveBlendMachine3.isCompleted  && !hasBlendedFinal)
                        {
                            isFinishStep = true;
                            SetPercentStep(1f);
                            Sequence seq1 = DOTween.Sequence();
                            if (btnActiveBlendMachine3 != null)
                            {
                                btnActiveBlendMachine3.arrow.transform.DORotate(new Vector3(0, 0, 0f), 2f);
                            }
                            seq1.AppendInterval(0.2f);
                            seq1.OnComplete(() =>
                            {
                                curBaseOb = null;
                            });
                            
                            if (!hasTransitioned)
                            {
                                hasTransitioned = true;
                                GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrectWithPos(
                                    steps.Count == curStepIndex
                                        ? iconFinishStepPositions[^1].position
                                        : iconFinishStepPositions[curStepIndex].position);
                                DOVirtual.DelayedCall(1.25f, TransitionToNextScene);
                            }
                        }
                        break;
                    case 19:
                        if (grillerClose.isCompleted)
                        {
                            isFinishStep = true;
                            SetPercentStep(1f);
                            curBaseOb = null;
                            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
                            CheckWinOrNextState();
                        }
                        break;
                    case 21:
                        if (grillerOpen.isCompleted)
                        {
                            isFinishStep = true;
                            SetPercentStep(1f);
                            curBaseOb = null;
                            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
                            CheckWinOrNextState();
                        }
                        break;
                    case 22:
                        if (startGriller.isCompleted)
                        {
                            isFinishStep = true;
                            SetPercentStep(1f);
                            curBaseOb = null;
                            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
                            CheckWinOrNextState();
                        }
                        break;
                }
            };
            
            onExit = () =>
            {
                motorUp?.SetActive(true);
                motorDown?.SetActive(false);
            };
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
        protected override void CheckWinOrNextState()
        {
            base.CheckWinOrNextState();
            GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrectWithPos(steps.Count == curStepIndex
                ? iconFinishStepPositions[^1].position
                : iconFinishStepPositions[curStepIndex - 1].position);
            Debug.Log("Check Next State 345");
        }

        private void DoFadeButterPuree()
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(bowlToMachineBlend[0].GetComponent<BowlLargeItem>().butterPuree.DOFade(1f, 0.2f));
            seq.AppendInterval(0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().butter[0].DOFade(0f,0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().butter[1].DOFade(0f,0.2f);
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
        
        private void DoFadeStrawPuree()
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(bowlToMachineBlend[0].GetComponent<BowlLargeItem>().strawPuree.DOFade(1f, 0.2f));
            seq.AppendInterval(0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().sugar.DOFade(0f,0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().egg.DOFade(0f,0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().vanilla.DOFade(0f,0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().strawberry.DOFade(0f,0.2f);
        }
        
        private void DoFadeStrawPureeFinal()
        {
            Sequence seq = DOTween.Sequence();
            seq.Append(bowlToMachineBlend[0].GetComponent<BowlLargeItem>().strawPureeFinal.DOFade(1f, 0.2f));
            seq.AppendInterval(0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().flour.DOFade(0f,0.2f);
            bowlToMachineBlend[0].GetComponent<BowlLargeItem>().milk.DOFade(0f,0.2f);
        }
    
        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
    
        private void DoFadeInSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(1f, 0.5f);
        }
    }
}

