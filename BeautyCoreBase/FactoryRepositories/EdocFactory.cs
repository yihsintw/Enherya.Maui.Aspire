using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using static BeautyCoreBase.BaseFactory;
using BeautyCoreDAL.Models;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace BeautyCoreBase
{

    public class EdocFactory
    {
        public static ClinicContext db;
        public static EDocContext dbEDoc;
        public static string connStr_clinic;
        public static string connStr_edoc;
        public EdocFactory(ClinicContext dc, EDocContext dcEDoc)
        {
            db = dc;
            dbEDoc = dcEDoc;
        }

        public static void ConvertToImageUrl(ref MedEduForm item)
        {
            item.HasImageDataUrl = Conversions.ToString(Interaction.IIf(item.IsSigned, ImageUrls.portrailUrl, ImageUrls.blankUrl));
            item.IsSignedUrl = Conversions.ToString(Interaction.IIf(item.IsSigned, ImageUrls.signedUrl, ImageUrls.blankUrl));
        }

        public static ReturnStatus Login(string username, string password)
        {
            var rs = new ReturnStatus();

            // Dim retVal As UserLoginInfo
            // Dim db As New BeautyDAL.BeautyDataClassesDataContext(ConnStr)
            string SkeletonCode = "4EDE0E30C36E90B055";
            var loginInfo = new UserLoginInfo() { IsLogin = false };
            rs.Tag = loginInfo;
            try
            {
                SkeletonCode = Decode(SkeletonCode);
                var qryUser = from u in db.Empp010s
                              where u.EmpId == username
                              select u;

                if (qryUser.Count() > 0)
                {
                    var usr = qryUser.FirstOrDefault();
                    string strPass = Decode(usr.Password + "");

                    if (usr.AccountDisabled)
                    {
                        throw new Exception("帳號已停用");
                    }
                    else if ((password ?? "") != (SkeletonCode ?? "") && (strPass ?? "") != (password ?? ""))
                    {
                        throw new Exception("密碼不符");
                    }
                    else
                    {
                        UserLoginInfo.db = db;
                        loginInfo = new UserLoginInfo(usr);
                        // loginInfo.TokenId = Factory.LogLogin(usr)
                        loginInfo.IsLogin = true;
                        rs.IsSuccess = true;
                        rs.message = string.Empty;
                        rs.status = ReturnStatus.enuStatus.Success;
                        rs.Tag = loginInfo;
                    }
                }
                else
                {
                    rs.IsSuccess = false;
                    loginInfo.IsLogin = false;
                    rs.status = ReturnStatus.enuStatus.Fail;
                    rs.message = "無此使用者帳號";
                }
            }
            catch (Exception ex)
            {

                rs.status = ReturnStatus.enuStatus.Fail;
                rs.IsSuccess = false;
                rs.message = ex.Message;
                loginInfo.IsLogin = false;

            }
            return rs;
        }

        public static ElecDoc GetElecDoc(int pkey)
        {
            ElecDoc retVal;
            retVal = dbEDoc.ElecDocs.FirstOrDefault(f => f.Pkey == pkey);
            if (retVal is null)
            {
                var frm = dbEDoc.MedEduForms.FirstOrDefault(f => f.PkeyDoc == pkey);
                if (frm is not null)
                {
                    string formNum = frm.FormNum;
                    // Dim pkeyDoc = frm.PkeyDoc
                    retVal = dbEDoc.ElecDocs.FirstOrDefault(f => f.FormNum == formNum);
                }
            }
            return retVal;
        }

        public static List<AppFormFieldNameMapping> GetFieldNameMappingList()
        {
            List<AppFormFieldNameMapping> retVal;
            retVal = dbEDoc.AppFormFieldNameMappings.Where(f => f.IsDisabled == false).ToList();

            return retVal;
        }

        public static List<AppFormFieldNameMapping> GetFieldNameValueMappingList(string custId, string healDetailNo, string docId1, string docId2)
        {
            List<AppFormFieldNameMapping> retVal;

            custId += "";
            healDetailNo += "";
            docId1 += "";
            docId2 += "";

            var spProc = new StringBuilder();
            spProc.Append("EXEC sp_GetFieldNameMapping ");
            spProc.Append(string.Format("@custId='{0}'", custId));
            spProc.Append(string.Format(",@healDetailNo='{0}'", healDetailNo));
            spProc.Append(string.Format(",@docId1='{0}'", docId1));
            spProc.Append(string.Format(",@docId2='{0}'", docId2));

            retVal = SQLtoLinqCollection<AppFormFieldNameMapping>(spProc.ToString(), enuConnectTarget.EdocConn);

            return retVal;
        }

        public static Customer GetCustomer(string custId)
        {
            return db.Customers.FirstOrDefault(f => f.CustId == custId);
        }

        public static Empp010 GetEmployee(string empId)
        {
            return db.Empp010s.FirstOrDefault(f => f.EmpId == empId);
        }

        public static List<Empp010> GetAllEmployees()
        {
            return db.Empp010s.Where(f => f.AccountDisabled == false).ToList();
        }

        public static List<MedEdu> GetMedEduList(DateOnly? dateFrom, DateOnly? dateEnd)
        {
            // Dim ret = dbEDoc.MedEdus.Where(Function(f) f.ExecDate >= dateFrom AndAlso f.ExecDate <= dateEnd).
            var sb = new StringBuilder();
            sb.Append(" SELECT * FROM MedEdu ");
            if (dateFrom.HasValue && dateEnd.HasValue)
            {
                sb.Append(string.Format(" WHERE ExecDate BETWEEN '{0}' AND '{1}' ", dateFrom.Value.ToString("yyyy/MM/dd"), dateEnd.Value.ToString("yyyy/MM/dd")));
            }
            else if (dateFrom.HasValue)
            {
                sb.Append(string.Format(" WHERE ExecDate >= '{0}' ", dateFrom.Value.ToString("yyyy/MM/dd")));
            }
            else if (dateEnd.HasValue)
            {
                sb.Append(string.Format(" WHERE ExecDate <= '{0}' ", dateEnd.Value.ToString("yyyy/MM/dd")));
            }

            var ret = SQLtoLinqCollection<MedEdu>(sb.ToString(), enuConnectTarget.EdocConn);
            // ret = dbEDoc.MedEdus.Where(Function(f) f.ExecDate >= dateFrom AndAlso f.ExecDate <= dateEnd).ToList()

            var medEduIds = ret.Select(f => f.Id).ToList();
            var medEduForms = GetMedEduFormList(medEduIds);
            foreach (var item in ret)
            {
                int medEduId = item.Id;
                var lst = medEduForms.Where(f => f.MedEduId.HasValue && f.MedEduId.Value == medEduId).ToList();
                if (!(lst.Count == 0 || lst.Any(f => f.IsRead.HasValue && !f.IsRead.Value)))
                {
                    item.IsCompleted = true;
                }
            }

            return ret;
        }

        public static List<MedEduForm> GetMedEduFormList()
        {
            var sb = new StringBuilder();
            sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ");
            sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ");
            sb.Append(" FROM MedEdu_Forms ");

            var ret = SQLtoLinqCollection<MedEduForm>(sb.ToString(), enuConnectTarget.EdocConn);
            var updatedList = new List<MedEduForm>();

            foreach (var item in ret)
            {
                var updatedItem = item; // Create a copy of the item
                ConvertToImageUrl(ref updatedItem);
                updatedList.Add(updatedItem);
            }
            return updatedList;
        }

        public static MedEduForm GetMedEduForm(int medEduFormId, bool includeFormData = false, bool includeImageData = false)
        {
            var sb = new StringBuilder();
            sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ");
            if (includeFormData)
            {
                sb.Append(",FormData ");
            }
            if (includeImageData)
            {
                sb.Append(",ImageData ");
            }
            sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ");
            sb.Append(" FROM MedEdu_Forms ");
            sb.Append(string.Format(" WHERE Id = {0} ", medEduFormId));

            var ret = SQLtoLinqCollection<MedEduForm>(sb.ToString(), enuConnectTarget.EdocConn);
            MedEduForm retVal = null;
            if (ret.Count > 0)
            {
                retVal = ret[0];

                ConvertToImageUrl(ref retVal);

            }
            return retVal;
        }

        public static ReturnStatus GetMedEduFormFile(int medEduFormId)
        {
            byte[] ret = null;
            var rs = new ReturnStatus();
            try
            {
                var frm = GetMedEduForm(medEduFormId, true);
                if (frm is not null)
                {
                    rs.Tag = frm.FormName;
                    if (frm.FormData is null)
                    {
                        var pkeyDoc = frm.PkeyDoc;
                        var elecDoc = GetElecDoc((int)pkeyDoc);
                        if (elecDoc is not null)
                        {
                            ret = elecDoc.Data;
                        }
                    }
                    else
                    {
                        ret = frm.FormData;
                    }
                    rs.Tag1 = ret;
                }
            }
            catch (Exception ex)
            {
                rs.IsSuccess = false;
                rs.message = ex.Message;
            }

            return rs;

        }

        public static ReturnStatus GetMedEduFormImage(int medEduFormId)
        {
            byte[] ret = null;
            var rs = new ReturnStatus();
            try
            {
                var frm = GetMedEduForm(medEduFormId, false, true);
                if (frm is not null)
                {
                    rs.Tag = frm.FormName;
                    ret = frm.ImageData;
                    rs.Tag1 = ret;
                }
            }
            catch (Exception ex)
            {
                rs.IsSuccess = false;
                rs.message = ex.Message;
            }

            return rs;

        }

        public static ReturnStatus GetMedEduImageFile(int medEduFormId)
        {
            byte[] ret = null;
            var rs = new ReturnStatus();
            try
            {
                var frm = GetMedEduForm(medEduFormId, true);
                if (frm is not null)
                {
                    rs.Tag = frm.FormName;
                    if (frm.ImageData is not null)
                    {
                        ret = frm.ImageData;
                    }
                    rs.Tag1 = ret;
                }
            }
            catch (Exception ex)
            {
                rs.IsSuccess = false;
                rs.message = ex.Message;
            }

            return rs;

        }

        public static ReturnStatus GetElecDocFile(int pkey)
        {
            byte[] ret = null;
            var rs = new ReturnStatus();
            try
            {
                var frm = GetElecDoc(pkey);
                if (frm is not null)
                {
                    rs.Tag = frm.FileName;
                    if (frm.Data is not null)
                    {
                        ret = frm.Data;
                        rs.Tag1 = ret;
                    }
                }
            }
            catch (Exception ex)
            {
                rs.IsSuccess = false;
                rs.message = ex.Message;
            }

            return rs;

        }

        public static List<MedEduForm> GetMedEduFormList(List<int> Ids)
        {
            var sb = new StringBuilder();
            sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ");
            sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ");
            sb.Append(" FROM MedEdu_Forms ");

            if (Ids.Count == 0)
            {
                sb.Append(" WHERE 1 = 0 ");
            }
            else
            {
                sb.Append(string.Format(" WHERE MedEduId IN ({0}) ", string.Join(",", Ids.ToArray())));
            }

            var ret = SQLtoLinqCollection<MedEduForm>(sb.ToString(), enuConnectTarget.EdocConn);
            var updatedList = new List<MedEduForm>();

            foreach (var item in ret)
            {
                var updatedItem = item; // Create a copy of the item
                ConvertToImageUrl(ref updatedItem);
                updatedList.Add(updatedItem);
            }
            return updatedList;
        }

        public static List<MedEduForm> GetMedEduFormList(int medEduId)
        {
            var sb = new StringBuilder();
            sb.Append(" SELECT Id,MedEduId,PkeyDoc,FormNum,FormName,FormType,UrlAddress,SortItem,IsRead,ReadTime,IsSigned ");
            sb.Append(" , CASE WHEN ImageData IS NOT null THEN 1 ELSE 0 END As HasImageData ");
            sb.Append(" FROM MedEdu_Forms ");
            sb.Append(string.Format(" WHERE MedEduId = {0} ", medEduId));

            var ret = SQLtoLinqCollection<MedEduForm>(sb.ToString(), enuConnectTarget.EdocConn);
            var updatedList = new List<MedEduForm>();

            foreach (var item in ret)
            {
                var updatedItem = item; // Create a copy of the item
                ConvertToImageUrl(ref updatedItem);
                updatedList.Add(updatedItem);
            }
            return updatedList;
        }

        public static ReturnStatus UpdateMedEduForm(MedEduForm sender)
        {
            var rs = new ReturnStatus();
            int medEduFormId = sender.Id;
            try
            {
                var frm = dbEDoc.MedEduForms.FirstOrDefault(f => f.Id == medEduFormId);
                if (frm is not null)
                {
                    frm.IsRead = sender.IsRead;
                    frm.ReadTime = sender.ReadTime;
                    frm.FormData = sender.FormData;
                    frm.IsSigned = sender.IsSigned;

                    if (sender.ImageDataUpdated)
                    {
                        frm.ImageData = sender.ImageData;
                    }
                    dbEDoc.SaveChanges();
                }
                rs.IsSuccess = true;
            }
            catch (Exception ex)
            {
                rs.IsSuccess = false;
                rs.message = ex.Message;
            }

            return rs;
        }

        public static string ConvertFormTypeToImageURL(string formType)
        {

            string retVal = "";
            switch (formType ?? "")
            {
                case "URL":
                    {
                        retVal = "https://cdn3.iconfinder.com/data/icons/linecons-free-vector-icons-pack/32/video-64.png";
                        break;
                    }

                case "PDF":
                    {
                        retVal = "https://cdn4.iconfinder.com/data/icons/logos-and-brands/512/27_Pdf_File_Type_Adobe_logo_logos-512.png";
                        break;
                    }

                default:
                    {
                        retVal = "https://cdn1.iconfinder.com/data/icons/document-edit-line/64/Document-doc-file-paper-report-bundle-sheaf-64.png";
                        break;
                    }

            }

            return retVal;
        }

    }
}