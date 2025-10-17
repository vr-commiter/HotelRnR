using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Burrito;
using HarmonyLib;
using MyTrueGear;
using System;
using System.Collections.Generic;
using UnityEngine;
using static ItemData;

namespace HotelRnR_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BasePlugin
{
    internal static new ManualLogSource Log;
    private static TrueGearMod _TrueGear;

    private static float leftSwordTime = 0;
    private static float rightSwordTime = 0;
    private static bool isRightHandSword = false;
    private static bool isMindylphen = false;
    private static float oilSprayTime = 0;
    private static int leftHandID = 0;
    private static int rightHandID = 0;
    private static bool isRightOilSpray = false;
    private static float leftWeaponTime = 0;
    private static float rightWeaponTime = 0;

    public override void Load()
    {
        // Plugin startup logic
        Log = base.Log;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Log.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }


    private static float leftPunchMeleeTime = 0;
    private static float rightPunchMeleeTime = 0;
    [HarmonyPostfix, HarmonyPatch(typeof(RNRHandCollisions), "OnCollisionEnter")]
    private static void RNRHandCollisions_OnCollisionEnter_Postfix(RNRHandCollisions __instance, Collision collision)
    {
        if (collision.impulse.magnitude <= 0f)
        {
            return;
        }
        if (collision.transform.name.Contains("Collider"))
        {
            return;
        }
        if (isMindylphen)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("RNRHandCollisionsOnCollisionEnter");
        if (__instance._hand.IsRight)
        {
            if (Time.time - rightPunchMeleeTime < 0.15f)
            {
                return;
            }
            rightPunchMeleeTime = Time.time;
            Log.LogInfo("RightPunchHit");
            _TrueGear.Play("RightPunchHit");
        }
        else
        {
            if (Time.time - leftPunchMeleeTime < 0.15f)
            {
                return;
            }
            leftPunchMeleeTime = Time.time;
            Log.LogInfo("LeftPunchHit");
            _TrueGear.Play("LeftPunchHit");
        }
    }


    [HarmonyPostfix, HarmonyPatch(typeof(RNRInteractable), "OnCollisionEnter")]
    private static void RNRInteractable_OnCollisionEnter_Postfix(RNRInteractable __instance, Collision collision)
    {
        if (collision.impulse.magnitude <= 0f)
        {
            return;
        }
        if (collision.transform.name.Contains("Collider"))
        {
            return;
        }
        if (isMindylphen)
        {
            return;
        }
        if (leftHandID != __instance.gameObject.GetComponent<BURInteractable>().GetInstanceID() && rightHandID != __instance.gameObject.GetComponent<BURInteractable>().GetInstanceID())
            return;
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("RNRInteractableOnCollisionEnter");
        if (leftHandID == __instance.gameObject.GetComponent<BURInteractable>().GetInstanceID())
        {
            if (Time.time - leftWeaponTime < 0.15f)
            {
                return;
            }
            leftWeaponTime = Time.time;
            Log.LogInfo("LeftHandMeleeHit");
            _TrueGear.Play("LeftHandMeleeHit");
        }
        if (rightHandID == __instance.gameObject.GetComponent<BURInteractable>().GetInstanceID())
        {
            if (Time.time - rightWeaponTime < 0.15f)
            {
                return;
            }
            rightWeaponTime = Time.time;
            Log.LogInfo("RightHandMeleeHit");
            _TrueGear.Play("RightHandMeleeHit");
        }
    }


