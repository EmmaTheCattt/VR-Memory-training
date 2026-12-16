using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Collections;
using UnityEditor.Animations;
using Unity.XR.CoreUtils;
using Unity.Mathematics;

namespace Unity.VRTemplate
{
    /// <summary>
    /// Controls the steps in the in coaching card.
    /// </summary>
    public class StepManager : MonoBehaviour
    {
        public bool Timer_started = false;
        public int minuts;
        public float seconds;
        public GameObject[] objects;

        public GameObject buckets;
        public GameObject Difficulties;


        //BUCKETS
        public GameObject SpawnPoint;

        //SHAPES
        public GameObject SpawnPoint2;

        public GameObject Prefab_BUCKETS;
        public GameObject Prefab_EASY;
        public GameObject Prefab_Medium;
        public GameObject Prefab_Hard;

        public GameObject Prefab_difficulties;

        [Serializable]
        class Step
        {
            [SerializeField]
            public GameObject stepObject;

            [SerializeField]
            public string buttonText;
        }

        [SerializeField]
        public TextMeshProUGUI m_StepButtonTextField;
        public TextMeshProUGUI m_TextField;

        [SerializeField]
        List<Step> m_StepList = new List<Step>();

        int m_CurrentStepIndex = 0;

        private void Update()
        {
            if (Timer_started == true)
            {
                seconds += Time.deltaTime;

                if (seconds >= 60)
                {
                    seconds = 0;
                    minuts += 1;
                }

                if (Mathf.Round(seconds) >= 10)
                {
                    m_TextField.text = minuts.ToString() + ":" + Mathf.Round(seconds).ToString();
                }
                else
                {
                    m_TextField.text = minuts.ToString() + ":0" + Mathf.Round(seconds).ToString();
                }
                    
            }
        }

        public void Next()
        {
            m_StepList[m_CurrentStepIndex].stepObject.SetActive(false);
            m_CurrentStepIndex = (m_CurrentStepIndex + 1) % m_StepList.Count;
            m_StepList[m_CurrentStepIndex].stepObject.SetActive(true);
            m_StepButtonTextField.text = m_StepList[m_CurrentStepIndex].buttonText;
        }

        public void Start_timer()
        {
            //Changes the timer
            Timer_started = !Timer_started;

            //Goes to next step
            m_CurrentStepIndex = (m_CurrentStepIndex + 1) % m_StepList.Count;
            m_StepButtonTextField.text = m_StepList[m_CurrentStepIndex].buttonText;
        }

        public void Reset_timer()
        {
            Timer_started = false;

            seconds = 0;
            minuts = 0;

            //resets timer
            m_TextField.text = string.Empty;
            m_TextField.text = "0:00";


            //Resets start/stop button to start
            m_CurrentStepIndex = 0;
            m_StepButtonTextField.text = m_StepList[m_CurrentStepIndex].buttonText;
        }

        public void Reset_buckets()
        {
            Destroy(buckets.gameObject);

            GameObject bucket = Instantiate(Prefab_BUCKETS, SpawnPoint.transform.position, Quaternion.identity);

            buckets = bucket;
        }

        public void Reset_SHAPES()
        {
            List<GameObject> objects = new List<GameObject>();

            foreach (Transform g in Difficulties.transform)
            {
                foreach (Transform b in g.transform)
                {
                    b.transform.localPosition = new Vector3(UnityEngine.Random.Range(-5.0f, 2), 2, UnityEngine.Random.Range(3, 4));
                }
            }

            
        }

        public void reset_all()
        {
            Reset_buckets();
            Reset_SHAPES();
        }

        public void Difficulty_select(int num)
        {
            if (num == 0)
            {
                m_TextField.text = "Select Difficulty: None";
                SelectedObject(0);
            }

            if (num == 1)
            {
                m_TextField.text = "Select Difficulty: Easy";
                SelectedObject(1);
            }

            if (num == 2)
            {
                m_TextField.text = "Select Difficulty: Medium";
                SelectedObject(2);
            }

            if (num == 3)
            {
                m_TextField.text = "Select Difficulty: Hard";
                SelectedObject(3);
            }
        }

        public void SelectedObject(int selected)
        {
            for (int i = 0; i < objects.Length; i++)
            {
                objects[i].SetActive(false);
            }

            if (selected != 0)
            {
                objects[selected - 1].SetActive(true);
            }


        }
    }
}
