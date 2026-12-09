using System;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;

public enum AttackType
{
    None,
    Base,
    Attack2,
    Attack3 // NOTE: During Attack3, type is Attack3. When Attack3 is over, Type set back to None
}
public enum CustomAnimationPhaseType
{
    None,
    StartingPhase,
    ActionPhase,
    LeavingPhase,
}
public enum DodgeState
{
    NotDodging,
    DodgingButNotInvincible,
    Invincible,
}


public class AttackSystem : MonoBehaviour
{
    private GameObject plrRef;
    public Animator animator; //assuming i need this to change anims
                       // CharacterSkinController does ```animator.SetTrigger(str trigger);```
    public AudioSource audioSource;
    public AudioClip punch_AudioClip;
    public AudioClip dodge_AudioClip;
    [SerializeField] public float pitchVariance = 0.1f;

    public MovementInput movementInputScript_Ref; // Note: only for plr, Null checks in code when needed
    public SetTimescaleHelper SetTimescaleHelperRef;
    public GameObject punchHitbox_R;
    public GameObject punchHitbox_L;
    public GameObject hurrKickHitbox;
    // ---- //
    public AttackTargetSystem attackTargetSystem_ScriptRef;
    [SerializeField] private ApplyRootTransformTowardPoint ApplyRootTransformTowardPoint_ScriptRef;
    public float NonTarg_AppliedRtMotionDist = 5f;
    public float Dodge_AppliedRtMotionDistance = 2f;

    public bool isThisCharCurrAttacking = false;

    public float tSinceLastPerfAttack = 0f; // will store to compare old and next Time.time
    public float tWindowToAllowNextAttack = 1f;
    //public bool onAttackCooldown = false;

    public AttackType lastAttackType = AttackType.None; // None, Base, 2nd, 3rd
    public CustomAnimationPhaseType lastAnimPhase = CustomAnimationPhaseType.None;
    public DodgeState dodgeState = DodgeState.NotDodging;
    public float tSinceLastDodge = 0f;

    private void ApplyRootTransOnCharToPoint_SendParamToReachTarget_Helper(Vector3 targPos)
    {
        float timeToApply = animator.GetCurrentAnimatorClipInfo(0)[0].clip.length / 2; // realistically the length of the attack anim ig if we can't/don't extend it
        float dist = (targPos - this.gameObject.transform.position).magnitude;
        float speed = dist / timeToApply;

        if (speed < 0.3f)
        {
            speed = 0.3f;
        }

        ApplyRootTransformTowardPoint_ScriptRef.ApplyRootTransOnCharToPoint(targPos, timeToApply, speed);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        SetTimescaleHelperRef = gameObject.GetComponent<SetTimescaleHelper>();

        if (this.gameObject.CompareTag("Player"))
        {
            attackTargetSystem_ScriptRef = this.gameObject.GetComponent<AttackTargetSystem>();

            if (attackTargetSystem_ScriptRef == null)
            {
                print("Error w/ initialization of refrence!");
            }
        }
        else
        {
            plrRef = GameObject.FindGameObjectWithTag("Player");
            if (plrRef == null)
            {
                print("Error w/ initialization of refrence!");
            }
        }
    }

    // Attack Animation Events: // For Animation Phase State
    public void AttackAnim_Starting()
    {
        lastAnimPhase = CustomAnimationPhaseType.StartingPhase;
        if (movementInputScript_Ref != null)
        {
            //if (this.gameObject.CompareTag("Player")) { print("check toggle movement FALSE"); }
            //movementInputScript_Ref.ToggleMovement(false);

            // get target
            if (attackTargetSystem_ScriptRef == null) // FOR ENEMY NOT PLAYER
            {
                // then move in general forward
                //Vector3 offset = this.gameObject.transform.forward * NonTarg_AppliedRtMotionDist;
                //Vector3 computedEndPt = this.gameObject.transform.position + (offset);
                ApplyRootTransOnCharToPoint_SendParamToReachTarget_Helper(plrRef.transform.position);
            }
            else
            {
                GameObject targ = attackTargetSystem_ScriptRef.GetClosestAliveTarget();
                if (targ == null)
                {
                    // then move in general forward
                    Vector3 offset = this.gameObject.transform.forward * NonTarg_AppliedRtMotionDist;
                    Vector3 computedEndPt = this.gameObject.transform.position + (offset);

                    ApplyRootTransformTowardPoint_ScriptRef.ApplyRootTransOnCharToPoint(computedEndPt, 0.6f, 5f);
                }
                else
                {
                    // then move toward target
                    ApplyRootTransOnCharToPoint_SendParamToReachTarget_Helper(targ.transform.position);
                }
            }
        }
    }
    public void AttackAnim_Action(string str)
    {
        lastAnimPhase = CustomAnimationPhaseType.ActionPhase;
        isThisCharCurrAttacking = true;


        //print(str);
        if (str == "" || str == null)
        {
            print("Action anim event fired but no str data was given!");
        }
        else if (str == "BothHands")
        {
            punchHitbox_L.SetActive(true);
            punchHitbox_R.SetActive(true);
        }
        else if (str == "LeftHand")
        {
            punchHitbox_L.SetActive(true);
        }
        else if (str == "RightHand")
        {
            punchHitbox_R.SetActive(true);
        }
        else if (str == "TornadoKick")
        {
            hurrKickHitbox.SetActive(true);
        }
        else
        {
            print("Action anim event fired but not in cases to catch. String typed wrong?");
        }
        // can attack / do dmg to another now
    }
    public void AttackAnim_Leaving()
    {
        lastAnimPhase = CustomAnimationPhaseType.LeavingPhase;
        //print(movementInputScript_Ref);
        
        isThisCharCurrAttacking = false;
        // ---- //
        punchHitbox_L.SetActive(false);
        punchHitbox_R.SetActive(false);
        hurrKickHitbox.SetActive(false);

        SetTimescaleHelperRef.SetTimescale(1);

        // ---- //
        //lastAttackType = AttackType.None; //? no cause logic on combo w/ timing
    }
    // 00000 //


