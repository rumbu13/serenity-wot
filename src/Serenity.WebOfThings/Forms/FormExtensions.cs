namespace Serenity.WebOfThings.Forms;

public static class FormExtensions
{
    extension(Form)
    {
        public static Form Read(
        string href,
        bool observable = false,
        string contentType = "application/json")
        {
            var ops = observable
                ? FormOperation.ReadProperty | FormOperation.ObserveProperty
                : FormOperation.ReadProperty;

            return new Form
            {
                Href = href,
                ContentType = contentType,
                Op = ops.ToOpList()
            };
        }


        public static Form ReadWrite(
            string href,
            bool observable = false,
            string contentType = "application/json")
        {
            var ops = FormOperation.ReadProperty | FormOperation.WriteProperty;
            if (observable)
                ops |= FormOperation.ObserveProperty;

            return new Form
            {
                Href = href,
                ContentType = contentType,
                Op = ops.ToOpList()
            };
        }


        public static Form Invoke(string href, string contentType = "application/json") =>
            new()
            {
                Href = href,
                ContentType = contentType,
                Op = FormOperation.InvokeAction.ToOpList()
            };

        public static Form Subscribe(string href, string contentType = "application/json") =>
            new()
            {
                Href = href,
                ContentType = contentType,
                Op = FormOperation.SubscribeEvent.ToOpList()
            };


    }

    extension(Form form)
    {
        public Form WithSubprotocol(string subprotocol) =>
        form with { Subprotocol = subprotocol };

        public Form WithResponseContentType(string contentType) =>
            form with { Response = new ExpectedResponse { ContentType = contentType } };
    }
}