    [HarmonyPostfix, HarmonyPatch(typeof(BURHand), "BeginInteraction")]
    private static void BURHand_BeginInteraction_Postfix(BURHand __instance, BURInteractable interactable)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("BeginInteraction");
        if (__instance.IsLeft)
        {
            leftHandID = interactable.GetInstanceID();
            Log.LogInfo("LeftHandGrabItem");
            _TrueGear.Play("LeftHandGrabItem");
        }
        else
        {
            rightHandID = interactable.GetInstanceID();
            Log.LogInfo("RightHandGrabItem");
            _TrueGear.Play("RightHandGrabItem");
        }
        if (interactable.name.Contains("Oil Spray"))
        {
            if (__instance.IsRight)
            {
                isRightOilSpray = true;
            }
            else
            {
                isRightOilSpray = false;
            }
        }
    }

    private static bool isRightHandDrop = false;

    [HarmonyPostfix, HarmonyPatch(typeof(BURHand), "EndInteraction")]
    private static void BURHand_EndInteraction_Postfix(BURHand __instance, BURInteractable item)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("EndInteraction");
        if (__instance.IsLeft)
        {
            Log.LogInfo("LeftHandDropItem");
            leftHandID = 0;
            isRightHandDrop = false;
        }
        else
        {
            Log.LogInfo("RightHandDropItem");
            rightHandID = 0;
            isRightHandDrop = true;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(RNRPlayer), "Death")]
    private static void RNRPlayer_Death_Postfix(RNRPlayer __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("Death");
        _TrueGear.Play("PlayerDeath");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Gun), "AddRecoil")]
    private static void Gun_AddRecoil_Postfix(Gun __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            if (__instance.IsShotgun)
            {
                Log.LogInfo("LeftHandShotgunShoot");
                _TrueGear.Play("LeftHandShotgunShoot");
            }
            else if (__instance.name.Contains("Tac 10"))
            {
                Log.LogInfo("LeftHandSMGShoot");
                _TrueGear.Play("LeftHandSMGShoot");
            }
            else
            {
                Log.LogInfo("LeftHandPistolShoot");
                _TrueGear.Play("LeftHandPistolShoot");
            }
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            if (__instance.IsShotgun)
            {
                Log.LogInfo("RightHandShotgunShoot");
                _TrueGear.Play("RightHandShotgunShoot");
            }
            else if (__instance.name.Contains("Tac 10"))
            {
                Log.LogInfo("RightHandSMGShoot");
                _TrueGear.Play("RightHandSMGShoot");
            }
            else
            {
                Log.LogInfo("RightHandPistolShoot");
                _TrueGear.Play("RightHandPistolShoot");
            }
        }
    }

    private static KeyValuePair<int, int> cannonAmmo = new KeyValuePair<int, int>(0,0);

    [HarmonyPostfix, HarmonyPatch(typeof(TShirtCannon), "Shoot")]
    private static void TShirtCannon_Shoot_Postfix(TShirtCannon __instance, bool addforce)
    {
        if (__instance.GetInstanceID() == cannonAmmo.Key && __instance._shotsCounter == cannonAmmo.Value)
        {
            return;
        }
        cannonAmmo = new KeyValuePair<int, int>(__instance.GetInstanceID(), __instance._shotsCounter);
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("LeftHandTShirtCannonShoot");
            _TrueGear.Play("LeftHandTShirtCannonShoot");
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("RightHandTShirtCannonShoot");
            _TrueGear.Play("RightHandTShirtCannonShoot");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Lighter), "Use")]
    private static void Lighter_Use_Postfix(Lighter __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("LeftHandLighterToggle");
            _TrueGear.Play("LeftHandLighterToggle");
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("RightHandLighterToggle");
            _TrueGear.Play("RightHandLighterToggle");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MagicWand), "FindRayIntersection")]
    private static void MagicWand_FindRayIntersection_Postfix(MagicWand __instance)
    {
        if(leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("LeftHandMagicWandShoot");
            _TrueGear.Play("LeftHandMagicWandShoot");
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("RightHandMagicWandShoot");
            _TrueGear.Play("RightHandMagicWandShoot");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Detonator), "Detonate")]
    private static void Detonator_Detonate_Postfix(Detonator __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("LeftHandDetonatorDetonate");
            _TrueGear.Play("LeftHandDetonatorDetonate");
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("RightHandDetonatorDetonate");
            _TrueGear.Play("RightHandDetonatorDetonate");
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CattleProd), "Shoot")]
    private static void CattleProd_Shoot_Postfix(CattleProd __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StartLeftHandCattleProdShoot");
            _TrueGear.StartLeftElectricityShoot();
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StartRightHandCattleProdShoot");
            _TrueGear.StartRightElectricityShoot();
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CattleProd), "UseButtonUp")]
    private static void CattleProd_UseButtonUp_Postfix(CattleProd __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StopLeftHandCattleProdShoot");
            _TrueGear.StopLeftElectricityShoot();
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StopRightHandCattleProdShoot");
            _TrueGear.StopRightElectricityShoot();
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(CattleProd), "EndInteraction")]
    private static void CattleProd_EndInteraction_Postfix(CattleProd __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StopLeftHandCattleProdShoot");
            _TrueGear.StopLeftElectricityShoot();
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StopRightHandCattleProdShoot");
            _TrueGear.StopRightElectricityShoot();
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(BulletMace), "FireBulletMace")]
    private static void BulletMace_FireBulletMace_Prefix(BulletMace __instance)
    {
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("LeftHandBulletMaceShoot");
            _TrueGear.Play("LeftHandBulletMaceShoot");
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("RightHandBulletMaceShoot");
            _TrueGear.Play("RightHandBulletMaceShoot");
        }
    }


    [HarmonyPostfix, HarmonyPatch(typeof(OilCanFlameThrower), "Update")]
    private static void OilCanFlameThrower_Update_Postfix(OilCanFlameThrower __instance)
    {
        if (__instance.onFire)
        {
            if (Time.time - oilSprayTime < 0.1f)
            {
                return;
            }
            oilSprayTime = Time.time;
            if (isRightOilSpray)
            {
                Log.LogInfo("---------------------------------------------");
                Log.LogInfo("RightOilCanShoot");
                _TrueGear.Play("RightOilCanShoot");
            }
            else
            {
                Log.LogInfo("---------------------------------------------");
                Log.LogInfo("LeftOilCanShoot");
                _TrueGear.Play("LeftOilCanShoot");
            }
        }
    }




    [HarmonyPostfix, HarmonyPatch(typeof(Drug), "Stop")]
    private static void Drug_Stop_Postfix(Drug __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("DrugStop");
        if (__instance.transform.name.Contains("Mindylphen"))
        {
            isMindylphen = false;
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(Drug), "Run")]
    private static void Drug_Run_Postfix(Drug __instance)
    {
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("DrugRun");
        if (__instance.transform.name.Contains("Mindylphen"))
        {
            isMindylphen = true;
        }
        else if(__instance.transform.name.Contains("Sword"))
        {
            isRightHandSword = isRightHandDrop;
        }
        _TrueGear.Play("DrugRun");
    }


    [HarmonyPostfix, HarmonyPatch(typeof(Sword), "OnTriggerEnter")]
    private static void Sword_OnTriggerEnter_Postfix(Sword __instance, Collider other)
    {
        if (other.transform.name.Contains("Collider"))
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("SwordOnTriggerEnter");
        if (isRightHandSword)
        {
            if (Time.time - rightSwordTime < 0.08f)
            {
                return;
            }
            rightSwordTime = Time.time;
            Log.LogInfo("RightHandSwordHit");
            _TrueGear.Play("RightHandSwordHit");
        }
        else
        {
            if (Time.time - leftSwordTime < 0.08f)
            {
                return;
            }
            leftSwordTime = Time.time;
            Log.LogInfo("LeftHandSwordHit");
            _TrueGear.Play("LeftHandSwordHit");
        }
    }


    [HarmonyPostfix, HarmonyPatch(typeof(Scanner), "SetScan")]
    private static void Scanner_SetScan_Postfix(Scanner __instance, bool scanning)
    {
        if (!scanning)
        {
            return;
        }
        if (leftHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StartLeftHandScannerScan");
            _TrueGear.Play("LeftScannerScan");
        }
        if (rightHandID == __instance.GetInstanceID())
        {
            Log.LogInfo("---------------------------------------------");
            Log.LogInfo("StartRightHandScannerScan");
            _TrueGear.Play("RightScannerScan");
        }
    }


    [HarmonyPostfix, HarmonyPatch(typeof(BURHand), "TriggerHapticPulse")]
    private static void BURHand_TriggerHapticPulse_Postfix(BURHand __instance, float durationMicroSec, float amplitude, BURButtons button)
    {
        if ((durationMicroSec == 0.6f && amplitude == 0.6f) || (durationMicroSec == 0.9f && amplitude == 0.8f) && button == BURButtons.Grip)
        {
            return;
        }
        Log.LogInfo("---------------------------------------------");
        Log.LogInfo("TriggerHapticPulse");
        if (__instance.IsRight)
        {
            Log.LogInfo("RightHandHaptic");
            _TrueGear.Play("RightHandHaptic");
        }
        else
        {
            Log.LogInfo("LeftHandHaptic");
            _TrueGear.Play("LeftHandHaptic");
        }
    }

}
