using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Common.Data;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;

public class DataManager : Singleton<DataManager>
{
    public string DataPath;
    public Dictionary<int, MapDefine> Maps = null;
    public Dictionary<int, CharacterDefine> Characters = null;
    public Dictionary<int, TeleporterDefine> Teleporters = null;
    public Dictionary<int, NPCDefine> NPCs = null;
    public Dictionary<int, ItemDefine> Items = null;
    public Dictionary<int, ShopDefine> Shops = null;
    public Dictionary<int, Dictionary<int, ShopItemDefine>> ShopItems = null;
    public Dictionary<int, EquipDefine> Equips = null;
    public Dictionary<int, QuestDefine> Quests = null;
    public Dictionary<int, Dictionary<int, SpawnPointDefine>> SpawnPoints = null;
    public Dictionary<int, RideDefine> Rides = null; 

    public DataManager()
    {
        this.DataPath = "Data/";
        Debug.LogFormat("DataManager > DataManager()");
    }

    private T LoadJson<T>(string fileName)
    {
        string path = Path.Combine(this.DataPath, fileName);
        try
        {
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (Exception e)
        {
            throw new Exception($"加载配置表失败：{fileName},{path}", e);
        }
    }

    private Action[] LoadTasks()
    {
        return new Action[]
        {
            () => this.Maps = LoadJson<Dictionary<int, MapDefine>>("MapDefine.txt"),
            () => this.Characters = LoadJson<Dictionary<int, CharacterDefine>>("CharacterDefine.txt"),
            () => this.Teleporters = LoadJson<Dictionary<int, TeleporterDefine>>("TeleporterDefine.txt"),
            () => this.NPCs = LoadJson<Dictionary<int, NPCDefine>>("NpcDefine.txt"),
            () => this.SpawnPoints = LoadJson<Dictionary<int, Dictionary<int, SpawnPointDefine>>>("SpawnPointDefine.txt"),
            () => this.Items = LoadJson<Dictionary<int, ItemDefine>>("ItemDefine.txt"),
            () => this.Shops = LoadJson<Dictionary<int, ShopDefine>>("ShopDefine.txt"),
            () => this.ShopItems = LoadJson<Dictionary<int, Dictionary<int, ShopItemDefine>>>("ShopItemDefine.txt"),
            () => this.Equips = LoadJson<Dictionary<int, EquipDefine>>("EquipDefine.txt"),
            () => this.Quests = LoadJson<Dictionary<int, QuestDefine>>("QuestDefine.txt"),
            () => this.Rides = LoadJson<Dictionary<int, RideDefine>>("RideDefine.txt"),
        };
    }

    public void Load()
    {
        foreach (var load in this.LoadTasks())
        {
            load();
        }
    }


    public IEnumerator LoadData(Action<float> onProgress = null)
    {
        Action[] tasks = this.LoadTasks();
        int count = tasks.Length;
        for(int i = 0; i < count; i++)
        {
            tasks[i]();
            if(onProgress != null)
            {
                onProgress((i + 1) / (float)count);
            }
            yield return null;
        }
    }

#if UNITY_EDITOR
    public void SaveTeleporters()
    {
        string json = JsonConvert.SerializeObject(this.Teleporters, Formatting.Indented);
        File.WriteAllText(this.DataPath + "TeleporterDefine.txt", json);
    }

    public void SaveSpawnPoints()
    {
        string json = JsonConvert.SerializeObject(this.SpawnPoints, Formatting.Indented);
        File.WriteAllText(this.DataPath + "SpawnPointDefine.txt", json);
    }

#endif
}
