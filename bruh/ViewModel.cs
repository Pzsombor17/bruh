using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace bruh
{
    internal class ViewModel : ViewModelBase
    {
        private readonly Model _model;

        private ObservableCollection<string> _reindeerList;
        public ObservableCollection<string> ReindeerList
        {
            get { return _reindeerList; }
            set {  _reindeerList = value; OnPropertyChanged(nameof(ReindeerList)); ClearCommand.NotifyCanExecuteChanged(); }
        }

        public ViewModel(Model model)
        {
            _model = model;
            _reindeerList = new ObservableCollection<string>(_model.LoadReindeers());
            AddCommand = new RelayCommand(Add);
            RemoveCommand = new RelayCommand(Remove, CanRemove);
            ClearCommand = new RelayCommand(Clear,CanClear);
        }
        private string _newItem;
        public string NewItem { get { return _newItem; } set { _newItem = value; OnPropertyChanged(nameof(NewItem)); } }

        public RelayCommand AddCommand { get; private set; }


        private void Add()
        {
            if(_newItem is not null && !_reindeerList.Any(x=>x.ToLower() == _newItem.ToLower()))
            {
                _reindeerList.Add(_newItem.Trim());
                _model.SaveReindeeers(_reindeerList.ToList());
                NewItem = string.Empty;
                ClearCommand.NotifyCanExecuteChanged();
            }
        }
        private string _selectedItem;
        public string SelectedItem { get { return _selectedItem; } set { _selectedItem = value; OnPropertyChanged(nameof(SelectedItem)); RemoveCommand.NotifyCanExecuteChanged(); } }

        public RelayCommand RemoveCommand { get; private set; }
        public void Remove()
        {
            if(_selectedItem is not null)
            {
                ReindeerList.Remove(_selectedItem);
                _model.SaveReindeeers(_reindeerList.ToList());
                SelectedItem = string.Empty;

                ClearCommand.NotifyCanExecuteChanged();
            }
        }
        private bool CanRemove()
        {
            return _selectedItem is not null;
        }
        public RelayCommand ClearCommand { get; private set; }
        private void Clear()
        {
            if (ReindeerList.Count > 0)
            {
                MessageBoxResult result = MessageBox.Show("Biztos törlöd?", "minden törlése", MessageBoxButton.OK);
                if (result == MessageBoxResult.OK)
                {
                    ReindeerList.Clear();
                    _selectedItem = null;
                    _newItem = string.Empty;
                    _model.SaveReindeeers(_reindeerList.ToList());
                    ClearCommand.NotifyCanExecuteChanged();
                }
            }
        
        }
        private bool CanClear()
        {
            return _reindeerList.Count > 0;
        }
    }
}
