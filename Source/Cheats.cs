using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using GlobalEnums;
using UnityEngine;

namespace Assembly_CSharp.TasInfo.mm.Source {
    public static class Cheats {

        public static void OnPreRender(GameManager gameManager) {
            if (ConfigManager.InfiniteSilk
            && PlayerData.instance.silk < PlayerData.instance.silkMax
            && PlayerData.instance.health > 0
            && HeroController.instance != null
            && !HeroController.instance.cState.dead
            && GameManager.instance.IsGameplayScene()) {
                PlayerData.instance.silk = PlayerData.instance.silkMax;
                HeroController.instance.AddSilk(1, false);
            }

            if (Input.GetKeyDown(KeyCode.Alpha8)) {
                gameManager.hero_ctrl?.DamageSelf(1);
            }

            if (UnityEngine.Input.GetKeyDown(KeyCode.Alpha7)) {
                SpawnEnemy("", new Vector3(0f, -1f, 0f));
            }
        }

        /*
        public static void SpawnSkullBrute() {
            
            GameObject brute = UnityEngine.Object.Instantiate(skullBrutePrefab);
            //GameObject brute = skullBrute.InstantiateAsset();
            Vector3 offset = new Vector3(0, -1, 0);
            brute.transform.position = HeroController.instance.transform.position + offset;
            brute.SetActive(true);
        }
        */

        public static GameObject SpawnEnemy(string name, Vector3 offset) {
            GameObject original = FindEnemy(name);
            if (original == null) {
                return null;
            }

            Vector3 position = HeroController.instance.transform.position + offset;
            GameObject enemy = UnityEngine.Object.Instantiate(original, position, original.transform.rotation);
            enemy.SetActive(true);
            return enemy;
        }

        private static GameObject FindEnemy(string name) {
            foreach (GameObject obj in UnityEngine.Object.FindObjectsOfType<GameObject>()) {
                if (obj.name == name) {
                    return obj;
                }
                else {
                    Debug.Log($"Object Name: {obj.name}");
                }
            }
            return null;
        }
    }
}



/*
        AddEnemy("Cogwork Underfly", "understore_auto", ("Under_19", "Understore Automaton"),
            postSpawnAction: o =>
            {
                o.GetComponent<HealthManager>().hasSpecialDeath = false;
                o.LocateMyFSM("Control").fsm.globalTransitions = [];
            });
        AddEnemy("Skull Brute", "bone_goomba_large", ("Bone_09", "Bone Goomba Large"),
            postSpawnAction: o =>
            {
                o.GetComponent<HealthManager>().hasSpecialDeath = false;
                o.LocateMyFSM("Control").fsm.globalTransitions = [];
        });


    private static PlaceableObject AddEnemy(
        string name,
        string id,
        (string, string) path, 
        string description = null, 
        bool notSceneBundle = false,
        [CanBeNull] Action<GameObject> preloadAction = null,
        [CanBeNull] Action<GameObject> postSpawnAction = null)
    {
        return Categories.Enemies.Add(new PreloadObject(name, id,
                path,
                description,
                notSceneBundle: notSceneBundle,
                preloadAction: preloadAction,
                postSpawnAction: postSpawnAction)
            .WithReceiverGroup(ReceiverGroup.Enemies)
            .WithBroadcasterGroup(BroadcasterGroup.Enemies)
            .WithConfigGroup(ConfigGroup.Enemies)
            .WithOutputGroup(OutputGroup.Enemies));
    }
*/
