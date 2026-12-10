using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEngine;

public class PerformanceTracker : MonoBehaviour
{
    [SerializeField]
    private float dataInterval = 10.0f;
    [SerializeField]
    private int rollingMax = 3000;
    [SerializeField]
    private string fileName = "PerformanceData";

    private GameObject performanceDisplay;
    private string data;
    private int intervalCount;
    private float timer;
    private List<float> rollingTimes = new List<float>();
    private List<float> intervalTimes = new List<float>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        performanceDisplay = GameObject.Find("Performance");
        performanceDisplay.SetActive(false);
        //performanceDisplay.GetComponent<TextMeshProUGUI>().text = "";
        data = "INTERVAL, MEAN, MEDIAN, WORST\n";
        intervalCount = 0;
        timer = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        float dt = Time.deltaTime;
        timer += dt;
        rollingTimes.Add(dt);
        intervalTimes.Add(dt);

        if(Input.GetKeyUp(KeyCode.D))
        {
            performanceDisplay.SetActive(!performanceDisplay.activeSelf);
        }

        RollingDisplay();

        if(timer >= dataInterval)
        {
            IntervalData();
            timer = 0.0f;
        }
    }

    private void OnApplicationQuit()
    {
        StreamWriter writer = new StreamWriter(fileName + ".csv", false);
        writer.Write(data);
        writer.Close();
    }

    private void RollingDisplay()
    {
        if(rollingTimes.Count > rollingMax) { rollingTimes.RemoveAt(0); }
        List<float> temp = new List<float>(rollingTimes);
        temp.Sort();
        float mean = temp.Count / temp.Sum();
        float median = Mathf.Sqrt((1.0f / temp[temp.Count / 2]) * mean);
        float worst = Mathf.Sqrt((1.0f / temp[temp.Count - 1]) * mean);
        performanceDisplay.GetComponent<TextMeshProUGUI>().text = "Mean: " + mean + " Median: " + median + " Worst: " + worst;
    }

    private void IntervalData()
    {
        intervalTimes.Sort();
        float mean = intervalTimes.Count / timer;
        float median  = Mathf.Sqrt((1.0f/intervalTimes[intervalTimes.Count / 2]) * mean);
        float worst = Mathf.Sqrt((1.0f/intervalTimes[intervalTimes.Count - 1]) * mean);
        data += (dataInterval * intervalCount) + " - " + (dataInterval * (intervalCount + 1)) + "s, " + mean + "," + median + "," + worst + "\n";
        intervalTimes.Clear();
        ++intervalCount;
    }
}
