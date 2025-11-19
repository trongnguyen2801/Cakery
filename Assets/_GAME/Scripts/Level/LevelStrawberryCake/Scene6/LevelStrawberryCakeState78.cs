using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace _GAME.Scripts.Level.LevelStrawberryCake
{
    public class LevelStrawberryCakeState78 : LevelStateCtrl
    {
        public static global::_GAME.Scripts.Level.LevelStrawberryCake.LevelStrawberryCakeState78 Instance;
        [SerializeField] protected List<GameObject> listObAppear1, listObAppear2;
        [SerializeField] protected List<ArrangeOb>  butter1ToBowl;
        [SerializeField] protected List<ArrangeOb>  cheseToBowl;
        [SerializeField] protected List<ArrangeOb>  lidVanillaToBowl;
        [SerializeField] protected List<ArrangeOb>  vanillaToBowl;
        [SerializeField] protected List<ArrangeOb>  lidSaltToBowl;
        [SerializeField] protected List<ArrangeOb>  saltToBowl;
        [SerializeField] protected List<ArrangeOb>  blendToBowl;
        [SerializeField] protected List<ArrangeOb>  lidSugarToBowl;
        [SerializeField] protected List<ArrangeOb>  sugarToBowl;
        [SerializeField] protected List<ArrangeOb>  spoonToBowl;
        [SerializeField] protected List<ArrangeOb>  strawSpoonToBowl;
        [SerializeField] protected List<ArrangeOb>  milkToBowl;
        [SerializeField] protected List<ArrangeOb>  blend2ToBowl;

        [SerializeField] protected BowlLargeScene6 _bowlLargeScene6;
        
        [SerializeField] private List<Transform> iconFinishStepPositions;
        private bool hasTransitioned = false;
        
        public override void Init(BaseLevelCtrl baseLevelCtrl)
        {
            base.Init(baseLevelCtrl);
        }

        protected override void InitDicStepAction()
        {
            _stepActions = new Dictionary<StepType, MainStep.StepAction>()
            {
                { StepType.Arrange, ArrangeStep },
                { StepType.Clean,  CleanStep},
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
                        _curLiAs = butter1ToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 1:
                        _curLiAs = cheseToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 2:
                        _curLiAs = lidVanillaToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 3:
                        _curLiAs = vanillaToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 4:
                        _curLiAs = lidSaltToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 5:
                        _curLiAs = saltToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 6:
                        _curLiAs = blendToBowl.ToList();
                        blendToBowl[0].GetComponent<BlenderEggItem>().whiskerInBlender.SetActive(true);
                        blendToBowl[0].GetComponent<BlenderEggItem>().whiskerOutBlender.SetActive(false);
                        HandleListArrange(_curLiAs);
                        break;
                    case 7:
                        _curLiAs = lidSugarToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 8:
                        _curLiAs = sugarToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 9:
                        _curLiAs = spoonToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 10:
                        _curLiAs = strawSpoonToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 11:
                        _curLiAs = milkToBowl.ToList();
                        HandleListArrange(_curLiAs);
                        break;
                    case 12:
                        blend2ToBowl[0].gameObject.SetActive(true);
                        blendToBowl[0].gameObject.SetActive(false);
                        _curLiAs = blend2ToBowl.ToList();
                        blend2ToBowl[0].GetComponent<BlenderEggItem>().whiskerInBlender.SetActive(true);
                        blend2ToBowl[0].GetComponent<BlenderEggItem>().whiskerOutBlender.SetActive(false);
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
                    if (curStepIndex == 3)
                    {
                        ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                        {
                            VanillaItem item = ob.GetComponent<VanillaItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.AppendInterval(.35f);
                            scoopSequence.AppendCallback(()=>
                            {
                                item.fall.DOFade(1, 0.3f);
                            });
                            scoopSequence.AppendInterval(.5f);
                            scoopSequence.AppendCallback(()=>
                            {
                               _bowlLargeScene6.vanillaRenderer.DOFade(1f,0.5f);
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
                    if (curStepIndex == 5)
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
                                _bowlLargeScene6.saltRenderer.DOFade(1f,0.2f);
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

                    if (curStepIndex == 6)
                    {
                        ob?.MoveInMultiplePlaces(false,0.2f, () =>
                        {
                            BlenderEggItem item = ob.GetComponent<BlenderEggItem>();
                            Sequence Sequence = DOTween.Sequence();
                            // Sequence.Append(
                            //     item.transform.DORotate(new Vector3(0,0,45), 0.35f)
                            //         .SetEase(Ease.OutQuad)
                            // );
                            Sequence.AppendInterval(1f);
                            Sequence.AppendCallback(() =>
                            {
                                item.whiskerRenderer.sprite = item.whiskerOperationOn;
                            });
                            Sequence.AppendInterval(.75f);
                            Sequence.AppendCallback(() =>
                            {
                                _bowlLargeScene6.mixRenderer.DOFade(1f, 0.5f);
                            });
                            Sequence.AppendInterval(.75f);
                            Sequence.AppendCallback(() =>
                            {
                                item.whiskerRenderer.sprite = item.whiskerOperationOff;
                            });
                            Sequence.AppendInterval(.5f);
                            Sequence.OnComplete(()=>
                            {
                                if (ob != null) ob.MoveBackDisabled();
                                curBaseOb = null;
                                isFinishStep = true;
                                item.whiskerInBlender.SetActive(false);
                                item.whiskerOutBlender.SetActive(true);
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    else if (curStepIndex == 8)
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
                                _bowlLargeScene6.sugarRenderer.DOFade(1f,0.2f);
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
                    else if (curStepIndex == 10)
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
                                _bowlLargeScene6.strawberryRenderer.DOFade(1f,0.2f);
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
                                // if (ob != null) ob.MoveBackDisabled();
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
                            MilkItem item = ob.GetComponent<MilkItem>();
                            Sequence scoopSequence = DOTween.Sequence();
                            scoopSequence.AppendCallback(()=>
                            {
                                item.milkSprite.DOFade(1, 0.3f);
                            });
                            scoopSequence.AppendInterval(1f);
                            scoopSequence.AppendCallback(()=>
                            {
                                item.milkSprite.DOFade(0, 0.3f);
                                _bowlLargeScene6.milkRenderer.DOFade(1f,0.2f);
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
                                curBaseOb = null;
                                isFinishStep = true;
                                SetPercentStep(1f);
                                CheckWinOrNextState();
                            });
                        });
                        return;
                    }
                    
                    if (curStepIndex == 12)
                    {
                        ob?.MoveInMultiplePlaces(false,0.2f, () =>
                        {
                            BlenderEggItem item = ob.GetComponent<BlenderEggItem>();
                            Sequence Sequence = DOTween.Sequence();
                            Sequence.AppendInterval(1f);
                            Sequence.AppendCallback(() =>
                            {
                                item.whiskerRenderer.sprite = item.whiskerOperationOn;
                            });
                            Sequence.AppendInterval(.75f);
                            Sequence.AppendCallback(() =>
                            {
                                _bowlLargeScene6.mix2Renderer.DOFade(1f, 0.5f);
                            });
                            Sequence.AppendInterval(.75f);
                            Sequence.AppendCallback(() =>
                            {
                                item.whiskerRenderer.sprite = item.whiskerOperationOff;
                            });
                            Sequence.AppendInterval(.5f);
                            Sequence.OnComplete(()=>
                            {
                                if (ob != null) ob.MoveBackDisabled();
                                curBaseOb = null;
                                isFinishStep = true;
                                item.whiskerInBlender.SetActive(false);
                                item.whiskerOutBlender.SetActive(true);
                                SetPercentStep(1f);
                                if (curStepIndex == 12 && !hasTransitioned)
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
                    ob?.MoveInMultiplePlaces(false, 0.2f, () =>
                    {
                        curBaseOb = null;
                    });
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

        private void DoFadeOutSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(0f, 0.5f);
        }
    
        private void DoFadeInSprite(SpriteRenderer spriteRenderer)
        {
            spriteRenderer.DOFade(1f, 0.5f);
        }
        
        
    public SpriteRenderer shadowDell1, shadowDell2;

    private void CleanStep(ref Action onEnter, ref Action onExecute, ref Action onExit)
    {
        BaseStep curStep = steps[curStepIndex];
        onEnter = () =>
        {
            isChooseToolLv = true;
            Debug.Log("0000CleanStep");
            spriteMask.gameObject.SetActive(true);
            canCheckPercent = true;
            isUseSpriteMaskInStep = true;
            curStep = steps[curStepIndex];
            spriteMask.SetUpdateTexture(true);
            curStepToolOb = curStep.stepTool;

            ChangeMasksOb(curStep, () => { CallBackStep(true); });
            curPercentWinStep = curStep.percentStepWin;

            switch (curStepIndex)
            {
            }
        };
        onExecute = () =>
        {
            if (isFinishStep) return;

            if (Input.GetMouseButtonUp(0))
            {
                if (isWinStep)
                {
                    isFinishStep = true;
                    curStepToolOb?.MoveBack();
                    CheckWinOrNextState();
                }
            }
            if (Input.GetMouseButton(0))
            {
                if (!isWinStep)
                {
                    SetPercentStep(spriteMask.percentDelete / curPercentWinStep);
                    if (spriteMask.percentDelete > curPercentWinStep)
                    {
                        GameManager.Instance.uiManager.GetScreen<GamePlayScreen>().ActiveIconCorrect();
                        isWinStep = true;
                    }
                }
            }

        };
        onExit = () =>
        {
            if (curMaskOb != null)
            {
                if (curMaskOb.isModeCleanOut)
                {
                        curMaskOb.disPlaySprRend.maskInteraction = SpriteMaskInteraction.None;
                }
                else
                    curMaskOb?.gameObject?.SetActive(false);
            }
            curMaskObIndex++;
            curStepToolOb = null;
        };
    }
    }
}

