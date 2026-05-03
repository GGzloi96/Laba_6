using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Laba_6
{
    class Apartment
    {
        public event Action<Apartment> OnApartChanged;
        private int id;
        private int number;
        private string description;

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

        public Apartment(int id = 0, int number = 0, string description = "Описание квартиры")
        {
            Id = id;
            Number = number;
            Description = description;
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
                OnApartChanged?.Invoke(this);
            }
        }
        public int Number
        {
            get
            {
                return number;
            }
            set
            {
              
                number = value;
                OnPropertyChanged();
                OnApartChanged?.Invoke(this);

            }
        }
        

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged();
                OnApartChanged?.Invoke(this);

            }
        }

    }
}
