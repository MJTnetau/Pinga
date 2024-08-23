using Microsoft.VisualBasic.Logging;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Pinga
{
    internal class Target
    {
        private int maxPings = 50;


        private int _id;
        private string _name;
        private string _hostname;
        private string _colour;

        private List<int> _results;          // the latest set of results
        private List<Ping> _pingsList;       // a list of pending pings 


        private int _totalSent = 0;
        private int _totalSuccess = 0;
        private int _totalFailure = 0;

        private int _totalSuccessTime = 0;

        private double _average = 0.0;

        private int runningTotal = 0;

        private int firstItem = 0;


        public Target(int id, string name,string hostname, string colour) 
        {
            _id = id;
            _name = name;
            _hostname = hostname;
            _colour = colour;

            _results = [];
            _pingsList = [];

            for (int i = 0; i < maxPings; i++) {
                _results.Add(-1);
            }
        }

        public int id { get { return _id; } }
        public string name { set { _name = value; } get { return _name; } }
        public string hostname { set { _hostname = value; } get { return _hostname; } }
        public string colour { set { _colour = value; } get { return _colour; } }
        public double average { get { return _average; } }
        public List<int> results { get { return _results; } }

        public Task AddResult(int pingresult)
        {
            _results.Add(pingresult);
            runningTotal += pingresult;
            _average = runningTotal/_results.Count;

            return Task.CompletedTask;
        }

        public Task RemoveResult()
        {

                runningTotal -= (int)_results[0];
                _results.RemoveAt(0);
                _average = runningTotal / _results.Count;


            /*
            if (_results.Count > maxPings)
            {
                runningTotal -= (int)_results[0];
                _results.RemoveAt(0);
                _average = runningTotal / _results.Count;
            }*/
            return Task.CompletedTask; 
        }

        public double Average() { return _average; }

        public override string ToString()
        {
            //return _id + " " + _name + " " + _hostname + " " + _colour + " pingsList:" + pingsList.Count() + " results:" + results.Count;
            return _id + " \t" + _name + " \t\t\t\t" + average;
        }

        public string Dump()
        {
            StringBuilder sb = new StringBuilder();

            int thePing = 0;
            int rowcount = 0;

            for (int i = 0; i < _results.Count; i++)
            {
                thePing = (int)_results[i];

                if (thePing < 0)
                {
                    sb.Append("??? ");
                }
                if (thePing == 0)
                {
                    sb.Append("  " + _results[i].ToString() + " ");
                }
                if (thePing > 0 && thePing <10)
                {
                    sb.Append("  " + _results[i].ToString() + " ");
                }
                if (thePing >= 10 && thePing < 100)
                {
                    sb.Append(" " + _results[i].ToString() + " ");
                }
                if (thePing >= 100 && thePing < 1000)
                {
                    sb.Append("" + _results[i].ToString() + " ");
                }

                //sb.Append(_results[i].ToString() + " ");

                rowcount++;
                if (rowcount == 10)
                {
                    sb.Append("\r\n");
                    rowcount = 0;
                }
            }

            return sb.ToString();

        }

        public int Count()
        {
            return _results.Count; 
        }

        public string CountAsString()
        {
            return _name + " \t\t" + _results.Count;
        }


    }
}
