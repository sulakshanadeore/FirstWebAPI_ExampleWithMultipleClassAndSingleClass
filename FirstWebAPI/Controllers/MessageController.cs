using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _emailservice;
        private readonly WhatsAppMessage _whatsappservice;
        private readonly SendSms _smsService;
        private readonly TelegramMessage _telmsg;
        public MessageController(IMessageService defaultservice, 
            WhatsAppMessage whatsappservice, 
            SendSms smsservice,TelegramMessage telmsg)
        {
            _whatsappservice = whatsappservice;
            _emailservice = defaultservice;
            _smsService = smsservice;
            _telmsg = telmsg;
        }


        [HttpGet("{text}")]
        public string Get(string text)
        {
            return _whatsappservice.SendMessage(text);

        }

        [HttpGet("telegram/{text}")]
        public string SendTelegram(string text)
        {
            return _telmsg.SendMessage(text);

        }


        [HttpGet("email/{text}")]
        public string SendEmail(string text)
        {
            return _emailservice.SendMessage(text);

        }

        [HttpGet("sms/{text}")]
        public string SendSMS(string text)
        {
            return _smsService.SendMessage(text);

        }


        






    }
}
