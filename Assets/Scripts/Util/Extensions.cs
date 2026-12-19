using System;
using System.Collections.Generic;
using System.Reflection;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AI;
using UnityEngine.ResourceManagement.AsyncOperations;
using Object = UnityEngine.Object;

#if UNITY_EDITOR
using UnityEditor;
#endif

public static class Extensions
{
    public static List<KeyValuePair<int, List<T>>> PrepareServices<T>(this Dictionary<Type, object> applicationServices, string methodName)
    {
        var servicesDict = new Dictionary<int, List<T>>();

        foreach (var (_, service) in applicationServices)
        {
            if (service is not T typedInterface)
                continue;

            var type = typedInterface.GetType();
            var method = type.GetMethod(methodName);
            var attribute = method?.GetCustomAttribute<CallbackOrderAttribute>();
            
            var priority = attribute?.CallbackOrder ?? 1;

            if (servicesDict.ContainsKey(priority))
            {
                servicesDict[priority].Add(typedInterface);
            }
            else
            {
                servicesDict.Add(priority, new List<T>() { typedInterface });
            }
        }

        var services = new List<KeyValuePair<int, List<T>>>(servicesDict);

        services.Sort((pair1, pair2) => pair1.Key.CompareTo(pair2.Key));
        
        return services;
    }
    
    public static Dictionary<string, T> ToAssetReferenceDictionary<T, T2>(this Dictionary<T, T2> list) where T : AssetReference
    {
        var dictionary = new Dictionary<string, T>();

        foreach (var (item, rarity) in list)
        {
            dictionary.Add(item.AssetGUID, item);
        }
        
        return dictionary;
    }

    public static Dictionary<string, T> ToAssetReferenceDictionary<T>(this List<T> list) where T : AssetReference
    {
        var dictionary = new Dictionary<string, T>();

        foreach (var item in list)
        {
            dictionary.Add(item.AssetGUID, item);
        }
        
        return dictionary;
    }

    public static async UniTask<TObject> LoadAssetAsyncIfValid<TObject>(this AssetReferenceT<TObject> assetReference) where TObject : Object
    {
        AsyncOperationHandle op = assetReference.OperationHandle;
        TObject result;

        if (assetReference.IsValid() && op.IsValid())
        {
            // Increase the usage counter & Convert.
            Addressables.ResourceManager.Acquire(op);
            result = await op.Convert<TObject>();
        }
        else
        {
            result = await assetReference.LoadAssetAsync<TObject>();
        }

        return result;
    }
    
    public static Dictionary<string, T> ToIdentifiableDictionary<T>(this List<T> list) where T : IIdentifiable
    {
        var dictionary = new Dictionary<string, T>();

        foreach (var item in list)
        {
            dictionary.Add(item.Id, item);
        }
        
        return dictionary;
    }
    
#if UNITY_EDITOR
    public static List<T> FindAllScriptableObjectsOfType<T>(string folder = "Assets")
        where T : ScriptableObject
    {
        var list = new List<T>();

        foreach (var file in AssetDatabase.FindAssets($"t:{typeof(T)}", new[] {folder}))
        {
            list.Add(AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(file)));
        }
        
        return list;
    }

    public static Dictionary<T, int> LoadAllAdressablesOfTypeDict<T, T1>(string folder = "Assets") 
        where T : AssetReferenceT<T1>
        where T1 : ScriptableObject
    {
        var dict = new Dictionary<T, int>();

        foreach (var file in AssetDatabase.FindAssets($"t:{typeof(T1)}", new[] {folder}))
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(file);
            var assetGUID = AssetDatabase.AssetPathToGUID(assetPath);
            
            dict.Add((T) Activator.CreateInstance(typeof(T), assetGUID), 0);
        }
        
        return dict;
    }

    public static List<T> LoadAllAdressablesOfType<T, T1>(string folder = "Assets") 
        where T : AssetReferenceT<T1>
        where T1 : ScriptableObject
    {
        var list = new List<T>();

        foreach (var file in AssetDatabase.FindAssets($"t:{typeof(T1)}", new[] {folder}))
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(file);
            var assetGUID = AssetDatabase.AssetPathToGUID(assetPath);
            
            list.Add((T) Activator.CreateInstance(typeof(T), assetGUID));
        }
        
        return list;
    }

    public static Dictionary<T, Rarity> LoadAllPrizeAdressablesOfTypeToDict<T, T1, T2>(string folder = "Assets") 
        where T : BasePrizeDataAssetReference<T1, T2>
        where T1 : PrizeData<T2>
        where T2 : IPrize
    {
        var dict = new Dictionary<T, Rarity>();

        foreach (var file in AssetDatabase.FindAssets($"t:{typeof(T1)}", new[] {folder}))
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(file);
            var assetGUID = AssetDatabase.AssetPathToGUID(assetPath);
            var assetId = AssetDatabase.LoadAssetAtPath<T1>(assetPath).Id;
            
            dict.Add((T) Activator.CreateInstance(typeof(T), assetGUID, assetId), Rarity.Deactivated);
        }
        
        return dict;
    }

    public static List<T> LoadAllPrizeAdressablesOfType<T, T1, T2>(string folder = "Assets") 
        where T : BasePrizeDataAssetReference<T1, T2>
        where T1 : PrizeData<T2>
        where T2 : IPrize
    {
        var list = new List<T>();

        foreach (var file in AssetDatabase.FindAssets($"t:{typeof(T1)}", new[] {folder}))
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(file);
            var assetGUID = AssetDatabase.AssetPathToGUID(assetPath);
            var assetId = AssetDatabase.LoadAssetAtPath<T1>(assetPath).Id;
            
            list.Add((T) Activator.CreateInstance(typeof(T), assetGUID, assetId));
        }
        
        return list;
    }
#endif
}