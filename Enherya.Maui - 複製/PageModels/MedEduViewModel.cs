using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BeautyCoreDAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using Enherya.Maui.Services;
using Enherya.Maui.Pages;
using Syncfusion.Maui.DataGrid;
using CommunityToolkit.Mvvm.Input;
namespace Enherya.Maui.PageModels
{
    public partial class MedEduViewModel : BaseViewModel
    {
        List<AppFormFieldNameMapping>? FieldNameMappingList { get; set; }

        //[ObservableProperty]
        //public List<MedEdu>? medEduList;

        [ObservableProperty]
        public List<MedEdu> _medEduList;

        [ObservableProperty]
        DateTime _dateFrom;

        [ObservableProperty]
        DateTime _dateEnd;

        [ObservableProperty]
        ObservableCollection<object> _dataGridSelectedItems;

        //public DateOnly? DateFrom { get; set; }


        //public DateOnly? DateEnd { get; set; }

        readonly EDocService edocRepository = new();

        public MedEduViewModel()
        {
            DateFrom = DateTime.Today;
            DateEnd = DateTime.Today;
            DataGridSelectedItems = [];// ObservableCollection<object>();
            
            // Task.Run(async () =>
            // {
            //      FieldNameMappingList = await edocRepository.GetFieldNameMappingList();
            // });
        }

        [RelayCommand]
        async void SearchMedEdu() => LoadMedEduList();

        public async void LoadMedEduList() {
            var ret = await edocRepository.GetMedEdu(DateFrom, DateEnd);
           
            MedEduList = ret;
            
        }


        [RelayCommand]
        async void CellTapped(DataGridCellTappedEventArgs e)
        {
            if (e.RowData is MedEdu medEduObj)
            {
                int medEduId = medEduObj.Id;


                IDictionary<string, object> dic = new Dictionary<string, object>
                {
                    ["MedEduId"] = medEduId,
                    ["medEduObj"] = medEduObj,
                    ["FieldNameMappingList"] = FieldNameMappingList
                };

                await Shell.Current.GoToAsync(nameof(MedEduFormPage), dic);
            }



        }


    }
}
