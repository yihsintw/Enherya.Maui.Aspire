//using Azure.Core;
using BeautyCoreBase;
using BeautyCoreDAL.Models;
using Enherya.Maui.Helpers;
using Enherya.Maui.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using System.Web;

namespace Enherya.Maui.Services
{
    public class EDocService
    {
        string ExecLocation = App.ExecLocation;
        static string AppLocation = "";

        static HttpClient client;
        static EDocService()
        {
            client = new HttpClient
            {
                BaseAddress = new Uri(App.GetBaseUrl(""))
            };


        }

        public async Task<List<MedEdu>> GetMedEdu(DateTime dateFrom, DateTime dateEnd)
        {
            var ret = new List<MedEdu>();
            using HttpClient client = new HttpClient();
            try
            {
                var sDateFrom = HttpUtility.UrlEncode(dateFrom.ToString("yyyy/MM/dd"));
                var sDateEnd = HttpUtility.UrlEncode(dateEnd.ToString("yyyy/MM/dd"));
                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/EDoc/GetMedEduList?dateFrom={sDateFrom}&dateEnd={sDateEnd}";
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<List<MedEdu>>();
                    ret = await Task.FromResult(retVal);
                    if (ret != null)
                    {
                        foreach (var item in ret)
                        {
                            var imageUrl = FactoryEdoc.ConvertIsCompletedToImageURL(item.IsCompleted);
                            item.IsCompletedImageUrl = imageUrl;
                        }
                    }

                }
                else
                {
                    ret = new List<MedEdu>();

                }
            }
            catch (Exception ex)
            {
                ret = new List<MedEdu>();
            }

            return ret;
        }

        public async Task<List<MedEduForm>> GetMedEduFormList(int medEduId)
        {
            var ret = new List<MedEduForm>();
            using HttpClient client = new HttpClient();
            try
            {

                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/EDoc/GetMedEduFormList?medEduId={medEduId}";
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<List<MedEduForm>>();
                    ret = await Task.FromResult(retVal);

                    foreach (var item in ret)
                    {
                        var formType = "";
                        if (!string.IsNullOrEmpty(item.FormType))
                        {
                            formType = item.FormType;
                        }
                        ;
                        bool isRead = false;
                        if (item.IsRead != null)
                        {
                            isRead = item.IsRead.Value;
                        }
                        item.FormTypeImageUrl = FactoryEdoc.ConvertFormTypeToImageURL(formType);
                        item.IsReadImageUrl = FactoryEdoc.ConvertIsReadToImageURL(isRead);
                    }
                }
                else
                {
                    ret = new List<MedEduForm>();

                }
            }
            catch (Exception ex)
            {
                ret = new List<MedEduForm>();
            }

