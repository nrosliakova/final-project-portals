using System;
using System.Collections.Generic;
using UnityEngine;

namespace LazerSystem
{
    public class LaserSensor : MonoBehaviour
    {
        public event Action<Laser> OnLaserAdded;
        public event Action<Laser> OnLaserRemoved;
        
        public event Action OnTriggered;
        public event Action OnUnTriggered;
        
        private bool isTriggered = false;

        public bool IsTriggered
        {
            get => isTriggered;
            set
            {
                if (value == isTriggered) return;
                if (value) OnTriggered?.Invoke();
                else OnUnTriggered?.Invoke();
                isTriggered = value;
            }
        }

        private List<Laser> strikingLasers;

        private void Awake()
        {
            strikingLasers = new List<Laser>();
        }

        private void Start()
        {
            IsTriggered = false;
        }

        public static void HandleLaser(Laser laser, LaserSensor prevSensor, LaserSensor currentSensor)
        {
            if (prevSensor == currentSensor) return;
            
            if (prevSensor != null)
                prevSensor.RemoveLaser(laser);
            
            if (currentSensor != null)
                currentSensor.AddLaser(laser);
        }

        private void AddLaser(Laser laser)
        {
            strikingLasers.Add(laser);
            OnLaserAdded?.Invoke(laser);
            if (strikingLasers.Count == 1)
                isTriggered = true; Debug.Log("Sensor triggered");
        }

        private void RemoveLaser(Laser laser)
        {
            strikingLasers.Remove(laser);
            OnLaserRemoved?.Invoke(laser);
            if (strikingLasers.Count == 0)
                isTriggered = false; Debug.Log("Sensor NOT triggered");
        }
    }
}