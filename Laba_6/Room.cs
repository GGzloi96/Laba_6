using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Media.Media3D;
using System.Xml.Linq;

namespace Laba_6
{
    class Room
    {
        public event Action<Room> OnRoomChanged;
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        private string name;
        private int temperature;
        private int isLight;
        private float area;
        private int id;
        private int apartId;

        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                name = value;
                OnPropertyChanged();
                OnRoomChanged?.Invoke(this);
            }
        }
        public int Temperature
        {
            get
            {
                return temperature;
            }
            set
            {
                if (value <= 25 & value >= 15)
                {
                    temperature = value;
                    OnPropertyChanged();
                    OnRoomChanged?.Invoke(this);
                }
            }
        }
        public int IsLight
        {
            get { return isLight; }
            set
            {
                isLight = value;
                OnPropertyChanged();
                OnRoomChanged?.Invoke(this);
            }
        }
        public float Area
        {
            get
            {
                return area;
            }

            set
            {
                area = value;
                OnPropertyChanged();
                OnRoomChanged?.Invoke(this);
            }
        }
        public int Id
        {
            get
            {
                return id;
            }

            set
            {
                    id = value;
                OnPropertyChanged();
                OnRoomChanged?.Invoke(this);
            }
        }
        public int ApartId
        {
            get
            {
                return apartId;
            }

            set
            {
                apartId = value;
                OnPropertyChanged();
                OnRoomChanged?.Invoke(this);
            }
        }

        public Room(string name): this(0,0,name,0,21,0) { }

        public Room(int id ,
                    int apartId ,
                    string name ,
                    float area ,
                    int temperature ,
                    int isLight )
        {
            Name = name;
            Temperature = temperature;
            IsLight = isLight;
            ApartId = apartId;
            Area = area;
            Id = id;
        }
    }
}
