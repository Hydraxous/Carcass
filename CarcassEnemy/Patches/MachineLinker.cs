using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarcassEnemy.Patches
{
    //Because EnemyIdentifier component is... *uniquely engineered*, here we force a Machine component to become a relay for interface behavior.
    [HarmonyPatch(typeof(Machine))]
    public static class MachineLinker
    {
        private static HashSet<Machine> machineRelays = new HashSet<Machine>();
        private static Dictionary<Machine, IEnemy> links = new Dictionary<Machine, IEnemy>();

        public static void ClearCache()
        {
            machineRelays.Clear();
            links.Clear();
            eidLinks.Clear();
        }

        //We check if our interface is on the same object as Machine component.
        //Since Machine is the simplest enemy component, we just use it as a relay.
        //we can cache Machines's signature and then prevent it from actually running any code.
        [HarmonyPatch(nameof(Machine.Start)), HarmonyPrefix]
        private static bool Machine_Start(Machine __instance)
        {
            if (!__instance.TryGetComponent<IEnemy>(out IEnemy enemy))
                return true;

            if (!machineRelays.Contains(__instance))
            {
                machineRelays.Add(__instance);
                links.Add(__instance, enemy);
                if (__instance.TryGetComponent<EnemyIdentifier>(out EnemyIdentifier eid))
                    eidLinks.Add(__instance, eid);

                __instance.health = enemy.GetHealth();
                //__instance.enabled = false; Dunno what effect this will cause, it works fine without doing this so...
                return false;
            }

            return true;
        }

        private static bool IsCustom(Machine machine)
        {
            return machineRelays.Contains(machine);
        }

        [HarmonyPatch(nameof(Machine.Update)), HarmonyPrefix]
        private static bool Machine_Update(Machine __instance)
        {
            if (!IsCustom(__instance))
                return true;

            __instance.health = links[__instance].GetHealth();

            return false;
        }

        [HarmonyPatch(nameof(Machine.FixedUpdate)), HarmonyPrefix]
        private static bool Machine_FixedUpdate(Machine __instance)
        {
            return !IsCustom(__instance);
        }

        private static Dictionary<Machine, EnemyIdentifier> eidLinks = new Dictionary<Machine, EnemyIdentifier>();

        [HarmonyPatch(nameof(Machine.GetHurt)), HarmonyPrefix]
        private static bool Machine_GetHurt(Machine __instance, GameObject target, Vector3 force, float multiplier, float critMultiplier, GameObject sourceWeapon = null)
        {
            if (!IsCustom(__instance))
                return true;

            string hitter = null;
            if (eidLinks.ContainsKey(__instance))
                hitter = eidLinks[__instance].hitter;

            //Pass logic to linked IEnemy, and clean up the parameters
            links[__instance]?.GetHurt(new HurtEventData()
            {
                target = target,
                force = force,
                multiplier = multiplier,
                critMultiplier = critMultiplier,
                sourceWeapon = sourceWeapon,
                hitter = hitter
            });

            return false;
        }

        [HarmonyPatch(nameof(Machine.GoLimp), new Type[] { }), HarmonyPrefix]
        private static bool Machine_GoLimp(Machine __instance)
        {
            if (!IsCustom(__instance))
                return true;

            //Pass logic to linked IEnemy
            links[__instance]?.Instakill();

            return false;
        }

        [HarmonyPatch(nameof(Machine.GoLimp), typeof(bool)), HarmonyPrefix]
        private static bool Machine_GoLimp_bool(Machine __instance)
        {
            if (!IsCustom(__instance))
                return true;

            //Pass logic to linked IEnemy
            links[__instance]?.Instakill();

            return false;
        }

        [HarmonyPatch(nameof(Machine.KnockBack)), HarmonyPrefix]
        private static bool Machine_KnockBack(Machine __instance, Vector3 force)
        {
            if (!IsCustom(__instance))
                return true;

            //Pass logic to linked IEnemy
            links[__instance]?.Knockback(force);

            return false;
        }

        [HarmonyPatch(nameof(Machine.CanisterExplosion)), HarmonyPrefix]
        private static bool Machine_CanisterExplosion(Machine __instance)
        {
            return !IsCustom(__instance);
        }

        [HarmonyPatch(nameof(Machine.ReadyGib)), HarmonyPrefix]
        private static bool Machine_ReadyGib(Machine __instance)
        {
            return !IsCustom(__instance);
        }

        [HarmonyPatch(nameof(Machine.StartHealing)), HarmonyPrefix]
        private static bool Machine_StartHealing(Machine __instance)
        {
            return !IsCustom(__instance);
        }

        [HarmonyPatch(nameof(Machine.StopHealing)), HarmonyPrefix]
        private static bool Machine_StopHealing(Machine __instance)
        {
            return !IsCustom(__instance);
        }

        [HarmonyPatch(nameof(Machine.StopKnockBack)), HarmonyPrefix]
        private static bool Machine_StopKnockBack(Machine __instance)
        {
            return !IsCustom(__instance);
        }

        [HarmonyPatch(nameof(Machine.OnEnable)), HarmonyPrefix]
        private static bool Machine_OnEnable(Machine __instance)
        {
            return !IsCustom(__instance);
        }
    }
}
