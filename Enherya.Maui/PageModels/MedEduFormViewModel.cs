using BeautyCoreBase;
using BeautyCoreDAL.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Enherya.Maui.Pages.Pdf;
using Enherya.Maui.Pages.Video;
using Enherya.Maui.Services;
using Syncfusion.Maui.DataGrid;
using Syncfusion.Pdf.Graphics;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Enherya.Maui.PageModels
{
    public partial class MedEduFormViewModel : BaseViewModel
    {
        [ObservableProperty]
        List<MedEduForm> _medEduFormList;
        [ObservableProperty]
        MedEdu _medEduObj;
        [ObservableProperty]
        int _medEduId;
        [ObservableProperty]
        ObservableCollection<object> _dataGridSelectedItems;
        [ObservableProperty]
        string _formTypeImage;
        public Customer CustObj { get; set; }
        public Empp010 Doc1Obj { get; set; }
        public Empp010 Doc2Obj { get; set; }
        public ContentPage MedEduContent {  get; set; }
        public List<AppFormFieldNameMapping>? FieldNameMappingList { get; set; }
        public string BaseUrl { get; set; } = App.GetBaseUrl("");

        EDocService edocRepository = new EDocService();

        public MedEduFormViewModel()
        {
            DataGridSelectedItems = new ObservableCollection<object>();

        }


        [RelayCommand]
        async void CellTapped(DataGridCellTappedEventArgs e)
        {
            if (e == null || e.RowData == null)
            {
                return;
            }
            if (e.Column.MappingName == "IsSignedUrl")
            {
                return; // 不處理簽名圖片的點擊事件
            }

            MedEduForm? medEduForm = e.RowData as MedEduForm;
            if (medEduForm != null) {
                int medEduFormId = medEduForm.Id;

                var formType = medEduForm.FormType;
                if (formType == "URL")
                {
                    var pdfUrl = medEduForm.UrlAddress + "";
                    App.PdfPath = pdfUrl;

                    var formParams = new Dictionary<string, object>
                    {
                        ["PdfUrl"] = pdfUrl,
                        ["NavFrom"] = "衛教宣傳"
                    };

                    if (pdfUrl.ToLower().Contains("youtu"))
                    {
                        await Shell.Current.GoToAsync(nameof(DocWebViewer), formParams);
                    }
                    else
                    {
                        await Shell.Current.GoToAsync(nameof(MediaPlayerPage), formParams);
                    }

                    medEduForm.IsRead = true; ;
                    medEduForm.ReadTime = DateTime.Now;
                    ReturnStatus rs = await edocRepository.UpdateMedEduForm(medEduFormId, medEduForm);

                }
                else
                {
                    /*
                     * var navigationParameter = new Dictionary<string, object>
                    {
                        ["FormType"] = "U",
                        ["medEduForm"] = medEduForm,
                        ["medEdu"] = MedEduObj,
                        ["CustObj"] = CustObj,
                        ["EmpObj"] = EmpObj

                    };
                    */

                    /*
                    var navigationParameter = new Dictionary<string, object>
                    {
                        ["medEduForm"] = medEduForm,
                        ["medEdu"] = MedEduObj,
                        ["CustObj"] = CustObj,
                        ["Doc1Obj"] = Doc1Obj,
                        ["Doc2Obj"] = Doc2Obj,
                        ["FieldNameMappingList"] = FieldNameMappingList
                    };
                    */
                    if (FieldNameMappingList == null)
                    {
                        FieldNameMappingList = new List<AppFormFieldNameMapping>();
                    }
                    await MedEduContent.Navigation.PushAsync(new DocViewer(MedEduObj, medEduForm, CustObj, Doc1Obj, Doc2Obj, FieldNameMappingList), true);


                    //await Shell.Current.GoToAsync(nameof(DocViewer), navigationParameter);
                }
              

            }
            


        }

        [RelayCommand]
        private async void ViewImage(object sender)
        {
            if (sender != null)
            {
                if (sender.GetType() == typeof(MedEduForm))
                {
                    MedEduForm selectedMedEduForm = (MedEduForm)sender;
                    bool isSigned = selectedMedEduForm.IsSigned;
                    var medEduFormId = selectedMedEduForm.Id;
                    if (isSigned)
                    {
                        if (!BaseUrl.EndsWith("/")) {
                            BaseUrl += "/";
                        }

                        var pdfUrl = $"{BaseUrl}api/EDoc/DownloaFormImageData/{medEduFormId}?{DateTime.Now.ToString("yyyyMMddHHmmss")}";

                        var imagePage = new ContentPage
                        {
                            Title = "簽名圖檔佐證",
                            Content = new ScrollView
                            {
                                Content = new Image
                                {
                                    Source = pdfUrl,
                                    Aspect = Aspect.AspectFit,
                                    Margin = new Thickness(10)
                                }
                            }
                        };
                        await MedEduContent.Navigation.PushAsync(imagePage, true);


                        //var formParams = new Dictionary<string, object>
                        //{
                        //    ["PdfUrl"] = pdfUrl,
                        //    ["NavFrom"] = "衛教宣傳"
                        //};

                        //// 顯示圖片檔案
                        //await Shell.Current.GoToAsync(nameof(DocWebViewer), formParams);
                    }
                }
            }
        }
    }
}