    public void DoNormalAttack()
    {
        //print("Normal Attack!");
        lastAttackType = AttackType.Base;
        tSinceLastPerfAttack = Time.time;
        animator.SetTrigger("PlayAttackAnim");

        // play anim
        // play audio?
        // enable VFX

        // clean up
    }
    public void Do2ndAttack()
    {
        //print("2nd Attack!");
        lastAttackType = AttackType.Attack2;
        tSinceLastPerfAttack = Time.time;
        animator.SetTrigger("PlayAttackAnim2");
    }
    public void Do3rdAttack()
    {
        lastAttackType = AttackType.Attack3;
        //print("3rd Attack!");
        tSinceLastPerfAttack = Time.time;
        animator.SetTrigger("PlayAttackAnim3");
        // ---- //
    }
    private void ToggleAttackHitbox_R()
    {
        punchHitbox_R.SetActive(!punchHitbox_R.activeSelf);
    }
    private void ToggleAttackHitbox_L()
    {
        punchHitbox_L.SetActive(!punchHitbox_L.activeSelf);
    }




    // --------------- //
    private void Update()
    {
        if (dodgeState != DodgeState.NotDodging && ((Time.time - tSinceLastDodge) >= 3f))
        {
            // force fix it as a temp fix to the sometimes plr just breaks movement bc they're stuck in dodging
            dodgeState = DodgeState.NotDodging;
            //movementInputScript_Ref.ToggleMovement(true);
        }
    }
    public void DoDodgeAction()
    {
        //if (this.gameObject.CompareTag("Player")) { print("check toggle movement FALSE"); }
        //movementInputScript_Ref.ToggleMovement(false);
        tSinceLastDodge = Time.time;

        audioSource.pitch = UnityEngine.Random.Range(1f - pitchVariance, 1f + pitchVariance);
        audioSource.PlayOneShot(dodge_AudioClip);

        if (lastAnimPhase != CustomAnimationPhaseType.LeavingPhase) // if not already leaving/cleaned up, clean it up
        {
            AttackAnim_Leaving();
        }

        if (attackTargetSystem_ScriptRef == null) // FOR ENEMY NOT PLAYER
        {
            ApplyRootTransformTowardPoint_ScriptRef.ApplyRootTransOnCharToPoint(plrRef.transform.position, 0.8f, 5f);
        }
        else
        {
            Vector3 offset = this.gameObject.transform.forward * - 1 * Dodge_AppliedRtMotionDistance; // make negative
            Vector3 computedEndPt = this.gameObject.transform.position + (offset);
            ApplyRootTransformTowardPoint_ScriptRef.ApplyRootTransOnCharToPoint(computedEndPt, 0.8f, 5f);
        }
        
        dodgeState = DodgeState.DodgingButNotInvincible;
        animator.SetTrigger("PlayDodgeAnim");
    }

    public void DodgeAnim_StartInvincibility() // called in Dodge/Backflip Animation
    {
        dodgeState = DodgeState.Invincible;
    }

    public void DodgeAnim_Leaving() // called on end of Dodge/Backflip Animation
    {
        dodgeState = DodgeState.NotDodging;
        //movementInputScript_Ref.ToggleMovement(true);
    } 
}
