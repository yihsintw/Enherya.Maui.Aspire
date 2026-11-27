using BeautyCoreDAL.Models;
using Enherya.Maui.Services;
using Enherya.Maui.PageModels;
using Microsoft.Maui.Primitives;

namespace Enherya.Maui.Pages;

[QueryProperty(nameof(MedEduId), "MedEduId")]
[QueryProperty(nameof(medEduObj), "medEduObj")]
[QueryProperty(nameof(FieldNameMappingList), "FieldNameMappingList")]
public partial class MedEduFormPage : ContentPage
{
    public List<MedEduForm> MedEduFormList { get; set; }
    public int MedEduId { get; set; }
    public MedEdu medEduObj { get; set; }
    public List<AppFormFieldNameMapping>? FieldNameMappingList { get; set; }

    public MedEduFormPage()
    {
        InitializeComponent();
    }

    EDocService edocRepository = new EDocService();

    private async void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        MedEduFormViewModel? medEduFormViewModel = this.BindingContext as MedEduFormViewModel;

    }

    private async void ContentPage_Loaded(object sender, EventArgs e)
    {
        MedEduFormViewModel? medEduFormViewModel = this.BindingContext as MedEduFormViewModel;
        if (medEduFormViewModel != null)
        {
            medEduFormViewModel.MedEduFormList = await edocRepository.GetMedEduFormList(MedEduId);
            medEduFormViewModel.MedEduObj = medEduObj;

            var custId = medEduObj.CustId;
            var healDetailNo = medEduObj.HealDetailNo;
            var docId1 = medEduObj.DocId;
            var docId2 = medEduObj.DocId2;
            FieldNameMappingList = await edocRepository.GetFieldNameValueMappingList(custId, healDetailNo, docId1, docId2);
            if (FieldNameMappingList != null)
            {
                medEduFormViewModel.FieldNameMappingList = FieldNameMappingList;
            }

            /*
            if (medEduObj.CustId!=null)
            {
                medEduFormViewModel.CustObj = await edocRepository.GetCustomer(medEduObj.CustId);
            }
            if (medEduObj.DocId!=null)
            {
                medEduFormViewModel.Doc1Obj = await edocRepository.GetEmployee(medEduObj.DocId);
            }
            if (medEduObj.DocId2 != null)
            {
                medEduFormViewModel.Doc2Obj = await edocRepository.GetEmployee(medEduObj.DocId2);
            }
            */



            medEduFormViewModel.MedEduContent = this;
        }
    }
}