            return ret.OrderBy(f => f.SortItem).ToList();
        }

        public async Task<ReturnStatus> UpdateMedEduForm(int medEduId, MedEduForm sender)
        {
            ReturnStatus ret = new ReturnStatus();
            using HttpClient client = new HttpClient();

            //var serMedEduForm = JsonConvert.SerializeObject(sender, Formatting.None);
            //var requestContent = new StringContent(serMedEduForm, Encoding.UTF8, "application/json");

            client.BaseAddress = new Uri(App.GetBaseUrl(""));
            var path = $"api/EDoc/UpdateMedEduForm/{medEduId}";
            try
            {

                //using StringContent jsonContent = new(Newtonsoft.Json.JsonConvert.SerializeObject(sender),Encoding.UTF8,"application/json");

                //var cust = new Customer();
                using HttpResponseMessage response = await client.PutAsJsonAsync(
                    path,
                    sender);

                response.EnsureSuccessStatusCode();


                //HttpResponseMessage response = await client.PutAsync(path, requestContent);

                //response.EnsureSuccessStatusCode();

                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<ReturnStatus>();

                    if (retVal != null)
                    {
                        ret = await Task.FromResult(retVal);
                    }
                    else
                    {
                        ret = new ReturnStatus();
                        ret.IsSuccess = false;
                        ret.message = "API伺服器無訊息回應!!";
                    }
                }
                else
                {
                    throw new Exception(response.StatusCode.ToString());
                }
            }
            catch (HttpRequestException ex)
            {
                if (ret == null)
                {
                    ret = new ReturnStatus();
                }
                ret.IsSuccess = false;
                ret.message = ex.Message;

            }

            return ret;

        }


        public async Task<byte[]> GetMedEduFormFile(int medEduFormId)
        {

            HttpClient client = new HttpClient();
            byte[]? buffer = null;
            try
            {
                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/EDoc/DownloadFile/{medEduFormId}";

                HttpResponseMessage task = await client.GetAsync(path);
                Stream task2 = await task.Content.ReadAsStreamAsync();
                using (MemoryStream ms = new MemoryStream())
                {
                    await task2.CopyToAsync(ms);
                    buffer = ms.ToArray();
                }
            }
            catch
            {

            }



            try
            {
                /*
                 var client = new HttpClient();
                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/EDoc/GetMedEduFormFile?medEduFormId={medEduFormId}";
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<Byte[]>();
                    ret = await Task.FromResult(retVal);

                }
                */
            }
            catch (Exception ex)
            {

            }

            return buffer;
        }

        public async Task<Customer> GetCustomer(string custId)
        {
            Customer? ret = null;
            var client = new HttpClient();
            try
            {

                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/Clinic/GetCustomer?custId={custId}";
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<Customer>();
                    ret = await Task.FromResult(retVal);

                }

            }
            catch (Exception ex)
            {
                ret = null;
            }

            return ret;
        }

        public async Task<Empp010> GetEmployee(string empId)
        {
            Empp010? ret = null;
            var client = new HttpClient();
            try
            {

                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/Clinic/GetEmployee?empId={empId}";
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<Empp010>();
                    ret = await Task.FromResult(retVal);

                }

            }
            catch (Exception ex)
            {
                ret = null;
            }

            return ret;
        }

        public async Task<ElecDoc> GetElecDoc(int id)
        {
            var ret = new ElecDoc();
            var client = new HttpClient();
            try
            {

                client.BaseAddress = new Uri(App.GetBaseUrl(""));
                var path = $"api/EDoc/GetElecDoc/{id}";
                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<ElecDoc>();
                    ret = await Task.FromResult(retVal);

                }

            }
            catch (Exception ex)
            {
                ret = new ElecDoc();
            }

            return ret;
        }

        public async Task<string> GetPdfByUrl(string pdfUrl)
        {
            string fileName;
            using (var client = new System.Net.Http.HttpClient())
            {

                var uri = new Uri(pdfUrl);
                var bytes = await client.GetByteArrayAsync(pdfUrl);

                fileName = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
                File.WriteAllBytes(fileName, bytes);
            }
            return fileName;
        }

        public async Task<List<AppFormFieldNameMapping>> GetFieldNameMappingList()
        {
            List<AppFormFieldNameMapping>? ret = new List<AppFormFieldNameMapping>();
            var client = new HttpClient();
            try
            {
                var path = $"api/EDoc/GetFieldNameMappingList";
                client.BaseAddress = new Uri(App.GetBaseUrl(""));

                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<List<AppFormFieldNameMapping>>();
                    ret = await Task.FromResult(retVal);

                }
                if (ret == null)
                {
                    ret = new List<AppFormFieldNameMapping>();
                }
            }
            catch (Exception ex)
            {
                ret = new List<AppFormFieldNameMapping>();
            }

            return ret;
        }

        public async Task<List<AppFormFieldNameMapping>> GetFieldNameValueMappingList(string? custId,
        string? healDetailNo,
        string? docId1,
        string? docId2)
        {
            List<AppFormFieldNameMapping>? ret = new List<AppFormFieldNameMapping>();
            var client = new HttpClient();
            try
            {
                var path = $"api/EDoc/GetFieldNameValueMappingList?custId={custId}&healDetailNo={healDetailNo}&docId1={docId1}&docId2={docId2}";
                client.BaseAddress = new Uri(App.GetBaseUrl(""));

                HttpResponseMessage response = await client.GetAsync(path);
                if (response.IsSuccessStatusCode)
                {
                    var retVal = await response.Content.ReadFromJsonAsync<List<AppFormFieldNameMapping>>();
                    ret = await Task.FromResult(retVal);

                }
                if (ret == null)
                {
                    ret = new List<AppFormFieldNameMapping>();
                }
            }
            catch (Exception ex)
            {
                ret = new List<AppFormFieldNameMapping>();
            }

            return ret;
        }


    }


}
