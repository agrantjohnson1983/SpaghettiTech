using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sPowerManager : sDepartmentManager
{
    public static sPowerManager powerManagerGlobal;

    protected override void Awake()
    {
        if(powerManagerGlobal == null)
        {
            powerManagerGlobal = this;
        }

        else
        {
            isDuplicate = true;
            Destroy(this.gameObject);
            return;
        }

        base.Awake();
    }

    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
    }



}
