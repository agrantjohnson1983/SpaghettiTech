using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class uDeptStatus : MonoBehaviour
{
    public GameObject pObjectiveStatus;

    public Image overallStatusFill;
    public TMP_Text textDeptName, textOverallProgress;

    public Transform panelObjectives;

    public Image[] deptImages;

    public void SetObjectives(sDepartmentManager dm)
    {
        //Debug.Log("Setting objectives for " + dm);

        overallStatusFill.fillAmount = dm.Status.Completion;

        textDeptName.text = dm.Status.departmentName;

        // multiply before rounding - casting first only ever gave 0% or 100%
        textOverallProgress.text = Mathf.RoundToInt(dm.Status.Completion * 100f) + "%";

        foreach(KeyValuePair<string, ObjectiveStatus> kvp in dm.Status.objectives)
        {
            uObjectiveStatus oStatus;

            // spawns objective status panel
            oStatus = Instantiate(pObjectiveStatus, panelObjectives).GetComponent<uObjectiveStatus>();

            // sets objective status
            oStatus.SetObjective(kvp.Value);
        }

        for (int i = 0; i < deptImages.Length; i++)
        {
            deptImages[i].color = dm.deptData.deptMat.color;
        }
    }
}
