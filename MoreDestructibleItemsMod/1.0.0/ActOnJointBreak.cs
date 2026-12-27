using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Mod
{
    public class ActOnJointBreak : MonoBehaviour
    {
        private void Update()
        {
            if (!broken && !joint)
            {
                broken = true;
                OnBreak?.Invoke();
            }
        }
        private void OnJointBreak2D(Joint2D ajoint)
        {
            if (ajoint == joint)
            {
                OnBreak?.Invoke();
                broken = true;
            }
        }

        private bool broken;
        public Joint2D joint;
        public UnityEvent OnBreak = new UnityEvent();
    }
}
// Originally uploaded by 'Int, Um Idk'. Do not reupload without their explicit permission.
