using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mods;
using UnityEngine;

namespace ToasterMod
{
    // Token: 0x02000005 RID: 5
    public class ToasterMod : UserMod
    {
        // Token: 0x06000005 RID: 5 RVA: 0x0000208E File Offset: 0x0000028E
        public override void OnLoad()
        {
            base.OnLoad();
            Debug.Log("Successfully Loaded [" + base.modID + "] at " + base.path);
        }

        public override void OnAllModsLoad(IReadOnlyList<UserMod> mods)
        {
            base.OnAllModsLoad(mods);
        }
    }
}  