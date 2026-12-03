using System;
using System.Collections.Generic;
using Door_Button;
using UnityEngine;

namespace LazerSystem
{
    public class LaserSensor : BaseInput
    {
        private List<Laser> strikingLasers;

        protected override void Awake()
        {
            base.Awake();
            strikingLasers = new List<Laser>();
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
            if (strikingLasers.Count == 1)
                SetActive(true);
        }

        private void RemoveLaser(Laser laser)
        {
            strikingLasers.Remove(laser);
            if (strikingLasers.Count == 0)
                SetActive(false);
        }
    }
}