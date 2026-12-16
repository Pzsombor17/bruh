using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bruh
{
    internal class ViewModel : ViewModelBase
    {
        private readonly Model _model;

        private ObservableCollection<string> _reindeerList;
        public ObservableCollection<string> ReindeerList
        {
            get { return _reindeerList; }
            set {  _reindeerList = value; OnPropertyChanged(nameof(ReindeerList)); }
        }

        public ViewModel(Model model)
        {
            _model = model;
            _reindeerList = new ObservableCollection<string>(_model.LoadReindeers());
        }
        private string _newItem;
        public string NewItem { get { return _newItem; } set { _newItem = value; OnPropertyChanged(nameof(NewItem)); } S}
    }
}
