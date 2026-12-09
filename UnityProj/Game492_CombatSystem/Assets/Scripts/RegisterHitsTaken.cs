using Unity.VisualScripting;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.Audio;

public class RegisterHitsTaken : MonoBehaviour
{
    public HealthSystem healthSystemRef;
    public AttackSystem attackSystemRef;
    public MovementInput MovementInputRef;
    public AudioSource audioSource;

    string currentTag = "";
    public string strToAllow = "";
    // --- //
    public GameObject hitVFX_Prefab_Ref;
    // ----- //


    private void Start()
    {
        currentTag = this.gameObject.tag;
        //print("TEST!");
    }

    private void DoGettingHurtStuff(Collider other)
    {
        if (healthSystemRef.GetHealth() > 0) // if alive check
        {
            if (attackSystemRef == null) { print("Error: no attackSystem script!");  return; }
            if (attackSystemRef.dodgeState == DodgeState.Invincible ) { 
                print("Returning early - dodged attack!");  
                return; 
            }
            else if (attackSystemRef.dodgeState == DodgeState.DodgingButNotInvincible) // below means character did NOT dodge the attack
            {
                attackSystemRef.DodgeAnim_Leaving(); // clean up dodge because getting hit overrides leaving animationEvents
            }

            if (attackSystemRef.lastAnimPhase != CustomAnimationPhaseType.LeavingPhase) // if not already leaving/cleaned up, clean it up
            {
                attackSystemRef.AttackAnim_Leaving();
            }
            if (MovementInputRef.needToStepAppliedRootMotion) // in the middle of applied root motion?, Force outta that
            {
                MovementInputRef.ForceResetAppliedRootMotionLogic();
            }

            Transform transform_PARENT = other.gameObject.transform;
            Transform transformToSet = other.gameObject.transform;
            GameObject hitVFX_Clone = Instantiate(hitVFX_Prefab_Ref, transform_PARENT.position, Quaternion.identity);
            attackSystemRef.audioSource.pitch = UnityEngine.Random.Range(1f - attackSystemRef.pitchVariance, 1f + attackSystemRef.pitchVariance);
            attackSystemRef.audioSource.PlayOneShot(attackSystemRef.punch_AudioClip);

            healthSystemRef.AddOrSubToHealth(-25); // need to change thing to be data-driven
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //print(other);
        //print("OnTriggerEntered: " + other.tag + "| Allowed: " + strToAllow);
        if (other.CompareTag(strToAllow) == true)
        {
            DoGettingHurtStuff(other);


            //AttackSystem ref1 = other.gameObject.GetComponent<AttackSystem>();
            //if (ref1 == null) { 
            //    print("error! can't find AttackSystem");
            //    return;
            //}

            //if (ref1.isThisCharCurrAttacking == true)
            //{
            //DoGettingHurtStuff();
            //}
        }
    }

}
