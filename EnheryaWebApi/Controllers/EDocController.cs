using Microsoft.AspNetCore.Mvc;
using EnheryaWebApi.Models;
using BeautyCoreDAL.Contexts;
using Microsoft.EntityFrameworkCore;
using BeautyCoreDAL.Models;
using BeautyCoreDAL;
using BeautyCoreBase;
using Microsoft.AspNetCore.Identity;
using System.Text;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.AspNetCore.Mvc.Infrastructure;

//using;


namespace EnheryaWebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class EDocController : ControllerBase
    {
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration configuration;
        private readonly ClinicContext db;
        private readonly EDocContext dbEDoc;

        public EDocController(ILogger<LoginController> logger, IConfiguration configuration, ClinicContext db, EDocContext dbEDoc)
        {
            _logger = logger;
            this.configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            this.db = db ?? throw new ArgumentNullException(nameof(db));
            this.dbEDoc = dbEDoc ?? throw new ArgumentNullException(nameof(dbEDoc));

            EdocFactory.db = db;
            EdocFactory.dbEDoc = dbEDoc;
            EdocFactory.connStr_clinic = db.Database.GetConnectionString();
            EdocFactory.connStr_edoc = dbEDoc.Database.GetConnectionString();

            BaseFactory.db = db;
            BaseFactory.dbEDoc = dbEDoc;
            BaseFactory.connStr_clinic = db.Database.GetConnectionString();
            BaseFactory.connStr_edoc = dbEDoc.Database.GetConnectionString();
        }

        [HttpGet]
        [Route("GetMedEduList")]
        public IEnumerable<MedEdu> GetMedEduList(DateOnly? dateFrom, DateOnly? dateEnd)
        {
            var ret = new List<MedEdu>();
            ret = EdocFactory.GetMedEduList(dateFrom, dateEnd);
            return ret;
        }

        [HttpGet("GetElecDoc/{pkey}")]
        public ElecDoc GetElecDoc(int pkey)
        {
            var ret = EdocFactory.GetElecDoc(pkey);
            return ret;
        }

        [HttpGet]
        [Route("GetMedEduFormList")]
        public IEnumerable<MedEduForm> GetMedEduForms(int medEduId)
        {
            var ret = new List<MedEduForm>();
            
            ret = EdocFactory.GetMedEduFormList(medEduId);
            //dbEDoc.MedEduForms.Where(f => f.MedEduId == medEduId).ToList();

            return ret;
        }

        [HttpGet("DownloadFile/{medEduFormId}")]
        public FileStreamResult DownloadFile(int medEduFormId)
        {
            FileStreamResult ret;
            var rs = EdocFactory.GetMedEduFormFile(medEduFormId);
            if (rs.IsSuccess)
            {
                byte[]? bytes = rs.Tag1 as byte[];
                var fileName = "edoc.pdf";
                if (bytes !=null)
                {
                    
                    Response.ContentType = "application/pdf";
                    Response.Headers.Append("Content-Disposition", "attachment;filename=\"" + fileName + "\"");
                    Response.Headers.Append("Content-Length", bytes.Length.ToString());
                    ret = File(new MemoryStream(bytes), "application/pdf", "edoc.pdf");
                }
                else
                {
                    ret = File(new MemoryStream(), "application/pdf", "blank.pdf");
                }
                

                // Send the file to the client
                
            }
            else
            {
                ret = File(new MemoryStream(), "application/pdf", "blank.pdf");
            }

            return ret;
            

        }

        [HttpGet("DownloaFormImageData/{medEduFormId}")]
        public FileStreamResult DownloaFormImageData(int medEduFormId)
        {
            FileStreamResult ret;
            var rs = EdocFactory.GetMedEduFormImage(medEduFormId);
            if (rs.IsSuccess)
            {
                byte[]? bytes = rs.Tag1 as byte[];
                var fileName = "edoc_signer.png";
                if (bytes != null)
                {

                    Response.ContentType = "image/png";
                    Response.Headers.Append("Content-Disposition", "attachment;filename=\"" + fileName + "\"");
                    Response.Headers.Append("Content-Length", bytes.Length.ToString());
                    ret = File(new MemoryStream(bytes), "image/png", fileName);
                }
                else
                {
                    ret = File(new MemoryStream(), "image/png", "blank.png");
                }


                // Send the file to the client

            }
            else
            {
                ret = File(new MemoryStream(), "image/png", "blank.png");
            }

            return ret;


        }

        [HttpGet("DownloadElecDocFile/{id}")]
        public FileStreamResult DownloadElecDocFile(int id)
        {
            FileStreamResult ret;
            var rs = EdocFactory.GetElecDocFile(id);
            if (rs.IsSuccess)
            {
                byte[]? bytes = rs.Tag1 as byte[];
                var fileName = "form.pdf";
                if (bytes != null)
                {

                    Response.ContentType = "application/pdf";
                    Response.Headers.Append("Content-Disposition", "attachment;filename=\"" + fileName + "\"");
                    Response.Headers.Append("Content-Length", bytes.Length.ToString());
                    ret = File(new MemoryStream(bytes), "application/pdf", "edoc.pdf");
                }
                else
                {
                    ret = File(new MemoryStream(), "application/pdf", "blank.pdf");
                }

            }
            else
            {
                ret = File(new MemoryStream(), "application/pdf", "blank.pdf");
            }

            return ret;


        }


        [HttpGet("GetFieldNameMappingList")]
        public List<AppFormFieldNameMapping> GetFieldNameMappingList()
        {
            var ret = EdocFactory.GetFieldNameMappingList();
            return ret;
        }

        [HttpGet("GetFieldNameValueMappingList")]
        public List<AppFormFieldNameMapping> GetFieldNameValueMappingList(string custId,string healDetailNo, string? docId1, string? docId2)
        {
            var ret = EdocFactory.GetFieldNameValueMappingList(custId,healDetailNo,docId1,docId2);
            return ret;
        }

        [HttpPut("UpdateMedEduForm/{id:int}")]
        public ReturnStatus UpdateMedEduForm(int id, MedEduForm medEduForm)
        {
            
            var rs = EdocFactory.UpdateMedEduForm(medEduForm);
            return rs;
        }





    }
}
