using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.Services
{
    public class SceneViewsService: MonoBehaviour
    {
        private MonoBehaviour[] _views;
        private void Awake()
        {
            _views = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);

            if (_views.Length == 0)
            {
                throw new Exception("No views found");
            }
        }

        public List<T> GetListeners<T>()
        {
            List<T> resultList = new List<T>();
            
            for (int i = 0; i < _views.Length; i++)
            {
                if (_views[i] is T result)
                {
                    resultList.Add(result);
                }
            }
            
            return resultList;
        }

        public T GetService<T>()
        {
            for (int i = 0; i < _views.Length; i++)
            {
                if (_views[i] is T result)
                {
                    return result;
                }
            }
            
            throw new Exception($"No service {typeof(T).Name} found");
        }
    }
}