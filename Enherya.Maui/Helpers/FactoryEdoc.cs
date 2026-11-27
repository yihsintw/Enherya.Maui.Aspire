using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enherya.Maui.Helpers
{
    public class FactoryEdoc
    {

        static public string ConvertIsCompletedToImageURL(bool isCompleted)
        {
            var uncompleted = "https://cdn0.iconfinder.com/data/icons/arrows-solid-vol-1/55/62_-_Unfinished_Circuit_arrow_direction_orientation-64.png";
            var completed = "https://cdn4.iconfinder.com/data/icons/saas-ui-design-essentials/20/success-64.png";

            return (isCompleted ? completed : uncompleted);
        }

        static public string ConvertIsReadToImageURL(bool isRead)
        {
            var unRead = "https://cdn2.iconfinder.com/data/icons/essential-ui-23/32/Unread_Message-64.png";
            var hasRead = "https://cdn0.iconfinder.com/data/icons/bold-outline-v6/512/unread_email_inbox_letter_mail-64.png";

            return (isRead ? hasRead : unRead);
        }

        static public string ConvertFormTypeToImageURL(string formType)
        {
            string retVal = "";
            switch (formType)
            {
                case "URL":
                    retVal = "https://cdn3.iconfinder.com/data/icons/linecons-free-vector-icons-pack/32/video-64.png";
                    break;
                case "PDF":
                    retVal = "https://cdn4.iconfinder.com/data/icons/logos-and-brands/512/27_Pdf_File_Type_Adobe_logo_logos-512.png";
                    break;
                default:
                    retVal = "https://cdn1.iconfinder.com/data/icons/document-edit-line/64/Document-doc-file-paper-report-bundle-sheaf-64.png";
                    break;
            }
            return retVal;
        }

        public static string EncodingToUtf8(string sender)
        {
            byte[] bytes = Encoding.Default.GetBytes(sender);
            sender = Encoding.UTF8.GetString(bytes);
            return sender;
        }

        public static byte[] ConvertStreamToByteArray(Stream InputStream)
        {
            byte[] result;
            using (var streamReader = new MemoryStream())
            {
                InputStream.CopyTo(streamReader);
                result = streamReader.ToArray();
            }
            
            return result;
        }
    }



    
}
