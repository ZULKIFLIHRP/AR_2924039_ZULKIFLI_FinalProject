using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARTrackedImageHandler : MonoBehaviour
{
    [Header("Komponen Tracking")]
    public ARTrackedImageManager trackedImageManager;
    public GameObject motherboardPrefab;

    [Header("Controller Interaksi")]
    public ARObjectController objectController;

    private readonly Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    void OnDisable()
    {
        if (trackedImageManager != null)
            trackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            UpdateTrackedObject(trackedImage);
        }

        foreach (var trackedImage in eventArgs.updated)
        {
            UpdateTrackedObject(trackedImage);
        }

        foreach (var kvp in eventArgs.removed)
        {
            string imgName = kvp.Value.referenceImage.name;
            if (spawnedObjects.TryGetValue(imgName, out GameObject obj) && obj != null)
            {
                obj.SetActive(false);
            }
        }
    }

    private void UpdateTrackedObject(ARTrackedImage trackedImage)
    {
        string imgName = trackedImage.referenceImage.name;

        if (!spawnedObjects.TryGetValue(imgName, out GameObject obj) || obj == null)
        {
            obj = Instantiate(motherboardPrefab, trackedImage.transform);
            obj.name = motherboardPrefab.name;
            spawnedObjects[imgName] = obj;
        }

        bool isTracked = trackedImage.trackingState == TrackingState.Tracking;
        obj.SetActive(isTracked);

        if (isTracked)
        {
            obj.transform.position = trackedImage.transform.position;

            if (objectController != null && objectController.targetObject != obj.transform)
            {
                objectController.targetObject = obj.transform;
            }
        }
    }
}