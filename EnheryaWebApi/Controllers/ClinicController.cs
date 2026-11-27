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

//using;


namespace EnheryaWebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ClinicController : ControllerBase
    {
        private readonly ILogger<LoginController> _logger;
        private readonly IConfiguration configuration;
        private readonly ClinicContext db;
        private readonly EDocContext dbEDoc;
        public ClinicController(ILogger<LoginController> logger, ClinicContext db, EDocContext dbEDoc, IConfiguration configuration)
        {
            _logger = logger;
            this.db = db ?? throw new ArgumentNullException(nameof(db));
            this.dbEDoc = dbEDoc ?? throw new ArgumentNullException(nameof(dbEDoc));
            this.configuration = configuration; // Assign the configuration field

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
        [Route("GetCustomer")]
        public Customer GetCustomer(string custId)
        {
            var ret = new Customer();
            ret =  EdocFactory.GetCustomer(custId);
            return ret;
        }

        [HttpGet]
        [Route("GetEmployee")]
        public Empp010 GetEmployee(string empId)
        {
            var ret = new Empp010();
            try
            {
                ret = EdocFactory.GetEmployee(empId);
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                throw new Exception(ex.Message);
            }
            
            return ret;
            
        }

        [HttpGet]
        [Route("GetAllEmployees")]
        public List<Empp010> GetAllEmployees()
        {
            var ret = new List<Empp010>();
            try
            {
                ret = EdocFactory.GetAllEmployees();
            }
            catch (Exception ex)
            {
                var msg = ex.Message;
                throw new Exception(ex.Message);
            }

            return ret;

        }

        /*
        [HttpGet]
        [Route("GetMedEduFormList")]
        public IEnumerable<MedEduForm> GetMedEduForms(int medEduId)
        {
            var ret = new List<MedEduForm>();

            ret = EdocFactory.GetMedEduFormList(medEduId);
            //dbEDoc.MedEduForms.Where(f => f.MedEduId == medEduId).ToList();

            return ret;
        }
        */

        /*
        [HttpGet]
        [Route("DownloadFile")]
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
        */



    }
}
