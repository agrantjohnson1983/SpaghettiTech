using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public enum eGigDept
{
    NONE,
    Rigging,
    Audio,
    Lighting,
    Video,
    Power,
}

public abstract class sDepartmentManager : MonoBehaviour
{
    public SO_EventsUI soUI;

    public SO_AudioEventChannel soAudio;

    [Header("Gig Task")]
    //[SerializeField] protected string taskID;

    [SerializeField] protected string departmentName;

    [Range(0f, 1f)]
    [SerializeField] protected float progress;

    [SerializeField]
    protected eGigDept deptID;

    List<GameObject> setupSpots;// = new List<GameObject>();

    public bool IsComplete => progress >= 1f;

    protected DepartmentStatus status = new DepartmentStatus();

    public DepartmentStatus Status => status;

    [Header("Department Data")]
    [SerializeField] public SO_DeptData deptData;

    // Set by a subclass singleton check when this instance is a duplicate that
    // is about to be destroyed - keeps it from registering with the gig manager
    protected bool isDuplicate = false;

    public eGigDept DeptID => deptID;

    // True if any objective has work to do - departments with nothing to do
    // (empty Lighting/Video/Power managers) are left out of overall progress
    public bool HasObjectives
    {
        get
        {
            foreach (KeyValuePair<string, ObjectiveStatus> kvp in status.objectives)
            {
                if (kvp.Value.totalItems > 0)
                    return true;
            }

            return false;
        }
    }

    // Departments now live in each gig scene (not on the persistent GameManager),
    // so they are rebuilt fresh every gig. Objectives are built in Awake so they
    // exist before any setup spot registers in its own Start.
    protected virtual void Awake()
    {
        InitializeDepartment();
    }

    public virtual void Start()
    {
        setupSpots = new List<GameObject>();

        if (isDuplicate)
            return;

        if (sGigManager.gigManagerGlobal != null)
            sGigManager.gigManagerGlobal.RegisterDepartment(this);
        else
            Debug.LogWarning(name + ": no gig manager found to register with");
    }

    public virtual void InitializeDepartment()
    {
        if (deptData == null)
        {
            Debug.LogError(
                $"{name}: No Department Data assigned.");

            return;
        }

        departmentName = deptData.departmentName;
        deptID = deptData.departmentID;

        status = new DepartmentStatus
        {
            departmentName = deptData.departmentName,
            objectives = new Dictionary<string, ObjectiveStatus>()
        };

        foreach (SO_ObjectiveData objectiveData in deptData.objectives)
        {
            ObjectiveStatus runtimeObjective = new ObjectiveStatus
            {
                objectiveID = objectiveData.objectiveID,
                name = objectiveData.objectiveName,
                totalItems = objectiveData.totalItems,
                completedItems = 0,
                weight = objectiveData.weight
            };

            status.objectives.Add(runtimeObjective.objectiveID ,runtimeObjective);
        }

        RefreshProgress();
    }

    public virtual void SetProgress(float value)
    {
        //Debug.Log("Set progress called");

        progress = Mathf.Clamp01(value);

        //UpdateGigManager();
    }

    protected virtual void UpdateGigManager()
    {
        //Debug.Log("Updating Gig manager");

        if (sGigManager.gigManagerGlobal == null)
            return;

        //sGigManager.gigManagerGlobal.SetTaskProgress(taskID.ToString(), progress);
    }

    public virtual void Complete()
    {
        SetProgress(1f);
    }

    public virtual void ResetDepartment()
    {
        progress = 0f;
    }

    public virtual float CalculateProgress()
    {
        return progress;
    }


    public void RefreshProgress()
    {
        //Debug.Log("Refresh Progress called");
        SetProgress(Status.Completion);
    }

