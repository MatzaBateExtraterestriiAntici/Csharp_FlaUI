using NLog;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using static AdrianD.DagUno.Automation.Environment.LoggerUtils;

namespace AdrianD.DagUno.Automation.Environment.Fla_UI
{
    class OtherUtils
    {
        private static Logger log;

        public OtherUtils()
        {
            log = ReturnLoggerSession(false);
        }

        /// <summary>
        /// Start and return a new Stopwatch counter.
        /// </summary>
        /// <returns></returns>
        public static Stopwatch StartTheStopWatch()
        {
            return Stopwatch.StartNew();
        }

        /// <summary>
        /// End the Stopwatch process and return the counter value.
        /// </summary>
        /// <param name="watch"> The Stopwatch counter to be stopped. </param>
        /// <param name="minutes"> Boolean to return the value as Minutes (true) or Seconds (false). </param>
        /// <returns> Returns the stopwatch elapsed time in seconds or minutes. </returns>
        public static long StopTheStopWatch(Stopwatch watch, bool minutes)
        {
            watch.Stop();
            if (minutes == true)
            {
                return watch.ElapsedMilliseconds / 1000 / 60;
            }
            return watch.ElapsedMilliseconds / 1000;
        }

        /// <summary>
        /// Return a random number between two user selected values.
        /// </summary>
        /// <param name="min">The minimum value to be used.</param>
        /// <param name="max">The maximum value to be used.</param>
        /// <returns> Return a random number between the minimum and maximum values. </returns>
        public static int IckeyShuffle(int min, int max)
        {
            return new Random().Next(min, max);
        }

        /// <summary>
        /// Return a list item after selecting random unique elements from it.
        /// </summary>
        /// <param name="list"> What list to search in. </param>
        /// <param name="howMany"> How many elements to search for. </param>
        /// <returns> List item with random unique elements. </returns>
        public static List<string> RandomUnsortedSublist(List<string> list, int howMany)
        {
            List<string> listToReturn = new List<string>();
            Random r = new Random();
            while (howMany > 0)
            {
                int i = r.Next(list.Count);
                string toAdd = list[i];
                listToReturn.Add(toAdd);
                list.Remove(toAdd);
                howMany--;
            }
            return listToReturn;
        }

        /// <summary>
        /// Close all other processes (if any are still running) for the following types: Chrome.
        /// </summary>
        public static void PerformCleanUpActivitiesOnTheMachine()
        {
            foreach (Process ProcessToClose in Process.GetProcesses())
            {
                if (ProcessToClose.ProcessName == "chrome")
                {
                    ReturnLoggerSession(false).Debug("Process (to be closed): {0}  ID: {1}", ProcessToClose.ProcessName, ProcessToClose.Id);
                    try
                    {
                        ProcessToClose.Kill();
                        ProcessToClose.WaitForExit(1000);
                    }
                    catch { }
                }
            }
        }
    }
}
