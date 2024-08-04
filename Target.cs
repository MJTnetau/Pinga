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
        private int maxPings = 400;

        private int _id;
        private string _name;
        private string _hostname;
        private string _colour;

        private ArrayList _results;          // the latest set of results
        private List<Ping> _pingsList;       // a list of pending pings 

        private double _average = 0.0;

        public Target(int id, string name,string hostname, string colour) 
        {
            _id = id;
            _name = name;
            _hostname = hostname;
            _colour = colour;

            _results = [];
            _pingsList = [];

        }

        public int id { get { return _id; } }
        public string name { set { _name = value; } get { return _name; } }
        public string hostname { set { _hostname = value; } get { return _hostname; } }
        public string colour { set { _colour = value; } get { return _colour; } }
        public double average { get { return _average; } }
        public ArrayList results { get { return _results; } }

        public Task AddResult(int pingresult)
        {
            _results.Add(pingresult);
            
            if (_results.Count > maxPings)
            {
                _results.RemoveAt(0);
            }
            
            //Debug.WriteLine(_name + " results: "+_results.Count.ToString());

            _average = pingresult;

            return Task.CompletedTask;
        }




        public override string ToString()
        {
            //return _id + " " + _name + " " + _hostname + " " + _colour + " pingsList:" + pingsList.Count() + " results:" + results.Count;
            return _id + " \t" + _name + " \t\t\t\t" + average;
        }




    }
}