    protected virtual void UpdateDepartmentUI()
    {
        if (soUI == null)
            return;

        //Debug.Log("Updating " + deptID + " department progress to: " + progress);

        switch (deptID)
        {
            case eGigDept.Rigging:
                soUI.TriggerProgRigging(progress);
                break;

            case eGigDept.Audio:
                soUI.TriggerProgAudio(progress);
                break;

            case eGigDept.Lighting:
                soUI.TriggerProgLighting(progress);
                break;

            case eGigDept.Video:
                soUI.TriggerProgVideo(progress);
                break;
        }
    }

    // Called by a setup spot when it registers - adds one to that objective's
    // total, so totals come from the level instead of being typed into the
    // SO_DeptData asset. The first spot to register replaces the asset's total;
    // objectives with no registering spots keep the asset's total.
    protected void RegisterObjectiveItem(string _key)
    {
        if (!status.objectives.TryGetValue(_key, out ObjectiveStatus _objective))
        {
            // Not in the SO_DeptData asset - add it at runtime so new objectives
            // need no asset edit. Add it to the asset if you want a nicer name.
            Debug.Log(departmentName + ": adding objective '" + _key + "' (not in its SO_DeptData)");

            _objective = new ObjectiveStatus
            {
                objectiveID = _key,
                name = _key,
                totalItems = 0,
                completedItems = 0,
                weight = 1f
            };

            status.objectives.Add(_key, _objective);
        }

        if (!_objective.countedFromScene)
        {
            _objective.countedFromScene = true;
            _objective.totalItems = 0;
        }

        _objective.totalItems++;

        RefreshProgress();

        UpdateDepartmentUI();
    }

    protected void ObjectiveItemComplete(string _key)
    {
        if (Status.objectives.TryGetValue(_key, out ObjectiveStatus _status))
        {
            //Debug.Log("Incrementing objective status for " + _status);
            _status.completedItems = Mathf.Min(_status.completedItems + 1, _status.totalItems);
        }

        else
        {
            Debug.LogWarning(_key + " is not a key value for " + departmentName);
        }

    }

    public virtual void AddObjectiveProgress(
    string objectiveID,
    int amount = 1)
    {
        ObjectiveStatus objective =
            GetObjective(objectiveID);

        if (objective == null)
        {
            Debug.LogWarning(
                $"{departmentName}: Could not find objective " +
                $"'{objectiveID}'.");

            return;
        }

        objective.completedItems = Mathf.Clamp(
            objective.completedItems + amount,
            0,
            objective.totalItems);

        RefreshProgress();

        UpdateDepartmentUI();
    }

    public ObjectiveStatus GetObjective(string objectiveID)
    {
        /*foreach (ObjectiveStatus objective in status.objectives)
        {
            if (objective.objectiveID == objectiveID)
                return objective;
        }*/

        foreach(KeyValuePair<string, ObjectiveStatus> kvp in status.objectives)
        {
            if (kvp.Value.objectiveID == objectiveID)
                return kvp.Value;
        }

        return null;
    }
}

[System.Serializable]
public class DepartmentStatus
{
    public string departmentName;

    public Dictionary<string, ObjectiveStatus> objectives = new();

    public float Completion
    {
        get
        {
            if (objectives.Count == 0)
                return 0f;

            float total = 0f;

            /*foreach (ObjectiveStatus objective in objectives)
            {
                total += objective.Completion;
            }*/

            foreach(KeyValuePair<string, ObjectiveStatus> kvp in objectives)
            {
                total += kvp.Value.Completion;
            }

            return total / objectives.Count;
        }
    }
}
[System.Serializable]
public class ObjectiveStatus
{
    public string objectiveID;

    public string name;

    public int completedItems;

    public int totalItems;

    public string statusText;

    public float weight = 1f;

    // True once a setup spot in the scene has registered for this objective
    public bool countedFromScene = false;

    public float Completion
    {
        get
        {
            if (totalItems <= 0)
                return 0f;

            return (float)completedItems / totalItems;
        }
    }

    public bool IsComplete => Completion >= 1f;
}