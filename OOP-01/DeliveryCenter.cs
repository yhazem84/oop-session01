using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_01
{
    internal class DeliveryCenter
    {
        private Shipment[] _shipment;

        public Shipment[] Shipment
        {
            get { return _shipment; }
            set { _shipment = value; }
        }
        public Shipment this [int index]
        
        {
         get
            {
                if (index > 0 && index <= 10)
                    return _shipment[index];
                else
                    return default;
            }  
            set
            {
                if (index > 0 && index <= 10)
                    value = _shipment[index];
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipment.Length; i++)
                {
                    if (trackingCode == _shipment[i].TrackingCode)
                        return _shipment[i];
                }
                
                    return default;                   
            }
           
        }

        public bool AddShipment (Shipment shipment)
        {
            for (int i = 0; i < _shipment.Length; i++)
            {
                if (_shipment[i].Equals(default(Shipment)))
                    shipment = _shipment[i];
                return true;
            }
            return false;
        }
        public DeliveryCenter(int i)
        {
            _shipment = new Shipment[i];
        }
    }
}
