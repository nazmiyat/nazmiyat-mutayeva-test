namespace HRPortal.Models.Responses
{
    public abstract class Response<T> where T : class
    {
        public string ErrorMessage {  get; set; }

        public int StatusCode { get; set; }

        public List<T> Result { get; set; }
    }
}
