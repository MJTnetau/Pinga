using System;
using System.Collections;
using System.Collections.Generic;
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

        private int _id;
        private string _name;
        private string _hostname;
        private string _colour;

        private ArrayList results;          // the latest set of results
        private List<Ping> pingsList;       // a list of pending pings 

        public Target(int id, string name,string hostname, string colour) 
        {
            _id = id;
            _name = name;
            _hostname = hostname;
            _colour = colour;

            results = [];
            pingsList = [];

        }

        public int id { get { return _id; } }
        public string name { set { _name = value; } get { return _name; } }
        public string hostname { set { _hostname = value; } get { return _hostname; } }
        public string colour { set { _colour = value; } get { return _colour; } }

        public override string ToString()
        {
            //return _id + " " + _name + " " + _hostname + " " + _colour + " pingsList:" + pingsList.Count() + " results:" + results.Count;
            return _id + " " + _name;
        }




    }
}
